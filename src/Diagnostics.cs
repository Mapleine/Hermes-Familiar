using System;
using System.Collections.Generic;
using System.Text.RegularExpressions;

namespace Moonleaf
{
    internal sealed partial class Risk
    {
        sealed partial class Scan
        {
            static bool EventFilter(string input, ref int at)
            {
                int close = input.IndexOf('}',at);
                if (close < 0 || close-at > 512) return false;
                string body = input.Substring(at+2, close-at-2);
                foreach (string pair in body.Trim().TrimEnd(';').Split(';'))
                    if (!Regex.IsMatch(pair, @"(?i)^\s*(logname|providername|id|level)\s*=\s*('[\w ./-]+'|""[\w ./-]+""|\d+(?:,\s*\d+)*)\s*$"))
                        return false;
                at = close;
                return true;
            }

            void Diagnostics(string name, List<string> raw, List<string> args)
            {
                if (args.Exists(a=>Sensitive(a)))
                    Alert("Sensitive read","The query refers to a potentially sensitive file.");
                if (args.Exists(a=>a.Contains("$") || a.Contains("\x60") || a.StartsWith("@") && a!="@filter"))
                    Warn("Dynamic query","A variable or expression determines part of this query.");
                if (args.Exists(a=>Regex.IsMatch(a,@"^-(computer|cim|session|cred|asjob|namespace|inputobject|resourceuri|outvariable|pipelinevariable)|^[/\\]{2}")))
                    Warn("Query scope","Check the session, target computer and credentials used for this query.");
                if (name.StartsWith("get-") || Is(name,"gcim gwmi"))
                {
                    string allowed = name=="get-winevent" ? "-logname -maxevents -oldest -filterhashtable -listlog -listprovider -providername" :
                        name.StartsWith("get-net") ? "-localport -remoteport -state -localaddress -remoteaddress -owningprocess -enabled -direction -action -displayname -name" :
                        "-classname -class -property -filter -keyonly";
                    if (args.Exists(a=>a.StartsWith("-") && !Is(a,allowed+" -erroraction -ea")))
                        Warn("Query options","Check additional diagnostic options and where the query runs.");
                }
                if (name=="nvidia-smi")
                {
                    if (raw.Exists(a=>!Regex.IsMatch(a,@"^(?:-q|-L|--list-gpus|--query|--query-(?:gpu|compute-apps|accounted-apps)=[\w.,%-]+|--format=csv(?:,noheader|,nounits)*|--id=[\w:.-]+)$")))
                        Warn("GPU options","Check the GPU options. Some modes change device settings or write a report.");
                    else Inspect("GPU query","Lists graphics devices or reads GPU usage and memory statistics.");
                }
                else if (name=="netstat" || name.StartsWith("get-net"))
                {
                    if (name=="netstat" && args.Exists(a=>!Regex.IsMatch(a,@"^(?:-[abefnopqrstux]+|tcp6?|udp6?)$")))
                        Warn("Network options","Check the network diagnostic options and target.");
                    else Inspect("Network status","Lists local connections, listening ports or firewall rules.");
                }
                else if (name=="get-winevent")
                {
                    if (args.Contains("-path") || args.Contains("-filterxml"))
                        Warn("Event source","Check the supplied event archive or XML query.");
                    else Inspect("Event log query","Reads Windows event records. Output may include account names or addresses.");
                }
                else if (args.Exists(a=>Regex.IsMatch(a,@"^win32_(?:processor|videocontroller|computersystem|operatingsystem|physicalmemory|logicaldisk|diskdrive|baseboard|bios|networkadapter|computersystemproduct)$")))
                    Inspect("Hardware query","Reads Windows hardware or operating system information through CIM.");
                else Warn("CIM query","Check the requested management class, provider and data returned.");
            }

            // Only literal disposable files. Never infer safety from words
            // such as "temp" in the description, a parent folder or another stage.
            static bool TemporaryFile(string path)
            {
                string p = path.ToLowerInvariant().Replace('\\','/');
                if (p.Length>512 || p.Contains("..") || p.Contains("//") || Sensitive(p)) return false;
                return Regex.IsMatch(p,@"^(?:/tmp/|/var/tmp/|\$env:temp/|%temp%/|[a-z]:/users/[\w.-]+/appdata/local/temp/)[\w.-]+\.(?:tmp|chunk|part)(?:[.-]?\d+)?$");
            }
            static bool TemporaryRemoval(List<string> args)
            {
                var targets = args.FindAll(a=>!Is(a,"-literalpath -path -force -f --"));
                return targets.Count>0 && targets.TrueForAll(TemporaryFile);
            }
            void Cleanup()
            {
                Warn("Temp cleanup","Deletes named temporary files. Check that no unfinished transfer still needs them.");
            }
        }
    }
}
