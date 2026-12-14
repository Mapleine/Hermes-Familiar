using System;
using System.Text;
using System.IO;
using System.Text.RegularExpressions;
using System.Collections.Generic;
using System.Threading;

namespace Moonleaf
{
    // Keep the foreground reaction independent of the longer inference window.
    // Several tools can be in flight at once. Pending approvals outrank ordinary cues.
    public class Activity
    {
        public Mood Last = Mood.Idle;
        public int Count, Requests;
        public bool Waiting
        {
            get
            {
                return pending.Count > 0;
            }
        }

        public double LastTime = -100, Until, Busy;
        readonly Dictionary<string, double> pending = new Dictionary<string, double>();
        static readonly Regex Log = new Regex(@"^\d{4}-\d\d-\d\d \d\d:\d\d:\d\d[,.]\d+ (?:INFO|WARNING|ERROR|CRITICAL) (?:\[[^\]]{1,160}\] )?([a-z_.]+): (.*)$", RegexOptions.CultureInvariant);
        static readonly Regex Tool = new Regex(@"^[Tt]ool ([a-zA-Z0-9_.:-]+) (completed|failed|returned error|cancelled|started|timed out)\b");
        static readonly Regex Request = new Regex(@"request_id=([a-zA-Z0-9_.:-]+)");
        public static Mood Category(string name)
        {
            string n = name.ToLowerInvariant();
            if (Regex.IsMatch(n, "music|midi|utau|musescore|synthv|lilypond|compose_song|suno|udio_generate|synthesiz.*song"))
                return Mood.Composing;
            if (Regex.IsMatch(n, "download|fetch_file|save_url|pull_artifact"))
                return Mood.Downloading;
            if (Regex.IsMatch(n, "search|research|browse|web_|lookup|find_|grep|explore"))
                return Mood.Researching;
            if (Regex.IsMatch(n, "read|view|list|inspect|extract|vision|describe|open_file|preview|recall"))
                return Mood.Reading;
            if (Regex.IsMatch(n, "writ|edit|patch|replace|append|creat|skill_manage|save_|update"))
                return Mood.Writing;
            return Mood.Thinking;
        }

        public void Cue(Mood m, double now, bool start = false)
        {
            Count++;
            LastTime = now;
            if (m == Mood.Idle)
            {
                Last = m;
                Until = Busy = 0;
                return;
            }

            Busy = m == Mood.Complete ? 0 : now + 90;
            // A generic completion often follows a more specific tool-start event.
            if (Last == Mood.Composing && now < Until && (m == Mood.Writing || m == Mood.Thinking))
                return;
            if (m == Mood.Thinking && now < Until && Last != Mood.Complete && Last != Mood.Approval && Last != Mood.Idle)
                return;
            Last = m;
            Until = now + (m == Mood.Composing ? 28 : m == Mood.Complete ? 4 : m == Mood.Error ? 4.5 : start ? 25 : 3.6);
        }

        public void Line(string line, double now)
        {
            Match log = Log.Match(line);
            if (!log.Success)
                return;
            string source = log.Groups[1].Value, v = log.Groups[2].Value;
            if (source == "approval.gate")
            {
                string id = Request.Match(v).Groups[1].Value;
                if (v.StartsWith("Approval prompt handed") || v.StartsWith("Approval wait started"))
                {
                    Requests++;
                    if (pending.Count < 64)
                        pending[id] = now + 900;
                    Cue(Mood.Approval, now);
                }
                else if (v.StartsWith("Approval wait ended") || v.StartsWith("Approval wait interrupted"))
                {
                    pending.Remove(id);
                    Cue(v.Contains("interrupted") || v.Contains("resolved=False") || v.Contains("choice=deny") ? Mood.Error : Mood.Thinking, now);
                }
            }
            else if (source == "agent.turn_context" && v.StartsWith("conversation turn:") || source == "agent.conversation_loop" && v.StartsWith("API call #"))
            {
                Cue(Mood.Thinking, now);
            }
            else if ((source == "agent.conversation_loop" || source == "agent.turn_finalizer") && v.StartsWith("Turn ended: reason="))
            {
                string reason = v.Substring("Turn ended: reason=".Length).Split(' ')[0];
                if (reason.Contains("interrupt") || reason.Contains("cancel"))
                    Cue(Mood.Idle, now);
                else if (reason.Contains("error") || reason.Contains("failed") || reason.Contains("timeout") || reason.Contains("max_iterations") || reason.Contains("length"))
                    Cue(Mood.Error, now);
                else if (reason.StartsWith("text_response") || reason == "success" || reason == "completed")
                    Cue(Mood.Complete, now);
                else
                    Cue(Mood.Idle, now);
            }
            else if (source == "agent.tool_executor")
            {
                Match hit = Tool.Match(v);
                if (!hit.Success)
                    return;
                string status = hit.Groups[2].Value;
                if (status == "cancelled")
                    Cue(Mood.Idle, now);
                else if (status == "completed" || status == "started")
                    Cue(Category(hit.Groups[1].Value), now, status == "started");
                else
                    Cue(Mood.Error, now);
            }
            else if (source == "tools.web_tools" && (v.StartsWith("Web search") || v.StartsWith("Extracting")))
                Cue(Mood.Researching, now, true);
            else if (source == "tools.vision_tools" && v.StartsWith("vision_analyze"))
                Cue(Mood.Reading, now, true);
            else if (source == "run_agent" && v.StartsWith("Interrupt requested"))
                Cue(Mood.Idle, now);
        }

        public Mood Get(double now)
        {
            if (pending.Count > 0)
            {
                var expired = new List<string>();
                foreach (var p in pending)
                    if (p.Value <= now)
                        expired.Add(p.Key);
                foreach (string id in expired)
                    pending.Remove(id);
                if (pending.Count > 0)
                    return Mood.Approval;
            }

            if (now < Until && Last != Mood.Approval)
                return Last;
            return now < Busy ? Mood.Thinking : Mood.Idle;
        }
    }

    // Poll a short-lived, read-only shared file handle. Compare the preceding 24
    // bytes at each cursor to catch replacement even when the new file grew larger.
    public class Tail
    {
        public string Path;
        public bool Connected;
        long cursor;
        bool first = true;
        string partial = "";
        bool overflow;
        readonly byte[] buf = new byte[32768];
        byte[] mark = new byte[24];
        int size;
        public Tail(string path)
        {
            Path = path;
        }

        public void Poll(Activity a, double now)
        {
            try
            {
                using (FileStream file = new FileStream(Path, FileMode.Open, FileAccess.Read, FileShare.ReadWrite | FileShare.Delete, 4096))
                {
                    long end = file.Length;
                    if (first)
                    {
                        cursor = end;
                        first = false;
                    }

                    bool changed = end < cursor;
                    if (!changed && size > 0)
                    {
                        file.Position = cursor - size;
                        for (int i = 0; i < size; i++)
                            if (file.ReadByte() != mark[i])
                            {
                                changed = true;
                                break;
                            }
                    }

                    if (changed)
                    {
                        cursor = 0;
                        partial = "";
                        overflow = false;
                    }

                    if (end - cursor > 262144)
                    {
                        cursor = end - 262144;
                        overflow = true;
                        partial = "";
                    }

                    file.Position = cursor;
                    int n = file.Read(buf, 0, (int)Math.Min(buf.Length, end - cursor));
                    cursor += n;
                    if (n > 0)
                    {
                        int begin = 0;
                        for (int i = 0; i <= n; i++)
                        {
                            if (i < n && buf[i] != 10)
                                continue;
                            if (!overflow && partial.Length < 512)
                                partial += Encoding.ASCII.GetString(buf, begin, Math.Min(i - begin, 512 - partial.Length));
                            if (i < n)
                            {
                                if (!overflow)
                                    a.Line(partial.TrimEnd('\r'), now);
                                partial = "";
                                overflow = false;
                            }

                            begin = i + 1;
                        }
                    }

                    size = (int)Math.Min(cursor, mark.Length);
                    file.Position = cursor - size;
                    size = file.Read(mark, 0, size);
                    Connected = true;
                }
            }
            catch (IOException)
            {
                Connected = false;
                first = false;
            }
            catch (UnauthorizedAccessException)
            {
                Connected = false;
            }
        }
    }

    // Fixed event names only. No strings, paths or commands can enter via the bridge.
    public class Signals : IDisposable
    {
        Dictionary<Mood, EventWaitHandle> handles = new Dictionary<Mood, EventWaitHandle>();
        public Signals()
        {
            foreach (Mood m in new[]
            {
                Mood.Composing,
                Mood.Downloading,
                Mood.Writing,
                Mood.Reading,
                Mood.Researching,
                Mood.Thinking
            }

            )
            {
                try
                {
                    handles[m] = new EventWaitHandle(false, EventResetMode.AutoReset, @"Local\Moonleaf_Hermes_" + m);
                }
                catch (UnauthorizedAccessException)
                {
                }
                catch (WaitHandleCannotBeOpenedException)
                {
                }
            }
        }

        public void Poll(Activity a, double now)
        {
            foreach (var p in handles)
                if (p.Value.WaitOne(0))
                    a.Cue(p.Key, now, true);
        }

        public void Dispose()
        {
            foreach (var h in handles.Values)
                h.Dispose();
        }
    }
}
