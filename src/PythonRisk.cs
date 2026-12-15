using System;
using System.Collections.Generic;
using System.Text;
using System.Text.RegularExpressions;

namespace Moonleaf
{
    internal sealed partial class Risk
    {
        sealed partial class Scan
        {
            // Only a whole quoted here-document is literal. Scan any following
            // shell commands separately, including those after the closing marker.
            bool PythonBlock(string input, int depth)
            {
                var head = Regex.Match(input,@"^\s*(?:python3?|py)\s+(?:-\s+)?<<\s*(['""])([A-Za-z_]\w*)\1[ \t]*\r?\n");
                if (!head.Success) return false;
                string marker = head.Groups[2].Value;
                for (int start=head.Length; start<input.Length;)
                {
                    int end = input.IndexOf('\n',start);
                    if (end<0) end=input.Length;
                    if (input.Substring(start,end-start).TrimEnd('\r')==marker)
                    {
                        Script(input.Substring(head.Length,start-head.Length));
                        if (end<input.Length-1) Read(input.Substring(end+1),depth+1);
                        return true;
                    }
                    start=end+1;
                }
                Warn("Partial script","The Python block has no closing marker.");
                Script(input.Substring(head.Length));
                return true;
            }

            // Extract data before looking for calls. Markers are never accepted
            // from the source. Unsupported syntax cannot qualify for LOW.
            internal void Script(string source)
            {
                int previous = caution.Count + high.Count;
                var code = new StringBuilder();
                var literals = new List<string>();
                bool simple = true;
                for (int i=0;i<source.Length;i++)
                {
                    char c=source[i];
                    if (c=='#')
                    {
                        while (i+1<source.Length && source[i+1]!='\n') i++;
                    }
                    else if (c=='\'' || c=='"')
                    {
                        int start=++i;
                        while (i<source.Length && source[i]!=c)
                        {
                            if (source[i]=='\\') i++;
                            i++;
                        }
                        if (i>=source.Length) { simple=false; break; }
                        string value=source.Substring(start,i-start);
                        if (value.IndexOfAny(new[]{'\n','\r'})>=0) simple=false;
                        code.Append('@').Append(literals.Count).Append(':');
                        literals.Add(value);
                    }
                    else
                    {
                        if ("@~^%!".IndexOf(c)>=0) { simple=false; c='!'; }
                        code.Append(c);
                    }
                }
                string calls=code.ToString();
                if (Regex.IsMatch(calls,@"\b(?:eval|exec|__import__|os\.(?:system|popen)|subprocess\.(?:run|call|Popen|check_output|check_call))\s*\("))
                    Alert("Runs code","The script can run other code or commands.");
                if (Regex.IsMatch(calls,@"\b(?:os\.environ|os\.getenv|from\s+os\s+import\s+(?:environ|getenv))\b"))
                    Warn("Environment read","Environment variables can contain credentials or private configuration.");
                if (Regex.IsMatch(calls,@"\b(?:open|Path|read_text|read_bytes)\s*\(") &&
                    literals.Exists(v=>Sensitive(v.ToLowerInvariant())))
                    Alert("Sensitive read","Python refers to a potentially sensitive file.");
                if (Regex.IsMatch(calls,@"\.(?:write_text|write_bytes)\s*\(") &&
                    literals.Exists(v=>v.EndsWith(".py",StringComparison.OrdinalIgnoreCase)))
                {
                    Warn("Script changes","Rewrites Python scripts and can replace earlier logic. Review the edits before the next run.");
                    if (literals.Exists(v=>Regex.IsMatch(v,@"\bcurl\b.*(?:-C\s+-|--continue-at)")))
                        Warn("Download edits","The replacement text includes curl resume options. Check how partial downloads are handled.");
                }
                else if (Regex.IsMatch(calls,@"\.(?:write_text|write_bytes|writeFile|writeFileSync|write|writelines)\s*\("))
                    Warn("File changes","The script writes data and may replace existing files or scripts.");
                foreach (Match m in Regex.Matches(calls,@"\bopen\s*\([^()\n]*?,\s*(?:mode\s*=\s*)?@(\d+):"))
                {
                    string mode = literals[int.Parse(m.Groups[1].Value)];
                    if (mode.Contains("a")) Warn("File append","Adds bytes to an existing file or creates it if missing.");
                    else if (mode.IndexOfAny(new[]{'w','x','+'})>=0)
                        Warn("File changes","Opens a file for writing and may truncate existing contents.");
                }

                // Remove only the exact, bounded cleanup calls from the loss scan.
                // A second unresolved deletion must still override this finding.
                string rest=Regex.Replace(calls,@"\b(?:os\.(?:unlink|remove)\(\s*@(\d+):\s*\)|Path\(\s*@(\d+):\s*\)\.unlink\(\s*\))",delegate(Match m) {
                    string id=m.Groups[1].Success ? m.Groups[1].Value : m.Groups[2].Value;
                    if (!simple || !TemporaryFile(literals[int.Parse(id)])) return m.Value;
                    Cleanup();
                    return " ";
                });
                if (Regex.IsMatch(rest,@"\b(?:os\.(?:remove|unlink|rmdir|removedirs|replace)|shutil\.rmtree|fs\.(?:rm|unlink)(?:Sync)?|rmtree|unlink|rmdir)\s*\(|\bfrom\s+os\s+import\s+remove\b"))
                    Alert("Data loss","The script can delete or replace files or directories.");

                if (simple && PythonInspection(calls,literals)) return;
                if (previous == caution.Count + high.Count)
                    Warn("Python code","The script includes operations outside the recognized local read and display subset.");
            }

            // Reduce an intentionally small expression grammar. Only known literal
            // paths, file readers and data values can flow into the next statement.
            bool PythonInspection(string calls, List<string> literals)
            {
                if (calls.Length>8192 || literals.Count>128) return false;
                var variables = new Dictionary<string,string>();
                bool json=false, file=false, display=false;
                foreach (string line in calls.Split(';','\n'))
                {
                    string part=line.Trim();
                    if (part=="") continue;
                    if (Regex.IsMatch(part,@"^(?:import (?:json|pathlib)(?:,\s*(?:json|pathlib))?|from pathlib import Path)$")) continue;
                    var assign=Regex.Match(part,@"^([a-zA-Z_]\w*)\s*=(?!=)\s*");
                    string name=assign.Groups[1].Value;
                    if (assign.Success && Is(name,"json open print Path pathlib len sorted str list")) return false;
                    string expr=Regex.Replace(part.Substring(assign.Length),@"(?<![\w.])\b[a-zA-Z_]\w*\b",delegate(Match m) {
                        string v;
                        return variables.TryGetValue(m.Value,out v) ? v : m.Value;
                    });
                    expr=Regex.Replace(expr,@"\s+","");
                    expr=Regex.Replace(expr,@"@(\d+):",delegate(Match m) {
                        string value=literals[int.Parse(m.Groups[1].Value)];
                        if (Is(value,"r rb rt")) return "READ";
                        if (Is(value,"utf-8 utf8 utf-8-sig ascii")) return "ENC";
                        if (Regex.IsMatch(value,@"^(?:[a-zA-Z]:)?[\w ./\\-]+\.(?i:json|jsonl|txt|csv|md|log|py|cs|yaml|yml)$") &&
                            !value.StartsWith("//") && !value.StartsWith(@"\\") &&
                            !Regex.IsMatch(value,@"\\(?:[0-9xuU]|N\{)")) return "!";
                        return "~";
                    });
                    // Do not treat a user-supplied identifier as a literal marker.
                    if (Regex.IsMatch(part,@"\b(?:READ|ENC)\b")) return false;
                    expr=Regex.Replace(expr,@"\b(?:pathlib\.)?Path\(!\)","^");
                    expr=Regex.Replace(expr,@"\bopen\([!^](?:,READ)?(?:,encoding=ENC)?\)","%");
                    expr=expr.Replace("!","~");
                    if (expr.Contains("%") || expr.Contains("^.read_")) file=true;
                    expr=Regex.Replace(expr,@"(?:%\.read\(\)|\^\.read_text\((?:encoding=ENC)?\)|\^\.read_bytes\(\))","~");
                    if (expr.Contains("json.load")) json=true;
                    expr=Regex.Replace(expr,@"\bjson\.load[s]?\([~%]\)","~");
                    expr=Regex.Replace(expr,@"\b(?:ENC|READ)\b|\b\d+\b","~");
                    for (int n=0;n<16;n++)
                    {
                        string reduced=Regex.Replace(expr,@"~(?:\[(?:~|~?:~?)\]|\.(?:keys|values|items|strip|splitlines)\(\)|\.get\(~(?:,~)?\))|\b(?:len|str|list|sorted|json\.dumps)\(~\)","~");
                        if (expr==reduced) break;
                        expr=reduced;
                    }
                    if (assign.Success && Is(expr,"~ ^ %")) variables[name]=expr;
                    else if (!assign.Success && Regex.IsMatch(expr,@"^print\(~(?:,~)*\)$")) display=true;
                    else return false;
                }
                if (!display) return false;
                if (file && json) Inspect("JSON inspection","Reads local JSON and prints selected metadata or counts.");
                else if (file) Inspect("Python read","Reads a local file and displays information from it.");
                else Inspect("Python display","Prints values using recognized Python expressions.");
                return true;
            }
        }
    }
}
