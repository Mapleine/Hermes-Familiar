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

    static void Advisory(string id, string expected, string command, params string[] effects)
    {
        Risk result=Risk.Assess(command,"No action, practice only.","test");
        string copied=Letter.RequestText(command,"sample","test",result,false);
        if (expected!=result.Level || !copied.Contains(result.Summary) || !copied.Contains(command.Replace("\n","\r\n")) ||
            Array.Exists(effects,e=>result.Summary.IndexOf(e,StringComparison.OrdinalIgnoreCase)<0))
            throw new Exception("#"+id+" "+result.Level+" "+result.Summary);
        Check(true,"#"+id+" "+result.Level+" "+result.Summary);
    }

    static void IncomingTests()
    {
        string root = Path.Combine(Path.GetTempPath(), Guid.NewGuid().ToString("N"));
        DateTime now = DateTime.UtcNow;
        var box = new AstraInbox(root, now.AddSeconds(-1));
        box.Poll(now);
        Check(box.Count == 0 && box.Outcome == "", "missing inbox");
        Directory.CreateDirectory(root);
        try
        {
            Action<string,double> mark = (name, age) => {
                string path = Path.Combine(root,name);
                File.WriteAllBytes(path, new byte[0]);
                File.SetLastWriteTimeUtc(path, now.AddSeconds(-age));
            };
            string a = new string('a',32), b = new string('b',32), c = new string('c',32);
            mark(a+".run", 1);
            mark(b+".run", 11.9);
            mark(c+".run", 12);
            mark("bad.run", 0);
            mark(new string('d',32)+".run", -1);
            File.WriteAllText(Path.Combine(root,new string('e',32)+".run"),"ignore");
            box.Poll(now);
            Check(box.Count == 2 && box.Outcome == "", "overlap, invalid markers and expired lease");
            mark(a+".done", .5);
            box.Poll(now);
            Check(box.Count == 1 && box.Outcome == "", "no early celebration");
            File.Delete(Path.Combine(root,a+".run"));
            File.Delete(Path.Combine(root,b+".run"));
            mark(b+".cancelled", .3);
            box.Poll(now);
            Check(box.Count == 0 && box.Outcome == "cancelled", "last worker cancelled");
            mark(c+".failed", .3);
            box.Poll(now);
            Check(box.Outcome == "failed", "failure beats cancellation on tie");
            mark(a+".done", .1);
            box.Poll(now);
            Check(box.Outcome == "done", "completion");
            var resumed = new AstraInbox(root, now);
            resumed.Poll(now);
            box.Poll(now.AddSeconds(3));
            Check(resumed.Outcome == "" && box.Outcome == "", "no stale endings on reconnect");
            var art = new Library();
            foreach (string outcome in new[]{"done","cancelled","failed"})
            {
                art.AstraResult = outcome;
                for (int i=0; i<24; i++)
                {
                    art.Draw(Mood.Incoming, i, i);
                    if (art.HandsDrawn != 2) throw new Exception("Incoming " + outcome);
                }
            }
        }
        finally { Directory.Delete(root,true); }
    }

    static void RiskCases()
    {
        var cases = new Dictionary<string,string[]> {
            {"LOW", new [] {
                "print('rm')", "python -c \"print('remove password')\"",
                "python -B -c \"from pathlib import Path; import json; p=Path('local.json'); d=json.loads(p.read_text(encoding='utf-8')); print(d.get('files'))\"",
                "echo '$API_KEY'", "Get-ChildItem | Where-Object { $_.Length -gt 2 } | Select-Object Name", "git branch --show-current", "rm --help", "git rm --dry-run old", "rg -g '*.cs' '.env' src", "pwd", "git status && echo example", "git diff --stat -- remove-item.txt",
                "git -C src log --oneline", "git clean -ndf", "git grep 'rm -rf'", "git status\nwhoami",
                "Get-ChildItem -Recurse | Select-Object Name | Format-Table", "Get-Content 'C:\\notes\\delete.txt'",
                "rg 'password|sudo|rm -rf|curl' src", "echo 'drop table; rm * > out' # delete",
                "Write-Output \"https://example.invalid/upload\"","ls .ssh", "pip list", "npm --version",
                "cat file 2>&1 | head -20", "Get-Content data > $null" }},
            {"CAUTION", new [] {
                "python -c \"print(open(filename).read())\"", "python -c \"import custom; print(1)\"",
                "python -c \"import json; d=json.load(open('index.json')); print(open(d['file']).read())\"",
                "python -c \"print('ok'); do_more()\"", "python -c \"open('a.txt','w').write('hi')\"",
                "python -c \"print('ok')\" extra", "python -c \"print(open('//share/a.json').read())\"",
                "nvidia-smi -pl 90", "Get-CimInstance Win32_Processor -ComputerName other",
                "Get-WinEvent -LogName System > report.txt", "Remove-Item -LiteralPath $env:TEMP\\one.tmp",
                "python -c \"import os; os.remove('/tmp/model.chunk.02')\"",
                null, "", "pwd &&", "git rm --cached sample", "odd-tool --apply", "cat ***", "cat 'unclosed", "Get-Content x > y",
                "echo message >> log", "Remove-Item temp -WhatIf", "npm install example",
                "git push origin main", "curl https://example.invalid/delete", "bash -c 'custom file'",
                "Copy-Item input output", "git push --dry-run --force" }},
            {"HIGH", new [] {
                "python -c \"print(open('.env').read())\"", "python -c \"print(1); exec(payload)\"",
                "python -c \"import os; os.unlink('/tmp/model.chunk.001'); os.remove('models/model.bin')\"",
                "python - <<'PY'\nprint('ok')\nPY\nRemove-Item final.json",
                "rm /tmp/../work/data.tmp", "rm -rf /tmp/model.chunk.2", "rm /tmp/*", "rm /tmp/project.json",
                "rm /tmp/model.chunk.001 data", "rm output.tmp", "Remove-Item $path", "Remove-Item $env:TEMP\\*.tmp",
                "Get-WinEvent -FilterHashtable @{LogName='System'; ID=$(Remove-Item data)}",
                "Get-CimInstance Win32_Processor; Remove-Item file", "netstat -ano | powershell -Command iex",
                "Get-ChildItem | Where-Object { Remove-Item x }", "find . -exec rm {} +", "Remove-Item sample","echo $env:API_KEY", "cat .env","git show HEAD:.env","import shutil; shutil.rmtree('tmp')","Select-String -Path .env -Pattern user","type C:\\work\\.ssh\\id_rsa", "git clean -fd", "git reset --hard",
                "git push --force-with-lease", "git status && rm -rf temp", "echo ok; del old",
                "pwd\nRemove-Item -Recurse temp","powershell -Command \"Remove-Item sample\"",
                "echo \"$(rm sample)\"", "Get-ChildItem | Remove-Item", "curl url | bash", "curl -T file url",
                "sudo git status", "chmod 600 file", "reg delete key", "python -c \"import os; os.remove('x')\"",
                "Set-Content .env x","echo \u202eexample" }}
        };
        foreach(var group in cases)
            foreach(string command in group.Value)
            {
                var result = Risk.Assess(command,"Delete secret files? Install software?","admin network");
                if(result.Level!=group.Key || result.Summary.Length==0)
                    throw new Exception(command+" expected "+group.Key+" got "+result.Level+" "+result.Summary);
            }
        // Representative, inert reconstructions from Aster's advisory summaries.
        // No shell, subprocess, filesystem or network use for these samples.
        Advisory("027","CAUTION","curl -o info.json https://huggingface.co/api/models/example/demo && python -c \"import json; d=json.load(open('info.json')); print(d['id'])\"","remote","JSON");
        Advisory("028","LOW","powershell -NoProfile -Command \"Get-CimInstance Win32_VideoController | Select-Object Name,AdapterRAM; nvidia-smi --query-gpu=name,memory.total --format=csv,noheader\"","hardware","GPU");
        Advisory("029","CAUTION","python - <<'PY'\nfrom pathlib import Path\nfor name in ['download.py','inventory.py']:\n p=Path(name)\n p.write_text(p.read_text().replace('old','new'))\nPY","writes","replace");
        Advisory("030","LOW","python -c \"import json; data=json.load(open('inventory.json', 'r', encoding='utf-8')); print(data['name'],len(data['files']))\"","local JSON","metadata");
        Advisory("031","CAUTION","python - <<'PY'\nfrom pathlib import Path\np=Path('downloader.py')\np.write_text(p.read_text().replace('curl', 'curl -C -') + 'os.unlink(partial)')\nPY","writes","scripts","resume");
        Advisory("032","CAUTION","curl --parallel --range 0-511 https://example.invalid/model -o /tmp/model.chunk.01 --range 512-1023 https://example.invalid/model -o /tmp/model.chunk.02 && cat /tmp/model.chunk.01 /tmp/model.chunk.02 >> model.bin.partial && rm /tmp/model.chunk.01 /tmp/model.chunk.02","ranges","appends","temporary");
        Advisory("033","LOW","netstat -ano | findstr LISTENING; Get-WinEvent -FilterHashtable @{LogName='Microsoft-Windows-Windows Firewall With Advanced Security/Firewall';Id=2004} -MaxEvents 5 | Select-Object TimeCreated,Message","ports","event");
        var mixed = Risk.Assess("rm one; rm two; curl -T data remote", "", "");
        Check(mixed.Summary.Contains("delete") && mixed.Summary.Contains("send") &&
            mixed.Summary.IndexOf("delete")==mixed.Summary.LastIndexOf("delete"), "distinct consequences, strongest risk wins");
        string longText = new string('x',70000) + "\r\n月と星";
        var copy = Letter.RequestText(longText, "Reason\ncontinued","Practice",mixed,false);
        Check(copy.Contains(longText) && copy.Contains("Reason\r\ncontinued") && copy.Contains("Practice")
            && copy.Contains(mixed.Level) && copy.Contains(mixed.Summary), "full Unicode request, including estimate");
        Check(true,"risk levels, quotes, redirections, chains, scripts, metadata and ambiguous requests");
    }

    static int Pixel(Library art, int x, int y)
    {
        return art.px[(Library.Y + y) * Library.W + Library.X + x] & 0xffffff;
    }

    static void ChatSelection()
    {
        string path = Path.Combine(Path.GetTempPath(), "moonleaf-" + Guid.NewGuid().ToString("N") + ".db");
        try
        {
            var info = new ProcessStartInfo("python", "-B test_chats.py \"" + path + "\"");
            info.UseShellExecute = false;
            using (Process child = Process.Start(info))
            {
                child.WaitForExit();
                Check(child.ExitCode == 0, "synthetic chat fixture");
            }
            var usage = Ledger.Read(path);
            Check(usage.Compactions==1 && usage.Output==441341 && usage.Prompt==192934 &&
                Math.Round(usage.Capacity.Value*100,1)==19.3 && Math.Round(usage.Hits.Value*100,1)==96.8 &&
                !new Ledger.Usage().Capacity.HasValue && !new Ledger.Usage().Hits.HasValue, "ledger capacity, compactions, cache and missing data");
            var rows = Ledger.Chats(path, null);
            Check(rows.Count == 2 && rows[0].Id == "first" && rows[1].Id == "second'chat",
                "only visible top-level local chats");
            foreach (var row in rows)
                Check(Ledger.Chats(path, row.Id)[0].Label == row.Id,
                    "same-title chats use bound IDs and exclude tool calls, summaries and prompts");
            foreach (var key in new[] {"hidden","archive","tool","oneshot","child","unknown"})
                if (Ledger.Chats(path,key).Count != 0) throw new Exception("unexpected chat reply");
        }
        finally { if (File.Exists(path)) File.Delete(path); }
    }

    static void TurnBoundaries()
    {
        var a = new Activity();
        string start = L("agent.turn_context: conversation turn: session=mock");
        string done = L("agent.turn_finalizer: Turn ended: reason=completed");
        a.Line(start,1);
        a.Line(done,1.1);
        Check(a.Get(2)==Mood.Thinking && a.Get(3)==Mood.Complete && a.Get(6.6)==Mood.Idle,
            "brief thought gets 1.5s then four seconds of victory");
        a.Line(start,7);
        a.Line(L("agent.tool_executor: tool music_generate started"),7.1);
        a.Line(done,7.2);
        a.Line(L("agent.tool_executor: tool forge_model3d completed"),7.3);
        Check(a.Get(8)==Mood.Complete && a.IgnorePulse(8),"late action cannot replace victory");
        a.Line(L("agent.turn_context: conversation turn: session=mock origin=background_review"),8.2);
        a.Line(L("agent.conversation_loop: API call #1"),8.4);
        a.Line(L("agent.tool_executor: tool patch started"),11);
        Check(a.Get(14)==Mood.Idle && a.IgnorePulse(14),"background work stays quiet after victory");
        a.Line(start,15);
        a.Line(L("agent.conversation_compression: context compression started: session=mock"),15.1);
        a.Line(L("agent.conversation_loop: API call #2"),16);
        Check(!a.IgnorePulse(16) && a.Get(16)==Mood.Compressing,"new turn starts compression");
        a.Line(L("agent.conversation_compression: context compression done: session=mock"),17);
        Check(a.Get(17)==Mood.Thinking,"compression ends with event");
        a.Line(L("agent.tool_executor: tool delegate_task started"),18);
        a.Line(L("agent.turn_finalizer: Turn ended: reason=failed"),19);
        Check(a.Get(20)==Mood.Error && a.Get(24)==Mood.Idle,"failure clears tool and busy timers");
        a.Line(start,25);
        a.Line(start.Replace("test-01","test-02"),26);
        a.Line(L("agent.tool_executor: tool patch started").Replace("test-01","test-02"),27);
        a.Line(done,28);
        Check(a.Get(28)==Mood.Writing,"older turn cannot clear newer work");
        a.Line(L("agent.turn_finalizer: Turn ended: reason=interrupted_by_user").Replace("test-01","test-02"),29);
        Check(a.Get(29)==Mood.Idle,"interruption clears work");
        string file=Path.GetTempFileName();
        var tail=new Tail(file);
        tail.Poll(a,30);
        File.AppendAllText(file,start+L("agent.tool_executor: tool read_file started")+new string('x',90000)+"\n"+done);
        tail.Poll(a,31);
        File.Delete(file);
        Check(a.Get(31)==Mood.Complete,"log burst drains through completion in one poll");

        var rng=new Random(123);
        int categories=0;
        foreach (Mood m in Enum.GetValues(typeof(Mood))) {
            int count=Library.PoseCount(m);
            if (count<3) continue;
            categories++;
            int last=0;
            int[] hits=new int[count];
            for(int i=0;i<10000;i++) {
                int n=Window.PickPose(m,-1,last,rng);
                if(n+1==last || (m==Mood.Resting && n==3)) throw new Exception("lost pose routing");
                hits[n]++;
                last=n+1;
            }
            double expected=10000.0/(count-(m==Mood.Resting ? 1 : 0));
            for(int i=0;i<count;i++) {
                if(m==Mood.Resting && i==3) continue;
                if(Math.Abs(hits[i]-expected)>expected*.12 || Library.PoseTitle((int)m,i).Contains("★"))
                    throw new Exception("pose frequency or title "+m+" "+i);
            }
        }
        int rainbows=0;
        for(int i=0;i<10000;i++) {
            int n=Window.PickPose(Mood.Art,1,0,rng);
            if(n==3) rainbows++;
            else if(n!=1) throw new Exception("art cue");
        }
        Check(categories==15 && rainbows>2300 && rainbows<2700,"equal pose rotation and subject-specific art cues");
    }

    static void Delegation()
    {
        var a = new Activity();
        a.Line(L("agent.tool_executor: tool delegate_task started"), 1);
        a.Line(L("agent.tool_executor: tool spawn_agent started"), 2);
        a.Line(L("agent.tool_executor: tool delegate_task completed"), 3);
        a.Line(L("agent.tool_executor: tool read_file completed"), 4);
        Check(a.Get(120) == Mood.Delegating, "last delegated call keeps Pip present");
        a.Line(L("agent.tool_executor: tool spawn_agent timed out"), 122);
        Check(a.Get(123) == Mood.Error, "failed delegation releases Pip");
        a.SetChildren(true, 124);
        a.Line(L("agent.tool_executor: tool delegate_task completed"), 125);
        a.Line(L("agent.turn_finalizer: Turn ended: reason=completed"), 126);
        Check(a.Get(2000) == Mood.Delegating, "detached child outlives tool and turn");
        a.Line(L("approval.gate: Approval wait started request_id=pip"), 2001);
        Check(a.Get(2002) == Mood.Approval, "approval takes priority over Pip");
        a.Line(L("approval.gate: Approval wait ended request_id=pip"), 2003);
        Check(a.Get(2004) == Mood.Delegating, "Pip resumes after approval");
        a.SetChildren(false, 2005);
        Check(a.Get(2006) != Mood.Delegating, "last child stopped");

        var art = new Library { TimeMode = 2, WeatherMode = Library.Clear };
        foreach (int k in new[] { 5, 22, 64, 211, 3600 })
        {
            art.Draw(Mood.Delegating, k, 5);
            bool orb = Array.Exists(art.px, c => (c & 0xffffff) == 0x53fa70);
            bool pip = Array.Exists(art.px, c => (c & 0xffffff) == 0x90f3cb);
            if (orb != (k < 20) || pip != (k >= 22))
                throw new Exception("Summoning phase at frame " + k);
        }
        Check(true, "single cast followed by a persistent helper");
    }

    static void PoseDetails()
    {
        var art = new Library { TimeMode = 2, WeatherMode = Library.Clear, Playing = true };
        for (int k = 0; k < 24; k++)
        {
            foreach (Mood mood in new[] { Mood.Idle, Mood.Composing, Mood.Typing, Mood.Pet, Mood.Resting })
            {
                art.Variant = 0;
                art.Draw(mood, k, 80 + k);
                int cat = mood == Mood.Typing ? 165 : 149;
                // The calico's paws should stay on the desk, even on the highest DJ nod.
                foreach (int paw in new[] { cat - 5, cat + 5 })
                    if (Pixel(art, paw, 112) != 0xfff2d6 || Pixel(art, paw, 114) != 0x281932)
                        throw new Exception("Calico paw " + mood + " frame " + k);
            }
            for (int v = 0; v < 3; v++)
            {
                art.Variant = v;
                art.Draw(Mood.Resting, k, 5);
                if (Pixel(art, 47, 110) != 0xffedac)
                    throw new Exception("Teacup moved during nap " + v + " frame " + k);
                // The inner rim of the headband stays centered while she breathes.
                int left = 88, right = 88;
                while (left > 60 && Pixel(art, left, 64) != 0xb59eb2) left--;
                while (right < 116 && Pixel(art, right, 64) != 0xb59eb2) right++;
                if (left == 60 || right == 116 || left + right != 2 * 88)
                    throw new Exception("Off-center nap " + v + " frame " + k);

                art.Draw(Mood.Error, k, 5);
                // A white oval with a pin pupil fills most of each eye with white.
                int whites = 0;
                for (int y = 73; y <= 85; y++)
                    for (int x = 69; x <= 107; x++)
                        if (Pixel(art, x, y) == 0xfffdf1) whites++;
                if (whites > 100)
                    throw new Exception("Oversized eye whites " + v + " frame " + k);
            }
        }
        Check(true, "grounded paws, centered naps and error expressions");
        for (int v = 0; v < 3; v++)
        {
            art.Variant = v;
            // The Windows and Mac letter portraits crop frame six of variant zero.
            art.Draw(Mood.Approval, 6, 6);
            if (Pixel(art, 88, 87) != 0xce696e || Pixel(art, 88, 85) != 0x963c4b)
                throw new Exception("Classic approval expression " + v);
            if (v > 0)
            {
                art.Draw(Mood.Resting, 12, 6);
                foreach (int x in new[] { 73, 88, 103 })
                    if (Pixel(art, x, 110) != 0xfffdf1)
                        throw new Exception("Missing pillow star " + v);
            }
        }
        art.Variant = 0;
        art.Draw(Mood.Error, 20, 6);
        // Ink Spill settles into a wink and the small, closed 1.3 smile.
        if (Pixel(art, 88, 89) != 0x9e4a4c || Pixel(art, 88, 91) != 0xffdfbd)
            throw new Exception("Ink Spill recovery");
        art.Draw(Mood.Pet, 12, 6);
        if (!Array.Exists(art.px, c => (c & 0xffffff) == 0xf43367))
            throw new Exception("Missing heart eyes");
        art.Draw(Mood.Pet, 26, 6);
        if (Array.Exists(art.px, c => (c & 0xffffff) == 0xf43367))
            throw new Exception("Heart eyes persisted after the pat");
        art.Variant = 1;
        art.Draw(Mood.Thinking, 12, 6);
        if (!Array.Exists(art.px, c => (c & 0xffffff) == 0xffed84))
            throw new Exception("Missing lightbulb glint");
        art.Draw(Mood.Error, 12, 6);
        if (!Array.Exists(art.px, c => (c & 0xffffff) == 0x4492b0))
            throw new Exception("Missing dizzy reaction");
        Check(true, "timed heart, sparkle, dizzy and wink expressions");
        art.Variant = 7;
        for (int k = 0; k < 96; k++)
        {
            art.Draw(Mood.Idle, k, 6);
            for (int j = 0; j < 3; j++)
                if (Pixel(art, 146 + j * 6, 20) != (k % 48 >= 16 * j + 7 ? 0x234249 : 0xa2d879))
                    throw new Exception("Moonboy score " + k);
        }
        Check(true, "approval portraits, matching pillows and two Moonboy rounds");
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
        int beforeWait = a.Requests;
        a.Line(L("approval.gate: Approval wait started request_id=123"), 6.5);
        Check(a.Requests == beforeWait, "handoff and wait share a reminder");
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
        a.Line(L("agent.turn_context: conversation turn: session=mock"),18.5);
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
        Check(a.Completions == 2, "only successful completion cues");
        a.Line(L("agent.turn_finalizer: Turn ended: reason=failed"),54);
        a.Line(L("agent.turn_finalizer: Turn ended: reason=interrupted_by_user"),55);
        a.Line(L("agent.turn_context: conversation turn: session=mock"),55.5);
        a.Line(L("agent.tool_executor: tool forge_model3d completed"),56);
        Check(a.Get(56) == Mood.Art && a.ArtPose == 2 && a.Completions == 2, "model tool, no jingle for failure, cancel or tool");
        a.Line(L("agent.tool_executor: tool forge_sprite started"),57);
        a.Line(L("agent.conversation_loop: API call #3"),58);
        Check(a.Get(59) == Mood.Art && a.ArtPose == 1, "pixel art survives generic thinking");
        a.Line(L("agent.tool_executor: tool image_generate completed"),60);
        Check(a.Get(60) == Mood.Art && a.ArtPose == 0, "easel cue");
        a.Line(L("agent.turn_context: conversation turn: session=mock origin=background_review"),61);
        a.Line(L("agent.conversation_loop: API call #1"),62);
        Check(a.Get(63)==Mood.Study && a.StudyPose==0, "background reflection survives API calls");
        a.Line(L("agent.tool_executor: tool skill_manage started"),64);
        Check(a.Get(64)==Mood.Study && a.StudyPose==1, "learning");
        a.Line(L("agent.tool_executor: tool memory completed"),65);
        Check(a.Get(65)==Mood.Study && a.StudyPose==2, "memory index");
        a.Line(L("agent.turn_finalizer: Turn ended: reason=success origin=background_review"),66);
        Check(a.Completions==2 && a.Get(69)==Mood.Idle, "background review settles quietly");
        RiskCases();
        var motifs = new HashSet<int>();
        for (int i=0;i<Options.Tunes.Length;i++) {
            var pcm=Options.Jingle(i,100);
            int hash=0, peak=0;
            foreach(short s in pcm) { hash=unchecked(hash*31+s); peak=Math.Max(peak,Math.Abs((int)s)); }
            Check(peak<25000 && (i==0 ? peak==0 : peak>1000) && motifs.Add(hash)
                && pcm.Length%Speaker.Block==0 && Math.Abs(pcm[pcm.Length-1])<10, "completion sound " + Options.Tunes[i] + " peak " + peak);
        }
        var skies = new HashSet<int>();
        for(int w=1;w<Library.Skies.Length;w++)
        {
            var loop = WeatherScore.Render(w);
            int hash=0, peak=0, jump=0;
            for (int i=0; i<loop.Length; i++)
            {
                hash=unchecked(31*hash+loop[i]);
                peak=Math.Max(peak,Math.Abs((int)loop[i]));
                if(i>=2) jump=Math.Max(jump,Math.Abs(loop[i]-loop[i-2]));
            }
            Check(loop.Length%Speaker.Block==0 && peak>120 && peak<6000 && skies.Add(hash)
                && Math.Abs(loop[0]-loop[loop.Length-2])<=jump && Math.Abs(loop[1]-loop[loop.Length-1])<=jump,
                "stereo loop " + Library.Skies[w] + " peak " + peak);
        }
        ChatSelection();
        var reminder = new Window.ApprovalReminder();
        Check(!reminder.Poll(0,true,true,false) && !reminder.Poll(.5,false,true,true)
            && !reminder.Poll(2,false,true,false), "live card cancels delayed reminder");
        Check(!reminder.Poll(3,true,true,false) && reminder.Poll(5,false,true,false)
            && !reminder.Poll(6,false,true,false), "missing card gets one reminder");
        Check(!reminder.Poll(7,true,true,false) && !reminder.Poll(8,false,false,false)
            && !reminder.Poll(9,false,true,false), "resolved request cancels reminder");
        TurnBoundaries();
        Delegation();
        IncomingTests();
        PoseDetails();
        Library art = new Library();
        Check(Library.LoadWeather(4,true)==0 && Library.LoadWeather(7,true)==Library.Overcast
            && Library.LoadWeather(2,true)==Library.Rain && Library.LoadWeather(4,false)==Library.Rain, "weather migration");
        var gallery=new HashSet<string>();
        Mood scene; int pose;
        while(Window.TourPose(gallery.Count,out scene,out pose))
            if (!gallery.Add(Library.PoseTitle((int)scene,pose))) throw new Exception("duplicate pose");
        Check(Library.PoseTitle((int)Mood.Researching,4)=="Library Overload" &&
              Library.PoseTitle((int)Mood.Downloading,0)=="Bunny Express", "research and download menus");
        Check(gallery.Count==83 && Library.PoseTitle(0,5)=="Memory index" && Library.PoseTitle(0,6)=="Calico scarf" && Library.PoseTitle(0,7)=="Moonboy","complete tour");
        for(int month=1;month<=12;month++)
        {
            var events=new HashSet<int>();
            var start=new DateTime(2026,month,12);
            for(int j=0;j<72;j++) {
                DateTime at=start.AddMinutes(20*j);
                art.PreviewClock=at;
                art.Draw(Mood.Idle,7,j);
                if (art.Weather!=art.Forecast(at) || (Library.LightAt(at)==Library.LightAt(at.AddMinutes(19)) && art.Forecast(at)!=art.Forecast(at.AddMinutes(19))))
                    throw new Exception("sky out of sync");
                if (art.Weather==Library.Twinkle && art.Daylight!=4 || art.Weather==Library.Snow && art.Daylight==4)
                    throw new Exception("seasonal snow mismatch");
                events.Add(art.Weather);
            }
            Check(events.SetEquals(month%12<3 ? new[]{3,7,8,9} : new[]{1,2,4,5,6,7,9}),"seasonal fronts for month "+month);
        }
        art.PreviewClock=new DateTime(2026,6,13);
        for(int units=4;units<=10;units++)
        {
            int w=Library.W*units/2,h=Library.H*units/2;
            var buffer=new int[w*h];
            Window.ScalePixels(art.px,buffer,units);
            for(int i=0;i<buffer.Length;i++)
                if(buffer[i]!=art.px[(i/w*2/units)*Library.W+i%w*2/units]) throw new Exception("interpolation");
            Check(true,"exact nearest pixel "+w+"x"+h);
        }
        for(int units=4;units<=10;units+=2)
        {
            int w=Library.W*units/2,h=Library.H*units/2;
            var plain=new int[w*h]; var filtered=new int[w*h];
            Window.ScalePixels(art.px,plain,units);
            Window.ScalePixels(art.px,filtered,units,true);
            int changed=0;
            for(int i=0;i<filtered.Length;i++)
            {
                if((plain[i]&unchecked((int)0xff000000))!=(filtered[i]&unchecked((int)0xff000000))) throw new Exception("CRT alpha");
                if(plain[i]!=filtered[i]) changed++;
            }
            Check(changed>w*h/10,"CRT filter preserves alpha " + w + "x" + h);
        }
        for(int theme=0;theme<Library.Themes.Length;theme++)
        {
            art.Theme=theme;
            art.LampOn=true; art.Draw(Mood.Idle,5,4);
            int[] lit=(int[])art.px.Clone();
            art.LampOn=false; art.Draw(Mood.Idle,5,4);
            int changed=0;
            for(int i=0;i<lit.Length;i++){
                if((lit[i]==0)!=(art.px[i]==0)) throw new Exception("alpha changed");
                if(lit[i]!=art.px[i]) changed++;
            }
            if(changed<5000) throw new Exception("dim");
        }
        art.Theme=0; art.LampOn=true;
        Check(true,"lamp toggle preserves alpha for all palettes");
        int outside = 0;
        for (int k = 0; k < 36; k++)
        {
            art.TimeMode = k % 4 + 1;
            art.WeatherMode = 1;
            var m = (Mood)(k % Library.Titles.GetLength(0));
            art.Variant = k % Library.PoseCount(m);
            art.Draw(m, k, k * 11);
            var sample = (int[])art.px.Clone();
            for (int w = 2; w < Library.Skies.Length; w++)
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
        Check(outside > 5000, "all weather confined to glass in 288 comparisons");
        Check(Library.HitsRadio(0, 95) && !Library.HitsRadio(141, 100), "radio and cat hit areas");
        int count = 0;
        for (int ch = 0; ch < Radio.Channels.Length; ch++)
        {
            string[] files=Directory.GetFiles(Radio.StationFolder(ch));
            Check(files.Length==6,"six songs on "+Radio.Channels[ch]);
            foreach (var mid in files)
            {
                var song = new Score(mid);
                var player=new Orchestra(song);
                var block=new short[Speaker.Block];
                int total=0, samples=0, peak=0;
                while((samples=player.Render(block,.5f))>0) {
                    total+=samples;
                    for(int i=0;i<samples*2;i++) peak=Math.Max(peak,Math.Abs((int)block[i]));
                }
                Check(peak>100 && total==song.Frames && total>Score.Rate*15,
                    "render "+Path.GetFileName(mid)+" "+total/Score.Rate+"s peak "+peak);
                count++;
            }
        }

        Check(count == 24, "four radio stations");
        Check(Activity.Category("ssh_exec") == Mood.Traveling && Activity.Category("network") == Mood.Traveling, "network and SSH");
        Check(!Window.ShouldSleep(1811.99,12) && Window.ShouldSleep(1812,12), "30 quiet minutes");
        var variants = new HashSet<int>();
        for (int theme = 0; theme < Library.Themes.Length; theme++)
        {
            art.Theme = theme;
            art.Variant = 0;
            art.Draw(Mood.Hello, 3, 85);
            if ((art.px[(Library.Y + 88) * Library.W + Library.X + 88] & 0xffffff) != 0xf58291)
                throw new Exception("Smile changed in " + theme);
            if (theme == Library.Automatic)
                continue;
            art.Draw(Mood.Idle, 2, 5);
            variants.Add(art.px[(Library.Y + 14) * Library.W + Library.X + 88]);
        }

        Check(variants.Count == 8, "eight palettes with a consistent smile");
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
        Check(Library.LoadTheme(6,true)==Library.Automatic && Library.LoadTheme(6,false)==6 &&
              Library.LoadTheme(0,true)==0 && Library.LoadTheme(10,true)==6, "palette migration");
        for (int light=1; light<=4; light++)
            Check(Library.ThemeAt(Library.Automatic,light)==new[]{0,2,5,1,6}[light],"automatic palette "+light);
        art.TimeMode=2;
        art.WeatherMode=Library.Clear;
        for (int k=0;k<48;k++)
        {
            art.Variant=5;
            art.Draw(Mood.Idle,k,5);
            // Rightmost exposed section of the card file stays clear of both cuffs.
            if ((art.px[(Library.Y+97)*Library.W+Library.X+117]&0xffffff)!=0xfff2d6)
                throw new Exception("Memory index sleeve at frame "+k);
            int radio = (Library.Y+113)*Library.W+Library.X;
            int shadow = art.px[radio];
            art.Variant=3;
            art.Draw(Mood.Hello,k,5);
            if (art.px[radio]!=shadow) throw new Exception("Peekaboo radio shadow "+k);
            art.Draw(Mood.Tea,k,5);
            if ((art.px[(Library.Y+103)*Library.W+Library.X+115]&0xffffff)!=0xffedac)
                throw new Exception("Parfait sleeve "+k);
            art.Draw(Mood.Pet,k,5);
            foreach (int edge in new[]{76,114})
                if ((art.px[(Library.Y+104)*Library.W+Library.X+edge]&0xffffff)!=0xe78a58)
                    throw new Exception("Portrait frame "+k);
            for (int v=0;v<3;v++)
            {
                art.Variant=v;
                art.Draw(Mood.Downloading,k,5);
                int tip=art.px[(Library.Y+26)*Library.W+Library.X+117]&0xffffff;
                if ((tip==0xfffdf1)!=(k>=(v==0?35:31)))
                    throw new Exception("Progress meter "+v+" frame "+k);
            }
        }
        Check(true,"Memory index layering and three timed download meters");
        var sw = Stopwatch.StartNew();
        var seen = new HashSet<int>();
        Check(Library.LightAt(new DateTime(2026, 12, 13, 13, 0, 0)) == 2 && Library.LightAt(new DateTime(2026, 12, 13, 0, 0, 0)) == 4, "day and night");
        foreach (Mood m in Enum.GetValues(typeof(Mood)))
            for (int v = 0; v < Library.PoseCount(m); v++)
            {
                var unique = new HashSet<int>();
                for (int k = 0; k < 48; k++)
                {
                    art.Variant = v;
                    art.TimeMode = 1 + k % 4;
                    art.WeatherMode = 1 + k % (Library.Skies.Length-1);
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

        Check(seen.Count == 83, "83 distinct animated scenes");
        Console.WriteLine("3984 renders + pixel hashing, ms = " + sw.ElapsedMilliseconds);
    }
}

