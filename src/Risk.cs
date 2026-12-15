using System;
using System.Collections.Generic;
using System.Drawing;
using System.Text;
using System.Text.RegularExpressions;

namespace Moonleaf
{
    // A static estimate over the display text. Never execute or expand a request.
    internal sealed partial class Risk
    {
        public readonly string Level, Reason, Summary;
        public readonly Color Lamp;
        Risk(int rank, string reason, string summary)
        {
            Level = rank == 2 ? "HIGH" : rank == 1 ? "CAUTION" : "LOW";
            Lamp = Color.FromArgb((rank == 2 ? 0xff6969 : rank == 1 ? 0xffc456 : 0x75edb2) | unchecked((int)0xff000000));
            Reason = reason;
            Summary = summary;
        }

        internal static Risk Assess(string command, string description, string surface)
        {
            // The host's rationale and UI surface are prose, never executable input.
            var scan = new Scan();
            if (String.IsNullOrWhiteSpace(command)) scan.Unknown();
            else if (command.Length > 65536) scan.Warn("Long request", "The request exceeds the analysis limit. Inspect the full text.");
            else
            {
                if (Regex.IsMatch(command, @"[\u202a-\u202e\u2066-\u2069]"))
                    scan.Alert("Hidden direction", "Direction controls may disguise the order of the command.");
                if (Regex.IsMatch(command, @"(?i)\*{3,}|\bredacted\b"))
                    scan.Warn("Partial details", "Some values may be hidden.");
                if (Regex.IsMatch(command, @"^\s*(?:from\s+\w+\s+import\s|import\s+\w+|(?:print|open|os\.remove|shutil\.rmtree|Path)\s*\()"))
                    scan.Script(command);
                else scan.Read(command, 0);
            }
            return scan.Result();
        }

        sealed partial class Scan
        {
            readonly List<string> high = new List<string>(), caution = new List<string>();
            readonly List<string> reads = new List<string>();
            string headline, inspection;
            void Inspect(string title, string effect)
            {
                if (inspection == null) inspection = title;
                if (!reads.Contains(effect)) reads.Add(effect);
            }
            int stages;
            internal void Alert(string title, string effect)
            {
                if (high.Count == 0) headline = title;
                if (!high.Contains(effect)) high.Add(effect);
            }
            internal void Warn(string title, string effect)
            {
                if (headline == null) headline = title;
                if (!caution.Contains(effect)) caution.Add(effect);
            }
            internal void Unknown() { Warn("Check full action", "Some behavior cannot be inferred from the displayed command."); }
            internal Risk Result()
            {
                if (stages == 0 && headline == null && inspection == null) Unknown();
                int rank = high.Count > 0 ? 2 : caution.Count > 0 ? 1 : 0;
                if (rank == 0) return new Risk(0, inspection ?? "Looks read-only",
                    reads.Count == 0 ? "Recognized inspection or display operations. No changes detected." : String.Join(" ", reads));
                high.AddRange(caution);
                high.AddRange(reads);
                return new Risk(rank, headline, String.Join(" ", high));
            }

            static bool Is(string word, string names)
            {
                return word.Length > 0 && word.IndexOf(' ') < 0 && (" " + names + " ").Contains(" " + word + " ");
            }
            static bool Sensitive(string path)
            {
                return Regex.IsMatch(path, @"(?:^|[/\\:=@])(?:\.env(?:\.[\w-]+)?|\.ssh|\.aws|\.netrc|\.npmrc|id_rsa|id_ed25519|credentials(?:\.json)?|shadow|secrets?\.(?:json|txt|ya?ml)|[^/\\]*\.(?:pem|pfx|key))($|[/\\])");
            }

            // Keep quoted operators and search terms intact. Re-enter only for a
            // command substitution or an explicit interpreter command argument.
            internal void Read(string input, int depth)
            {
                if (depth > 6 || stages > 512) { Unknown(); return; }
                if (input.Contains("<<") && PythonBlock(input, depth)) return;
                var words = new List<string>();
                var word = new StringBuilder();
                char quote = '\0';
                bool piped = false, started = false;
                string redirect = "";
                Action flush = delegate {
                    if (!started) return;
                    string arg = word.ToString();
                    if (redirect == "") words.Add(arg);
                    else
                    {
                        string dest = arg.ToLowerInvariant();
                        if (Sensitive(dest)) Alert("Sensitive file", "A redirection accesses a potentially sensitive file.");
                        if (redirect != "<" && !Is(dest, "/dev/null nul $null &1 &2"))
                            Warn("File output", redirect == ">>" ? "Appends output to a file." : "Writes output and may replace an existing file.");
                        redirect = "";
                    }
                    word.Clear();
                    started = false;
                };
                for (int i = 0; i < input.Length; i++)
                {
                    char c = input[i], next = i+1 < input.Length ? input[i+1] : '\0';
                    if (quote != '\'' && c == '$' && next == '(')
                    {
                        int start = i + 2, nest = 1;
                        char q = '\0';
                        for (i = start; i < input.Length; i++)
                        {
                            char ch = input[i];
                            if (q != '\0') { if (ch == q) q = '\0'; }
                            else if (ch == '\'' || ch == '"') q = ch;
                            else if (ch == '(') nest++;
                            else if (ch == ')' && --nest == 0) break;
                        }
                        if (nest != 0) Unknown();
                        Read(input.Substring(start, i-start), depth+1);
                        word.Append("$()");
                        started = true;
                        continue;
                    }
                    if (quote != '\'' && c == '\\' && (next == '"' || next == '\'' || next == '\n'))
                    {
                        if (next != '\n') { word.Append(next); started = true; }
                        i++; continue;
                    }
                    if (quote != '\'' && c == '\x60') Unknown();
                    if (quote != '\'' && c == '$' && next != '(')
                    {
                        int end = i+1;
                        while (end < input.Length && (Char.IsLetterOrDigit(input[end]) || "_:{}".IndexOf(input[end])>=0)) end++;
                        string reference = input.Substring(i+1,end-i-1).ToLowerInvariant();
                        if (Regex.IsMatch(reference,@"token|password|secret|api_key"))
                            Alert("Sensitive value","May use a credential from a variable.");
                    }
                    if (quote != '\0')
                    {
                        if (c == quote) quote = '\0';
                        else word.Append(c);
                    }
                    else if (c == '"' || c == '\'') { quote = c; started = true; }
                    else if (c == '#' && !started)
                    {
                        while (i+1 < input.Length && input[i+1] != '\n') i++;
                    }
                    else if (c == '>' || c == '<')
                    {
                        if (word.Length == 1 && Char.IsDigit(word[0])) { started = false; word.Clear(); }
                        flush();
                        if (redirect != "") Unknown();
                        redirect = c.ToString();
                        if (next == c) { redirect += c; i++; if (c == '<') Unknown(); }
                        else if (next == '&') { word.Append(next); started = true; i++; }
                    }
                    else if (c == '@' && next == '{' && !started && words.Count == 2 &&
                        words[0].Equals("get-winevent",StringComparison.OrdinalIgnoreCase) &&
                        words[1].Equals("-filterhashtable",StringComparison.OrdinalIgnoreCase) && EventFilter(input,ref i))
                        words.Add("@filter");
                    else if (c == '{' && words.Count == 1 && !started && Is(words[0].ToLowerInvariant(),"where-object ?") &&
                        SimpleFilter(input, ref i))
                    {
                        // The entire block was a property comparison, with no subcommands.
                    }
                    else if (";|&\n(){}".IndexOf(c) >= 0)
                    {
                        flush();
                        if (words.Count > 0)
                        {
                            Stage(words, piped, depth);
                            words.Clear();
                            if (stages > 512) { Unknown(); return; }
                        }
                        if (redirect != "") { Unknown(); redirect = ""; }
                        if (c == '(' || c == '{') Unknown();
                        piped = c == '|' && next != '|';
                        if ((c == '&' || c == '|') && next == c) i++;
                    }
                    else if (Char.IsWhiteSpace(c)) flush();
                    else { started = true; word.Append(c); }
                }
                flush();
                if (quote != '\0' || redirect != "" || (piped && words.Count == 0) || input.TrimEnd().EndsWith("&&") || input.TrimEnd().EndsWith("||")) Unknown();
                if (words.Count > 0) Stage(words, piped, depth);
            }

            static bool SimpleFilter(string input, ref int at)
            {
                int close=input.IndexOf('}',at);
                if (close<0 || close-at>512) return false;
                string test=input.Substring(at+1,close-at-1);
                if (!Regex.IsMatch(test,@"(?i)^\s*(?:-not\s+)?\$_(?:\.\w+)+(?:\s+-(?:eq|ne|gt|lt|ge|le|like|match)\s+(?:\d+|\$(?:null|true|false)|'[^']*'|""[^""$\x60]*""))?\s*$")) return false;
                at=close;
                return true;
            }

            void Stage(List<string> words, bool piped, int depth)
            {
                stages++;
                int at = 0;
                while (at < words.Count && Regex.IsMatch(words[at], @"^[a-zA-Z_]\w*=")) at++;
                if (at == words.Count) { Unknown(); return; }
                string name = words[at].ToLowerInvariant();
                int slash = Math.Max(name.LastIndexOf('/'), name.LastIndexOf('\\'));
                if (slash >= 0) { name = name.Substring(slash+1); Unknown(); }
                if (name.EndsWith(".exe")) name = name.Substring(0,name.Length-4);
                var raw = words.GetRange(at+1, words.Count-at-1);
                var args = raw.ConvertAll(a => a.ToLowerInvariant());
                string sub = args.Count == 0 ? "" : args[0];
                if (args.Count == 1 && Is(sub,"--help --version") &&
                    Is(name,"rm rmdir unlink shred truncate git curl wget chmod chown grep rg find cat head tail")) return;
                if (Is(name,"get-ciminstance get-wmiobject gcim gwmi get-winevent nvidia-smi netstat get-nettcpconnection get-netudpendpoint get-netfirewallrule"))
                {
                    Diagnostics(name,raw,args);
                    return;
                }
                if (Is(name,"sh bash zsh pwsh powershell cmd"))
                {
                    if (piped) Alert("Runs input", "Feeds command output into a shell for execution.");
                    if (Is(name,"pwsh powershell") && args.Exists(a => Is(a,"-enc -encodedcommand -e")))
                        Alert("Encoded script", "Runs encoded instructions that are difficult to inspect.");
                    int i = args.FindIndex(a => Is(a,"-c -lc -command /c /k"));
                    if (i >= 0 && i+1 < raw.Count)
                    {
                        if (Is(name,"pwsh powershell") && args.GetRange(0,i).Exists(a=>!Is(a,"-noprofile -noninteractive -nologo")))
                            Warn("Shell options","Additional PowerShell startup options need review.");
                        if (Is(name,"bash sh zsh")) Read(raw[i+1],depth+1);
                        else Read(String.Join(" ",raw.GetRange(i+1,raw.Count-i-1)),depth+1);
                    }
                    else Warn("Shell input","The shell's full instructions are unavailable or use an unsupported form.");
                    return;
                }
                if (Is(name,"sudo runas doas") || name == "start-process" && args.Contains("runas"))
                {
                    Alert("Elevated access","Requests a different account or elevated privileges.");
                    if (name == "sudo" && raw.Count > 0 && !sub.StartsWith("-") && depth < 6) Stage(raw,false,depth+1);
                    return;
                }
                if (Is(name,"iex invoke-expression eval")) { Alert("Runs input","Interprets supplied text as executable code."); return; }
                if (name=="find" && (args.Contains("-exec") || args.Contains("-execdir")))
                {
                    int i=args.FindIndex(a=>a=="-exec" || a=="-execdir");
                    Warn("Find action","Runs a command on matching paths.");
                    if (i+1<raw.Count && depth<6) Stage(raw.GetRange(i+1,raw.Count-i-1), false, depth+1);
                    if (!args.Contains("-delete")) return;
                }
                if (Is(name,"rm rmdir rd del erase unlink remove-item ri shred truncate clear-content remove-itemproperty mkfs diskpart format format-volume clear-disk wipe rmtree delete destroy")
                    || name == "find" && args.Contains("-delete"))
                {
                    if (Is(name,"remove-item ri clear-content remove-itemproperty format-volume clear-disk") && args.Contains("-whatif"))
                        Warn("Deletion preview","Requests a preview of a removal. Check the selected targets.");
                    else if (Is(name,"mkfs format format-volume clear-disk diskpart"))
                        Alert("Disk changes","Can change disk layout or erase a volume.");
                    else if (!piped && Is(name,"rm unlink remove-item ri del") && TemporaryRemoval(args))
                        Cleanup();
                    else Alert("Data loss",args.Exists(a=>a=="-recurse" || a=="--recursive" || Regex.IsMatch(a,@"^-[a-z]*r[a-z]*$")) ?
                        "Removes files and subfolders recursively." : "May delete or clear the selected data.");
                    return;
                }
                if (Is(name,"chmod chown icacls regedit set-acl set-executionpolicy set-mppreference disable-netfirewallrule") ||
                    name == "reg" && Is(sub,"add delete import restore") || name=="schtasks" && sub!="/query")
                { Alert("System changes","Can change permissions, system settings or scheduled tasks."); return; }
                if (name=="git")
                {
                    if (raw.Count > 0 && raw[0]=="-c") Unknown();
                    Git(args);
                    if (Is(sub,"status diff log ls-files show")) Inspect("Git inspection","Displays repository status, file differences or history.");
                    return;
                }
                if (Is(name,"echo write-output write-host printf"))
                {
                    Inspect("Display text","Displays supplied text or values.");
                    return;
                }
                if (Is(name,"curl wget invoke-webrequest invoke-restmethod iwr irm ssh scp sftp upload"))
                {
                    if (Is(name,"scp sftp upload") || raw.Exists(a => Is(a,"-T -F -d") || name=="curl" && (a.StartsWith("-T") || a.StartsWith("-F") || a.StartsWith("-d"))) ||
                        args.Exists(a => Regex.IsMatch(a,@"^--(upload-file|form|data(?:-\w+)?)(=|$)") || Is(a,"-infile -body")))
                        Alert("Data transfer","May send local data to a remote destination.");
                    else if (name=="curl" && raw.Exists(a=>Is(a,"--range -r --parallel -Z")))
                        Warn("Range download","Requests remote data in ranges or parallel transfers. Check the source and partial files.");
                    else if (args.Exists(a=>a.StartsWith("https://") && (a.EndsWith(".json") || a.Contains("/api/"))))
                        Warn("Remote metadata","Requests metadata from a remote service. Check the destination and response.");
                    else Warn("Network request","Contacts a remote service.");
                    if (name=="curl" && raw.Exists(a=>a.StartsWith("--config") || a.StartsWith("-K")))
                        Warn("Network options","A curl configuration file can supply additional options.");
                    if (args.Exists(a=>!a.Contains("://") && Sensitive(a) || a.StartsWith("authorization:") || Is(a,"-u --user -credential")))
                        Alert("Sensitive access","May use credentials or a sensitive file in the request.");
                    if (raw.Exists(a=>Is(a,"-o -O --output --remote-name") || a.StartsWith("--output=")) || args.Contains("-outfile"))
                        Warn("File output","Saves the response to disk.");
                    return;
                }
                if (Is(name,"python python3 py node"))
                {
                    int i = raw.FindIndex(a => a == "-c" || name == "node" && a == "-e");
                    if (i >= 0 && i+1 < raw.Count)
                    {
                        if (name=="node" || piped || i+2 != raw.Count ||
                            raw.GetRange(0,i).Exists(a=>!Is(a,"-I -B -S -E -u -3")))
                            Warn("Script context","Check the interpreter, startup options and additional input.");
                        Script(raw[i+1]);
                        return;
                    }
                    if (piped) Alert("Runs input","Feeds command output into an interpreter.");
                    if (raw.Count!=1 || !Is(raw[0],"--version -V --help"))
                        Warn("External script","The script or module contents are not visible in this request.");
                    return;
                }
                if (Is(name,"npm pip pip3 yarn pnpm dotnet") && (Is(sub,"--version -v --help") ||
                    Is(name,"pip pip3 npm") && Is(sub,"list freeze show ls"))) return;
                if (Is(name,"npm pip pip3 yarn pnpm dotnet") && Is(sub,"install add ci publish restore update uninstall"))
                { Warn("Package changes","May contact a registry and change packages or run setup code."); return; }
                if (Is(name,"set-content add-content out-file tee tee-object mkdir md new-item cp copy copy-item mv move move-item rename-item touch export-csv"))
                {
                    if (args.Exists(Sensitive)) Alert("Sensitive file","May read or change a sensitive file.");
                    else Warn("File changes","Creates, moves or writes local data.");
                    return;
                }
                if (Is(name,"rg grep findstr select-string sls"))
                {
                    Inspect("Text search","Searches text for the specified pattern.");
                    if (args.Contains("--pre") || args.Exists(a=>a.StartsWith("--pre="))) Unknown();
                    if (name=="rg" && args.Contains("--files")) return;
                    bool pattern = args.Exists(a=>Is(a,"-e --regexp -pattern -f --file") || a.StartsWith("--regexp="));
                    for (int i=0;i<args.Count;i++)
                    {
                        if (Is(args[i],"-e --regexp -pattern -g --glob -t --type -encoding -context -m --max-count")) { i++; continue; }
                        if (args[i].StartsWith("-")) continue;
                        if (!pattern) { pattern=true; continue; }
                        if (Sensitive(args[i])) Alert("Sensitive file","Searches a potentially sensitive file.");
                    }
                    return;
                }
                if (Is(name,"cat type get-content gc head tail more less get-filehash get-clipboard"))
                {
                    if (args.Exists(Sensitive) || name=="get-clipboard") Alert("Sensitive read","May expose private file or clipboard contents.");
                    else if (args.Exists(a=>a.StartsWith(@"\\") || a.StartsWith("//"))) Warn("Network path","May read from a network share.");
                    else Inspect("Local read",name=="get-filehash" ? "Calculates a file digest." : "Reads local file contents.");
                    return;
                }
                if (Is(name,"set-item set-itemproperty new-itemproperty remove-itemproperty") &&
                    args.Exists(a=>Regex.IsMatch(a,@"^(?:hk(?:cu|lm|cr|u|cc):|registry::|hkey_)")))
                { Alert("Registry change","May change Windows registry settings."); return; }
                if (Is(name,"pwd get-location where-object ? whoami ls dir gci get-childitem get-item test-path resolve-path get-command get-help get-date get-process get-service get-host hostname uname which where wc sort-object group-object measure-object select select-object format-table format-list ft fl out-string out-null convertto-json convertfrom-json"))
                {
                    if (args.Exists(a=>a.StartsWith(@"\\") || a.StartsWith("//"))) Warn("Network path","May access a network share.");
                    return;
                }
                if (name=="find" && !args.Exists(a=>Regex.IsMatch(a,@"^-(exec|ok|fprint|fls)"))) return;
                if (Regex.IsMatch(name,@"(?:^|\.)(?:rmtree|remove|unlink|delete|removeat|rmdir|truncate)$") || name=="drop" && Is(sub,"table database schema"))
                    Alert("Data loss","Can remove stored data.");
                else Unknown();
            }

            void Git(List<string> a)
            {
                int i=0;
                while (i<a.Count && Is(a[i],"-c --no-pager --git-dir --work-tree"))
                    i += a[i]=="--no-pager" ? 1 : 2;
                if (i>=a.Count) { Unknown(); return; }
                string verb=a[i++];
                int end=a.IndexOf("--",i);
                var flags=a.GetRange(i,(end<0?a.Count:end)-i);
                bool preview=flags.Contains("--dry-run") || flags.Contains("-n");
                if (verb=="branch" && (flags.Count==0 || flags.Contains("--list") || flags.Contains("--show-current")) &&
                    !flags.Exists(f=>Is(f,"-d -m -c --delete --move --copy"))) return;
                if (verb=="rm" && preview) return;
                if (verb=="rm" && flags.Contains("--cached") || verb=="restore" && flags.Contains("--staged") && !flags.Contains("--worktree") && !flags.Contains("-w"))
                    Warn("Git index","Changes staged files in the Git index.");
                else if (verb=="show" && flags.Exists(Sensitive))
                    Alert("Sensitive read","May display sensitive file contents from Git.");
                else if (verb=="clean")
                {
                    if (preview || flags.Exists(f=>Regex.IsMatch(f,@"^-[dfixqn]*n[dfixqn]*$"))) return;
                    Alert("Git clean","Can delete untracked files from the working tree.");
                }
                else if (verb=="reset" && flags.Contains("--hard") || verb=="restore" || verb=="rm")
                    Alert("Git changes","May discard local work or remove tracked files.");
                else if (verb=="push" && !preview && flags.Exists(f=>f.StartsWith("--force") || f.StartsWith("+") || Is(f,"-f --delete -d --mirror")))
                    Alert("Remote history","Can overwrite or remove remote Git references.");
                else if (Is(verb,"push fetch pull clone ls-remote"))
                    Warn("Remote Git",verb=="push" && !preview ? "Publishes commits to a remote." : "Contacts a Git remote.");
                else if (flags.Exists(f=>f=="--output" || f.StartsWith("--output="))) Warn("File output","Git can write its output to a file.");
                else if (flags.Contains("--ext-diff") || flags.Contains("--exec")) Unknown();
                else if (!Is(verb,"status diff log show rev-parse ls-files ls-tree grep blame version --version help --help"))
                    Warn("Git operation","Check the effects on the repository.");
            }
        }
    }
}
