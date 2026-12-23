using System;
using System.Collections.Generic;
using System.IO;
using System.Text.RegularExpressions;

namespace Moonleaf
{
    // Animation only. No marker is opened, acknowledged or sent to Activity.
    internal sealed class AstraInbox
    {
        static readonly Regex Name = new Regex(@"\A([0-9a-f]{32})\.(run|done|cancelled|failed)\z");
        static readonly string[] Priority = { "", "done", "cancelled", "failed" };
        readonly string root;
        readonly DateTime connected;
        internal int Count { get; private set; }
        internal string Outcome { get; private set; }

        internal AstraInbox(string root, DateTime connected)
        {
            this.root = root;
            this.connected = connected;
            Outcome = "";
        }

        internal void Poll(DateTime utcNow)
        {
            Count = 0;
            Outcome = "";
            var active = new HashSet<string>();
            var finished = new HashSet<string>();
            DateTime latest = connected;
            int rank = 0, inspected = 0;
            try
            {
                var directory = new DirectoryInfo(root);
                if (!directory.Exists || (directory.Attributes & FileAttributes.ReparsePoint) != 0) return;
                foreach (var f in directory.EnumerateFileSystemInfos())
                {
                    if (++inspected > 256) break;
                    var file = f as FileInfo;
                    if (file == null || (file.Attributes & FileAttributes.ReparsePoint) != 0 || file.Length != 0)
                        continue;
                    var match = Name.Match(file.Name);
                    if (!match.Success) continue;
                    string id = match.Groups[1].Value, kind = match.Groups[2].Value;
                    DateTime stamp = file.LastWriteTimeUtc;
                    double age = (utcNow - stamp).TotalSeconds;
                    if (age < 0) continue;
                    if (kind == "run")
                    {
                        if (age < 12) active.Add(id);
                    }
                    else if (age < 2.5)
                    {
                        finished.Add(id);
                        int next = Array.IndexOf(Priority, kind);
                        if (stamp > latest || (stamp == latest && next > rank))
                        {
                            latest = stamp;
                            rank = next;
                        }
                    }
                }
            }
            catch (IOException) { return; }
            catch (UnauthorizedAccessException) { return; }
            catch (System.Security.SecurityException) { return; }

            active.ExceptWith(finished);
            Count = active.Count;
            if (Count == 0) Outcome = Priority[rank];
        }
    }
}
