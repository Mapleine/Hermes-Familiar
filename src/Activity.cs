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
        public int Count, Requests, Completions, ArtPose, StudyPose;
        // Keep child lifetimes separate from the short-lived tool reactions.
        bool liveChildren;
        int loggedCalls;
        double lastStart, quietUntil, thinkingSince, finishThinking, reviewUntil;
        // The log carries a session tag. One-shot plugin pulses do not.
        readonly HashSet<string> ended = new HashSet<string>();
        readonly HashSet<string> quietReviews = new HashSet<string>();
        string foreground;
        internal bool IgnorePulse(double now)
        {
            return now < quietUntil || (foreground == null && quietReviews.Count > 0 && now < reviewUntil);
        }

        void Finish(string session, Mood outcome, double now)
        {
            if (ended.Count >= 128) ended.Clear();
            ended.Add(session);
            if (foreground != null && session != foreground) return;
            foreground = null;
            loggedCalls = 0;
            quietUntil = now + 6;
            Cue(outcome, now);
            Busy = 0;
        }
        public bool Delegating { get { return liveChildren || loggedCalls > 0; } }

        internal void SetChildren(bool active, double now)
        {
            if (liveChildren == active) return;
            liveChildren = active;
            loggedCalls = 0;
            LastTime = now;
            Count++;
        }

        static int StudyKind(string name)
        {
            if (Regex.IsMatch(name, @"(?:^|[_.:-])(?:reflect|reflection|self_reflect|background_review|review_memory)(?:$|[_.:-])")) return 0;
            if (Regex.IsMatch(name, @"(?:^|[_.:-])(?:learn|learning|skill_manage|skill_create|skill_update)(?:$|[_.:-])")) return 1;
            if (Regex.IsMatch(name, @"(?:^|[_.:-])(?:memory|remember|memorize)(?:$|[_.:-])")) return 2;
            return -1;
        }
        public static int ArtKind(string name)
        {
            if (Regex.IsMatch(name, @"(?:^|[_.:-])(?:forge_model3d|model3d|blender|generate_3d|mesh_generate)(?:$|[_.:-])")) return 2;
            if (Regex.IsMatch(name, @"(?:^|[_.:-])(?:forge_sprite|forge_tileset|pixelize|pixel_art|sprite_generate)(?:$|[_.:-])")) return 1;
            if (Regex.IsMatch(name, @"(?:^|[_.:-])(?:image_gen(?:erate|eration)?|generate_image|edit_image|image_edit|comfyui|model_forge_image|illustrate|draw_image)(?:$|[_.:-])")) return 0;
            return -1;
        }
        public bool Waiting
        {
            get
            {
                return pending.Count > 0;
            }
        }

        public double LastTime = -100, Until, Busy;
        readonly Dictionary<string, double> pending = new Dictionary<string, double>();
        static readonly Regex Log = new Regex(@"^\d{4}-\d\d-\d\d \d\d:\d\d:\d\d[,.]\d+ (?:INFO|WARNING|ERROR|CRITICAL) (?:\[(?<session>[^\]]{1,160})\] )?([a-z_.]+): (.*)$", RegexOptions.CultureInvariant);
        static readonly Regex Tool = new Regex(@"^[Tt]ool ([a-zA-Z0-9_.:-]+) (completed|failed|returned error|cancelled|started|timed out)\b");
        static readonly Regex Request = new Regex(@"request_id=([a-zA-Z0-9_.:-]+)");
        public static Mood Category(string name)
        {
            string n = name.ToLowerInvariant();
            if (Regex.IsMatch(n, @"(?:^|[_.:-])(?:ssh|scp|sftp|rsync|network|remote_exec|remote_shell|port_forward|tunnel)(?:$|[_.:-])")) return Mood.Traveling;
            if (n == "delegate_task" || n == "spawn_agent" || n == "subagent") return Mood.Delegating;
            if (n == "computer_use" || n == "computer_use_run_steps") return Mood.Processing;
            if (StudyKind(n) >= 0) return Mood.Study;
            if (ArtKind(n) >= 0) return Mood.Art;
            if (Regex.IsMatch(n, "rookery_|music|midi|utau|musescore|synthv|lilypond|compose_song|suno|udio_generate|synthesiz.*song"))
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

        public void Cue(Mood m, double now, bool start = false, int pose = 0)
        {
            Count++;
            LastTime = now;
            finishThinking = 0;
            if (m == Mood.Complete && Last == Mood.Thinking && now < Busy)
                finishThinking = Math.Min(now + 1.5, thinkingSince + 1.5);
            if (m == Mood.Idle)
            {
                Last = m;
                Until = Busy = 0;
                return;
            }

            if (m == Mood.Art) ArtPose = pose;
            if (m == Mood.Study) StudyPose = pose;
            if (m == Mood.Complete) Completions++;
            Busy = Library.IsComputer(m) ? now + 4 : m == Mood.Complete ? 0 : now + 90;
            // A generic completion often follows a more specific tool-start event.
            if ((Last == Mood.Composing || Last == Mood.Art) && now < Until && (m == Mood.Writing || m == Mood.Thinking))
                return;
            if (Last == Mood.Traveling && now < Until && m == Mood.Writing) return;
            if (m == Mood.Thinking && now < Until && Last != Mood.Complete && Last != Mood.Approval && Last != Mood.Idle)
                return;
            if (m == Mood.Thinking) thinkingSince = now;
            Last = m;
            Until = Math.Max(now, finishThinking) + (m == Mood.Compressing ? 90 : Library.IsComputer(m) ? 3 : m == Mood.Study ? (start ? 60 : 6) : m == Mood.Art ? (start ? 90 : 5) : m == Mood.Traveling ? 8 : m == Mood.Composing ? 28 : m == Mood.Complete ? 4 : m == Mood.Error ? 4.5 : start ? 25 : m == Mood.Downloading ? 6.5 : 3.6);
        }

        public void Line(string line, double now)
        {
            Match log = Log.Match(line);
            if (!log.Success)
                return;
            string source = log.Groups[1].Value, v = log.Groups[2].Value.TrimEnd('\r');
            string session = log.Groups["session"].Value;
            bool start = source == "agent.turn_context" && v.StartsWith("conversation turn:");
            bool end = (source == "agent.conversation_loop" || source == "agent.turn_finalizer") && v.StartsWith("Turn ended: reason=");
            bool review = v.EndsWith(" origin=background_review", StringComparison.Ordinal);
            if (start && !review)
            {
                foreground = session;
                ended.Remove(session);
                quietReviews.Remove(session);
                quietUntil = 0;
                Until = Busy = 0;
            }
            else if (ended.Contains(session) && source != "approval.gate")
            {
                // A post-turn review can share the same tag and produce many tool calls.
                if (start && review && quietReviews.Count < 128)
                {
                    quietReviews.Add(session);
                    reviewUntil = now + 180;
                }
                if (end && review && quietReviews.Remove(session) && foreground == null)
                    quietUntil = Math.Max(quietUntil, now + 1);
                return;
            }
            if (source == "agent.conversation_compression")
            {
                if (v.StartsWith("context compression started:")) Cue(Mood.Compressing, now);
                else if (Last == Mood.Compressing && (v.StartsWith("context compression done:") || v.StartsWith("context compression failed:")))
                {
                    Until = now;
                    Cue(Mood.Thinking, now);
                }
            }
            else if (source == "approval.gate")
            {
                string id = Request.Match(v).Groups[1].Value;
                if (v.StartsWith("Approval prompt handed") || v.StartsWith("Approval wait started"))
                {
                    // Handoff and wait-start can describe the same request.
                    if (!pending.ContainsKey(id)) Requests++;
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
            else if (start)
            {
                if (review)
                    Cue(Mood.Study, now, true);
                else
                {
                    if (Last == Mood.Study) Until = now;
                    Cue(Mood.Thinking, now);
                }
            }
            else if (source == "agent.conversation_loop" && v.StartsWith("API call #"))
            {
                Cue(Mood.Thinking, now);
            }
            else if (end)
            {
                // A background review shares its parent's session ID. It never
                // earns a second completion jingle or ends a new foreground turn.
                if (review)
                {
                    if (Last == Mood.Study) { Until = Math.Min(Until, now + 2); Busy = 0; }
                    return;
                }
                string reason = v.Substring("Turn ended: reason=".Length).Split(' ')[0];
                if (reason.Contains("interrupt") || reason.Contains("cancel"))
                    Finish(session, Mood.Idle, now);
                else if (reason.Contains("error") || reason.Contains("failed") || reason.Contains("timeout") || reason.Contains("max_iterations") || reason.Contains("length"))
                    Finish(session, Mood.Error, now);
                else if (reason.StartsWith("text_response") || reason == "success" || reason == "completed")
                    Finish(session, Mood.Complete, now);
                else
                    Finish(session, Mood.Idle, now);
            }
            else if (source == "agent.tool_executor")
            {
                Match hit = Tool.Match(v);
                if (!hit.Success)
                    return;
                string status = hit.Groups[2].Value;
                // Some logs carry paired starts and finishes. A background
                // dispatch can return early, so live hooks take precedence.
                string name = hit.Groups[1].Value.ToLowerInvariant();
                var category = Category(name);
                if (category == Mood.Delegating)
                {
                    if (liveChildren) return;
                    if (status == "started")
                    {
                        lastStart = now;
                        loggedCalls++;
                        Count++;
                        LastTime = now;
                        return;
                    }
                    if (loggedCalls > 0) loggedCalls--;
                    category = Mood.Thinking;
                }
                if (status == "cancelled")
                    Cue(Mood.Idle, now);
                else if (status == "completed" || status == "started")
                {
                    if (Last == Mood.Art && status == "completed" &&
                        Regex.IsMatch(name, @"^(terminal|shell|bash|powershell|execute_code|run_python|write_file|edit_file|patch|apply_patch)$"))
                        Until = Math.Min(Until, now + 5);
                    Cue(category, now, status == "started", category == Mood.Study ? StudyKind(name) : ArtKind(name));
                }
                else
                    Cue(Mood.Error, now);
            }
            else if (source == "tools.web_tools" && (v.StartsWith("Web search") || v.StartsWith("Extracting")))
                Cue(Mood.Researching, now, true);
            else if (source == "tools.vision_tools" && v.StartsWith("vision_analyze"))
                Cue(Mood.Reading, now, true);
            else if (source == "run_agent" && v.StartsWith("Interrupt requested"))
            {
                Finish(session, Mood.Idle, now);
            }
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

            if (now - lastStart > 1800) loggedCalls = 0; // Lost log tail after a crash.
            if (Delegating) return Mood.Delegating;
            if (now < finishThinking) return Mood.Thinking;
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
        readonly byte[] buf = new byte[262144];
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
        Dictionary<string, EventWaitHandle> handles = new Dictionary<string, EventWaitHandle>();
        public Signals()
        {
            foreach (string m in new[]
            {
                "Traveling", "Pointer", "Typing", "Processing", "Permission", "Thinking", "Downloading", "Writing", "Reading", "Researching",
                "Composing", "Painting", "PixelArt", "Sculpting", "Reflecting", "Learning", "Remembering", "Error", "Complete"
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
            // The plugin owns this event. Close our probe immediately so a
            // plugin exit also clears the cue, even after a crash.
            EventWaitHandle probe;
            bool active = false;
            try
            {
                if (EventWaitHandle.TryOpenExisting(@"Local\Moonleaf_Hermes_Delegating", out probe))
                    using (probe) active = probe.WaitOne(0);
            }
            catch (UnauthorizedAccessException) { }
            a.SetChildren(active, now);
            foreach (var p in handles)
                if (p.Value.WaitOne(0))
                {
                    if (a.IgnorePulse(now) && p.Key != "Permission") continue;
                    int pose = p.Key == "Painting" ? 0 : p.Key == "PixelArt" ? 1 : p.Key == "Sculpting" ? 2 : -1;
                    int study = p.Key == "Reflecting" ? 0 : p.Key == "Learning" ? 1 : p.Key == "Remembering" ? 2 : -1;
                    if (study >= 0) a.Cue(Mood.Study, now, true, study);
                    else if (pose >= 0) a.Cue(Mood.Art, now, true, pose);
                    else a.Cue((Mood)Enum.Parse(typeof(Mood), p.Key), now, true);
                }
        }

        public void Dispose()
        {
            foreach (var h in handles.Values)
                h.Dispose();
        }
    }
}
