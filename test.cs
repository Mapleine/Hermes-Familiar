using System;
using System.IO;
using System.Diagnostics;
using System.Threading;
using System.Collections.Generic;
using Moonleaf;

class Test
{
    static void Check(bool b, string why)
    {
        if (!b)
            throw new Exception(why);
        Console.WriteLine("PASS " + why);
    }

    static string L(string msg)
    {
        return "2026-12-13 10:30:33,012 INFO [test-01] " + msg + "\r\n";
    }

    static void Main(string[] args)
    {
        var a = new Activity();
        var counts = new Dictionary<Mood, int>();
        double now = 1;
        if (args.Length > 0)
        {
            using (var fs = new FileStream(args[0], FileMode.Open, FileAccess.Read, FileShare.ReadWrite | FileShare.Delete))
            using (var reader = new StreamReader(fs))
            {
                string line;
                while ((line = reader.ReadLine()) != null)
                {
                    int n = a.Count;
                    a.Line(line, now++);
                    if (a.Count != n)
                    {
                        int value;
                        counts.TryGetValue(a.Last, out value);
                        counts[a.Last] = value + 1;
                    }
                }
            }

            foreach (var p in counts)
                Console.WriteLine(p);
            Console.WriteLine("Last state " + a.Get(now));
        }

        a = new Activity();
        string file = Path.GetTempFileName();
        File.WriteAllText(file, L("agent.tool_executor: tool read_file completed (0.1s, 32 chars)"));
        Tail tail = new Tail(file);
        tail.Poll(a, 0);
        Check(a.Count == 0 && tail.Connected, "starts at EOF");
        File.AppendAllText(file, L("agent.turn_context: conversation turn: session=mock"));
        tail.Poll(a, 1);
        Check(a.Get(1) == Mood.Thinking, "thinking");
        File.AppendAllText(file, L("agent.tool_executor: tool read_file completed").TrimEnd());
        tail.Poll(a, 2);
        Check(a.Count == 1, "partial line");
        File.AppendAllText(file, "\r\n" + L("agent.conversation_loop: API call #2:"));
        tail.Poll(a, 3);
        Check(a.Get(3) == Mood.Reading, "read is held across adjacent API call");
        File.WriteAllText(file, L("agent.tool_executor: tool patch completed"));
        tail.Poll(a, 4);
        Check(a.Get(4) == Mood.Writing, "truncation");
        File.WriteAllText(file, L("agent.tool_executor: tool web_search completed (0.1s, 32758 chars)"));
        tail.Poll(a, 5);
        Check(a.Get(5) == Mood.Researching, "larger replacement");
        a.Line(L("approval.gate: Approval prompt handed to gateway notifier (request_id=123, session=mock)"), 6);
        a.Line(L("approval.gate: Approval prompt handed to gateway notifier (request_id=456, session=mock)"), 7);
        a.Line(L("approval.gate: Approval wait ended (state=set, resolved=True, choice=once, request_id=456, session=mock)"), 8);
        a.Line(L("agent.tool_executor: tool terminal completed"), 9);
        Check(a.Get(10) == Mood.Approval, "overlapping approvals");
        a.Line(L("approval.gate: Approval wait ended (state=set, resolved=True, choice=once, request_id=123, session=mock)"), 11);
        Check(a.Get(11) == Mood.Thinking, "resolved approval");
        a.Line(L("agent.tool_executor: Tool write_file returned error (1.2s)"), 12);
        Check(a.Get(12) == Mood.Error, "error");
        a.Line(L("agent.conversation_loop: Turn ended: reason=text_response(finish_reason=stop)"), 13);
        Check(a.Get(13) == Mood.Complete && a.Get(18) == Mood.Idle, "turn completion expires");
        a.Line(L("agent.tool_executor: tool music_generate completed"), 19);
        Check(a.Get(19) == Mood.Composing, "music tool");
        a.Line(L("agent.tool_executor: tool download_file completed"), 20);
        Check(a.Get(20) == Mood.Downloading, "download tool");
        int before = a.Count;
        a.Line(L("unrelated.service: tool patch completed"), 21);
        a.Line("tool terminal completed", 21);
        Check(before == a.Count, "unrelated lines ignored");
        File.Delete(file);
        using (var signals = new Signals())
        {
            var pi = new ProcessStartInfo("python", "-B test_bridge.py");
            pi.UseShellExecute = false;
            using (Process proc = Process.Start(pi))
            {
                proc.WaitForExit();
                Check(proc.ExitCode == 0, "plugin registration and event selection");
            }

            signals.Poll(a, 22);
            Check(a.Get(22) == Mood.Composing, "bridge to host IPC");
        }

        a.Line(L("agent.tool_executor: Tool write_file completed"), 23);
        a.Line(L("agent.tool_executor: Tool patch completed"), 24);
        a.Cue(Mood.Thinking, 25);
        Check(a.Get(42) == Mood.Composing && a.Get(51) == Mood.Thinking, "composing survives generic events and expires");
        a.Cue(Mood.Composing, 52, true);
        a.Cue(Mood.Complete, 53);
        Check(a.Get(53) == Mood.Complete, "completion takes priority");
        Library art = new Library();
        int outside = 0;
        for (int k = 0; k < 36; k++)
        {
            art.TimeMode = k % 4 + 1;
            art.Variant = k % 3;
            art.WeatherMode = 1;
            var m = (Mood)(k % 14);
            art.Draw(m, k, k * 11);
            var sample = (int[])art.px.Clone();
            for (int w = 2; w <= 7; w++)
            {
                art.WeatherMode = w;
                art.Draw(m, k, k * 11);
                for (int j = 0; j < sample.Length; j++)
                    if (sample[j] != art.px[j])
                    {
                        if (!art.IsGlass(j))
                            throw new Exception("Indoor weather at " + j + " setting " + w);
                        outside++;
                    }
            }
        }

        art.PreviewClock = new DateTime(2026, 11, 13, 0, 0, 5);
        art.Draw(Mood.Idle, 0, 0);
        var normal = (int[])art.px.Clone();
        art.PreviewClock = new DateTime(2026, 12, 13, 0, 0, 5);
        art.Draw(Mood.Idle, 0, 0);
        int sleigh = 0;
        for (int j = 0; j < normal.Length; j++)
            if (normal[j] != art.px[j])
            {
                if (!art.IsGlass(j))
                    throw new Exception("Santa indoors");
                sleigh++;
            }

        Check(sleigh > 70, "December flight confined to glass");
        art.PreviewClock = new DateTime(2026, 12, 13, 0, 0, 30);
        Check(outside > 5000, "all weather confined to glass in 216 comparisons");
        Check(Library.HitsRadio(0, 95) && !Library.HitsRadio(141, 100), "radio and cat hit areas");
        int count = 0;
        for (int ch = 0; ch < 3; ch++)
        {
            foreach (var mid in Directory.GetFiles(Radio.StationFolder(ch), "*.mid"))
            {
                var song = new Score(mid);
                Check(song.Frames > Score.Rate * 60 && song.Frames < Score.Rate * 115, "tempo and timing of " + Path.GetFileName(mid));
                count++;
            }
        }

        Check(count == 12, "three radio stations");
        var variants = new HashSet<int>();
        for (int theme = 0; theme < Library.Themes.Length; theme++)
        {
            art.Theme = theme;
            art.Variant = 0;
            art.Draw(Mood.Hello, 3, 85);
            if ((art.px[(Library.Y + 88) * Library.W + Library.X + 88] & 0xffffff) != 0xff7d88)
                throw new Exception("Smile changed in " + theme);
            if (theme == 6)
                continue;
            art.Draw(Mood.Idle, 2, 5);
            variants.Add(art.px[(Library.Y + 14) * Library.W + Library.X + 88]);
        }

        Check(variants.Count == 10, "ten palettes with a consistent smile");
        art.Theme = 0;
        for (int idx = 0; idx < Options.Names.Length; idx++)
        {
            var data = Options.Sound(idx, 35);
            int peak = 0;
            foreach (short s in data)
                peak = Math.Max(peak, Math.Abs((int)s));
            Check(idx == 0 ? peak == 0 : peak > 50 && peak < 4000, "chime " + Options.Names[idx] + " peak " + peak);
        }

        for (int theme = 0; theme < Library.Themes.Length; theme++)
        {
            art.Theme = theme;
            art.Variant = 1;
            art.Draw(Mood.Tea, 0, 5);
            if ((art.px[(90 + Library.Y) * Library.W + 90 + Library.X] & 0xffffff) != 0x653326)
                throw new Exception("Cookie " + theme);
            art.Variant = 2;
            art.Draw(Mood.Tea, 0, 5);
            if ((art.px[(101 + Library.Y) * Library.W + 82 + Library.X] & 0xffffff) != 0xd92e50)
                throw new Exception("Berry " + theme);
        }

        art.Theme = 0;
        Check(true, "snack colors across every palette");
        var sw = Stopwatch.StartNew();
        var seen = new HashSet<int>();
        Check(Library.LightAt(new DateTime(2026, 12, 13, 13, 0, 0)) == 2 && Library.LightAt(new DateTime(2026, 12, 13, 0, 0, 0)) == 4, "day and night");
        foreach (Mood m in Enum.GetValues(typeof(Mood)))
            for (int v = 0; v < Library.PoseCount(m); v++)
            {
                var unique = new HashSet<int>();
                for (int k = 0; k < 32; k++)
                {
                    art.Variant = v;
                    art.TimeMode = 1 + k % 4;
                    art.WeatherMode = 1 + k % 7;
                    art.Draw(m, k, k);
                    if (art.HandsDrawn != 2)
                        throw new Exception("Hands " + art.HandsDrawn + " " + m + " " + v + " " + k);
                    for (int y = 91; y < 118; y++)
                        for (int x = 23; x <= 153; x++)
                            if (art.px[(y + Library.Y) * Library.W + x + Library.X] == 0)
                                throw new Exception("Transparent at " + x + "," + y);
                    int hash = 23;
                    foreach (int pixel in art.px)
                        hash = unchecked(hash * 31 + pixel);
                    unique.Add(hash);
                    if (k == 3)
                        seen.Add(hash);
                }

                if (unique.Count < 20)
                    throw new Exception("too few frames: " + m);
            }

        Check(seen.Count == 44, "44 distinct animated scenes");
        Console.WriteLine("1408 renders + pixel hashing, ms = " + sw.ElapsedMilliseconds);
    }
}
