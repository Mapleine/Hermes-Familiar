using System;
using EventWaitHandle = System.Threading.EventWaitHandle;
using EventResetMode = System.Threading.EventResetMode;
using System.Drawing;
using System.Windows.Forms;
using System.Runtime.InteropServices;
using System.Diagnostics;
using System.IO;
using System.Reflection;

namespace Moonleaf
{
    // One reusable 32-bit DIB. Pixels are either fully opaque or transparent,
    // so the ARGB rows can be copied directly to the layered window.
    class Window : Form
    {
        [DllImport("user32")]
        static extern bool SetProcessDPIAware();
        [DllImport("user32", SetLastError = true)]
        static extern bool UpdateLayeredWindow(IntPtr hwnd, IntPtr screen, ref Point pos, ref Size sz, IntPtr src, ref Point origin, int key, ref int blend, int flags);
        [DllImport("gdi32")]
        static extern IntPtr CreateCompatibleDC(IntPtr dc);
        [DllImport("gdi32")]
        static extern IntPtr SelectObject(IntPtr h, IntPtr obj);
        [DllImport("gdi32")]
        static extern bool DeleteObject(IntPtr h);
        [DllImport("gdi32")]
        static extern bool DeleteDC(IntPtr h);
        [DllImport("gdi32")]
        static extern IntPtr CreateDIBSection(IntPtr dc, int[] info, uint usage, out IntPtr bits, IntPtr section, int offset);
        [DllImport("user32")]
        static extern bool SetForegroundWindow(IntPtr hwnd);
        protected override CreateParams CreateParams
        {
            get
            {
                var p = base.CreateParams;
                p.ExStyle |= 0x80000 | (ShowInTaskbar ? 0x40000 : 0x80);
                if (ShowInTaskbar)
                    p.Style |= 0x80000 | 0x20000; // system menu and minimize
                return p;
            }
        }

        protected override bool ShowWithoutActivation
        {
            get
            {
                return true;
            }
        }

        readonly Timer tick = new Timer();
        readonly Library art = new Library();
        readonly Options sound = new Options();
        readonly Radio radio;
        readonly WeatherPlayer ambience = new WeatherPlayer();
        bool weatherSound = true, weatherSelected;
        int weatherVolume = 50, playingSky = -1, playingLevel;

        void SyncWeather()
        {
            if (smoke) return;
            int sky = weatherSound && weatherSelected ?
                art.Forecast(DateTime.Now) : 0;
            if (sky == playingSky && weatherVolume == playingLevel) return;
            playingSky = sky;
            playingLevel = weatherVolume;
            ambience.Set(sky,weatherVolume);
        }
        Tail tail;
        Activity activity = new Activity();
        AstraInbox incoming;
        readonly Signals signals = new Signals();
        readonly Stopwatch clock = Stopwatch.StartNew();
        readonly Random dice = new Random();
        readonly NotifyIcon tray = new NotifyIcon();
        readonly ContextMenuStrip menu = new ContextMenuStrip();
        readonly string prefs = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "MoonleafMini", "window.txt");
        int scale = 4, frame, ambient, summonFrame;
        double poll = -1, next = 8, until, since, paint = -1, showSince;
        bool pause, tour, drag, move, smoke;
        int smokeStep;
        readonly int[] previous = new int[Library.Titles.GetLength(0)];
        double changeAt, checkAt;
        int requestedVariant = -1, seenRequests;

        [DllImport("user32", CharSet = CharSet.Unicode)]
        static extern bool SetProp(IntPtr window, string name, IntPtr value);
        [DllImport("user32", CharSet = CharSet.Unicode)]
        static extern IntPtr RemoveProp(IntPtr window, string name);
        Ledger ledger;
        ChatWindow chats;
        string DatabasePath()
        {
            string home = Path.GetDirectoryName(Path.GetDirectoryName(tail.Path));
            return forwarding && home != null ? Path.Combine(home, "state.db") : null;
        }

        void ShowChats()
        {
            if (!connect || pause) return;
            // Messenger owns its window. Opening it in tray mode must not resume approval forwarding.
            if (Visible && WindowState != FormWindowState.Minimized && !forwarding) return;
            if (chats == null || chats.IsDisposed)
            {
                string home = Path.GetDirectoryName(Path.GetDirectoryName(tail.Path));
                if (home == null) return;
                chats = new ChatWindow(Path.Combine(home,"state.db"), Reveal);
                chats.Show();
            }
            else
            {
                chats.WindowState = FormWindowState.Normal;
                chats.Activate();
            }
        }

        bool connect = true, forwarding;
        void SyncForwarding(bool closing = false)
        {
            bool enable = !closing && !smoke && connect && Visible && !pause &&
                WindowState != FormWindowState.Minimized && IsHandleCreated;
            if ((closing || !connect || pause) && chats != null && !chats.IsDisposed) chats.Close();
            if (enable == forwarding) return;
            if (enable)
            {
                // Drop any queued one-shot cues and start at the current log tail.
                signals.Poll(new Activity(), Now);
                tail = new Tail(tail.Path);
                tail.Poll(activity, Now);
                int opening = Guid.NewGuid().GetHashCode() & Int32.MaxValue;
                forwarding = SetProp(Handle, Letter.Forwarding, new IntPtr(opening | 1));
                if (forwarding)
                    incoming = new AstraInbox(Path.Combine(Path.GetDirectoryName(prefs), "Astra-v1"), DateTime.UtcNow);
            }
            else
            {
                if (IsHandleCreated) RemoveProp(Handle, Letter.Forwarding);
                incoming = null;
                forwarding = false;
                if (ledger != null && !ledger.IsDisposed) ledger.Close();
                activity = new Activity();
                seenRequests = 0;
                fallback.Clear();
                letterLive = questionLive = false;
                if (alert != null && !alert.IsDisposed) alert.Close();
            }
        }

        bool notices = true, letterLive, questionLive, crt;
        // Log notifications can precede the helper window. Give it time to take
        // the request, then show a reminder only if Hermes still needs an answer.
        internal sealed class ApprovalReminder
        {
            double? due;
            public void Clear() { due = null; }
            public bool Poll(double now, bool fresh, bool waiting, bool live)
            {
                if (!waiting || live) { Clear(); return false; }
                if (fresh) due = now + 1.5;
                if (!due.HasValue || now < due.Value) return false;
                Clear();
                return true;
            }
        }
        readonly ApprovalReminder fallback = new ApprovalReminder();
        Letter alert;
        void Letters(double now)
        {
            if (smoke)
                return;
            if (now >= checkAt)
            {
                // Don't hold the event open after a helper is withdrawn by Hermes.
                letterLive = Letter.ShowingLetter();
                questionLive = Letter.ShowingLetter(Letter.QuestionFlag);
                checkAt = now + .35;
            }

            if (alert != null && !alert.IsDisposed && (!activity.Waiting || !notices || letterLive))
                alert.Close();
            bool fresh = activity.Requests != seenRequests;
            seenRequests = activity.Requests;
            if (fallback.Poll(now, fresh, notices && activity.Waiting, letterLive)
                && !Letter.ShowingLetter())
            {
                if (alert != null && !alert.IsDisposed) alert.Close();
                alert = new Letter(Visible ? Bounds : Letter.FindLibrary());
                alert.Show();
            }
        }

        // Last is one-based. Deep sleep and the delegation follow-up are timed,
        // and an explicit art cue retains its subject on non-rainbow turns.
        internal static int PickPose(Mood m, int requested, int last, Random rng)
        {
            int count = Library.PoseCount(m);
            if (requested >= 0)
                return m == Mood.Art && rng.Next(count) == 0 ? count - 1 : requested;
            if (count == 1 || m == Mood.Delegating) return 0;
            if (m == Mood.Composing) return last % count;
            int next;
            do next = rng.Next(count);
            while (next + 1 == last || (m == Mood.Resting && next == 3));
            return next;
        }

        int sourcePose = -1;
        void ChangeScene(Mood m, int variant, double now)
        {
            sourcePose = variant;
            if (variant < 0 || (m == Mood.Art && !tour && now >= until))
            {
                int i = (int)m;
                variant = PickPose(m, variant, previous[i], dice);
                previous[i] = variant + 1;
            }

            art.Variant = variant;
            current = m;
            changeAt = m == Mood.Delegating || m == Mood.Incoming || (m == Mood.Resting && variant == 3) ? double.PositiveInfinity : now + (m == Mood.Idle ? 14 : m == Mood.Resting ? 19 : m == Mood.Composing || m == Mood.Thinking ? 6 : 8);
            frame = 0;
            paint = -1;
        }

        Point down, home;
        Mood extra = Mood.Hello, current = Mood.Idle;
        string[] labels =
        {
            "On the shelf",
            "Reading",
            "Researching",
            "Thinking",
            "Downloading",
            "Writing",
            "Composing",
            "Awaiting approval",
            "Turn complete",
            "Oops!",
            "Resting",
            "Tea break",
            "Cat pats",
            "Hello!",
            "Art studio",
            "Learning and reflection", "Pointing", "Typing", "Processing", "Permission", "Delegation", "Network && SSH", "From Astra", "Context compression"
        };
        IntPtr dc, dib, old, bits;
        int[] pixels;
        double Now
        {
            get
            {
                return clock.Elapsed.TotalSeconds;
            }
        }

        void Release()
        {
            if (dc != IntPtr.Zero)
            {
                SelectObject(dc, old);
                DeleteObject(dib);
                DeleteDC(dc);
                dc = IntPtr.Zero;
            }
        }

        // Library size steps are whole display scales (2x to 5x), stored as
        // twice the multiplier so clicks keep the same nearest-neighbour mapping.
        static readonly int[] LibrarySizes = { 4, 6, 8, 10 };
        static int WholeSize(int units)
        {
            units = Math.Max(4, Math.Min(10, units));
            return units - units % 2;
        }
        int LocalX(int x) { return x*2/scale-Library.X; }
        int LocalY(int y) { return y*2/scale-Library.Y; }
        bool Fits(int units)
        {
            var area=Screen.FromRectangle(Bounds).WorkingArea;
            return Library.W*units/2<=area.Width && Library.H*units/2<=area.Height;
        }
        void ResizeLibrary(int units, bool crown)
        {
            var anchor=crown ? new Point(Left+Width/2, Top+11*scale/2) : new Point(Right, Bottom);
            scale=units;
            Canvas();
            Location=crown ? new Point(anchor.X-Width/2,anchor.Y-11*scale/2) : new Point(anchor.X-Width,anchor.Y-Height);
            Fit();
            PaintPixels();
            Save();
        }
        void ToggleLamp()
        {
            art.LampOn=!art.LampOn;
            PaintPixels();
            Save();
        }
        internal static void ScalePixels(int[] source, int[] target, int units)
        {
            int width=Library.W*units/2;
            for(int y=0;y<Library.H;y++)
            {
                int row=(y*units+1)/2, end=((y+1)*units+1)/2;
                for(int x=0;x<Library.W;x++)
                {
                    int color=source[y*Library.W+x];
                    for(int i=(x*units+1)/2;i<((x+1)*units+1)/2;i++)
                        target[row*width+i]=color;
                }
                for(int j=row+1;j<end;j++) Array.Copy(target,row*width,target,j*width,width);
            }
        }
        static int MixRgb(int a, int b)
        {
            int ar=(a>>16)&255, ag=(a>>8)&255, ab=a&255;
            int br=(b>>16)&255, bg=(b>>8)&255, bb=b&255;
            int r=(ar*210+br*46+128)>>8, g=(ag*210+bg*46+128)>>8, bl=(ab*210+bb*46+128)>>8;
            return (a&unchecked((int)0xff000000))|(r<<16)|(g<<8)|bl;
        }
        // Optional CRT-inspired display filter: nearest-neighbour pixels, then
        // 1px seam softening across art-pixel borders, faint scanlines and a
        // subtle three-column aperture grille. All work is linear in the
        // already-allocated window buffer; alpha stays nearest and untouched.
        internal static void ScalePixels(int[] source, int[] target, int units, bool crt)
        {
            if(!crt || (units&1)!=0)
            {
                ScalePixels(source,target,units);
                return;
            }
            int s=units/2, width=Library.W*s, height=Library.H*s;
            if(s<2)
            {
                ScalePixels(source,target,units);
                return;
            }
            for(int y=0;y<height;y++)
                for(int x=0;x<width;x++)
                    target[y*width+x]=source[(y/s)*Library.W+x/s];
            for(int ax=0;ax<Library.W-1;ax++)
            {
                int xl=(ax+1)*s-1, xr=xl+1;
                for(int y=0;y<height;y++)
                {
                    int i=y*width;
                    int a=target[i+xl], b=target[i+xr];
                    if((a>>24)==0 || (b>>24)==0) continue;
                    target[i+xl]=MixRgb(a,b);
                    target[i+xr]=MixRgb(b,a);
                }
            }
            for(int ay=0;ay<Library.H-1;ay++)
            {
                int yl=(ay+1)*s-1, yr=yl+1, top=yl*width, bottom=yr*width;
                for(int x=0;x<width;x++)
                {
                    int a=target[top+x], b=target[bottom+x];
                    if((a>>24)==0 || (b>>24)==0) continue;
                    target[top+x]=MixRgb(a,b);
                    target[bottom+x]=MixRgb(b,a);
                }
            }
            for(int y=0;y<height;y++)
            {
                int row=y*width;
                int rowGain=(y&1)==1?220:256;
                for(int x=0;x<width;x++)
                {
                    int c=target[row+x];
                    if((c>>24)==0) continue;
                    int gain=(rowGain*((x%3)==0?261:253)+128)>>8;
                    int r=((c>>16)&255)*gain+128>>8;
                    int g=((c>>8)&255)*gain+128>>8;
                    int b=(c&255)*gain+128>>8;
                    if(r>255) r=255;
                    if(g>255) g=255;
                    if(b>255) b=255;
                    target[row+x]=(c&unchecked((int)0xff000000))|(r<<16)|(g<<8)|b;
                }
            }
        }
        internal static bool TourPose(int index, out Mood mood, out int pose)
        {
            foreach(Mood m in Enum.GetValues(typeof(Mood)))
            {
                int count=Library.PoseCount(m);
                if(index<count) { mood=m; pose=index; return true; }
                index-=count;
            }
            mood=Mood.Idle; pose=-1;
            return false;
        }

        void Canvas()
        {
            Release();
            int w = Library.W * scale / 2, h = Library.H * scale / 2;
            dc = CreateCompatibleDC(IntPtr.Zero);
            dib = CreateDIBSection(dc, new int[] { 40, w, -h, 2097153, 0, 0, 0, 0, 0, 0 }, 0, out bits, IntPtr.Zero, 0);
            if (dib == IntPtr.Zero)
                throw new System.ComponentModel.Win32Exception();
            old = SelectObject(dc, dib);
            pixels = new int[w * h];
            Size = new Size(w, h);
        }

        void PaintPixels()
        {
            art.Playing = radio.Playing;
            art.PlayingRibbon = sound.Tune == 1;
            art.Station = sound.Folder == "" ? sound.Station : Radio.Channels.Length;
            art.Theme = sound.Theme;
            // Fit the full 48-frame sequence into a short tour stop.
            art.Draw(current, tour && (current == Mood.Downloading || current == Mood.Researching && art.Variant == 4 || current == Mood.Thinking || current == Mood.Idle && (art.Variant == 5 || art.Variant >= 7)) ? Math.Min(47, frame * 2) : frame, ambient++);
            frame++;
            ScalePixels(art.px, pixels, scale, crt);
            Marshal.Copy(pixels, 0, bits, pixels.Length);
            Point pos = Location, origin = new Point();
            Size sz = Size;
            int blend = 0x01ff0000;
            if (!UpdateLayeredWindow(Handle, IntPtr.Zero, ref pos, ref sz, dc, ref origin, 0, ref blend, 2))
                throw new System.ComponentModel.Win32Exception(Marshal.GetLastWin32Error());
        }

        static string LogPath(string[] args)
        {
            string custom = Environment.GetEnvironmentVariable("HERMES_HOME");
            if (args.Length == 2 && args[0] == "--log")
                return Path.GetFullPath(args[1]);
            string home = Environment.GetFolderPath(Environment.SpecialFolder.UserProfile);
            string local = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "hermes");
            string other = Path.Combine(home, ".hermes");
            return Path.Combine(!String.IsNullOrWhiteSpace(custom) ? custom : Directory.Exists(local) ? local : other, "logs", "agent.log");
        }

        void Save()
        {
            if (smoke)
                return;
            try
            {
                Directory.CreateDirectory(Path.GetDirectoryName(prefs));
                File.WriteAllLines(prefs, new[] { Left.ToString(), Top.ToString(), (scale/2).ToString(), TopMost.ToString(), art.TimeMode.ToString(), art.WeatherMode.ToString(), notices.ToString(), weatherSound.ToString(), weatherSelected.ToString(), weatherVolume.ToString(), art.LampOn.ToString(), scale.ToString(), crt.ToString(), connect.ToString() });
            }
            catch (IOException)
            {
            }
            catch (UnauthorizedAccessException)
            {
            }
        }

        void Fit()
        {
            Rectangle area = Screen.FromRectangle(Bounds).WorkingArea;
            Location = new Point(Math.Max(area.Left, Math.Min(Left, area.Right - Width)), Math.Max(area.Top, Math.Min(Top, area.Bottom - Height)));
        }

        void LoadPosition()
        {
            Rectangle a = Screen.PrimaryScreen.WorkingArea;
            TopMost = true;
            StartPosition = FormStartPosition.Manual;
            Location = new Point(a.Right - Library.W * 2 - 18, a.Bottom - Library.H * 2 - 16);
            try
            {
                if (File.Exists(prefs))
                {
                    var v = File.ReadAllLines(prefs);
                    if (v.Length >= 4)
                    {
                        scale = WholeSize(v.Length >= 12 ? int.Parse(v[11]) : 2*Math.Min(5, Math.Max(2, int.Parse(v[2]))));
                        TopMost = bool.Parse(v[3]);
                        if (v.Length >= 7)
                        {
                            art.TimeMode = Math.Max(0, Math.Min(4, int.Parse(v[4])));
                            art.WeatherMode = Library.LoadWeather(int.Parse(v[5]), v.Length<12);
                            if (v.Length>=11) art.LampOn=bool.Parse(v[10]);
                            if (v.Length>=13) crt=bool.Parse(v[12]);
                            if (v.Length>=14) connect=bool.Parse(v[13]);
                            notices = bool.Parse(v[6]);
                            if (v.Length >= 10)
                            {
                                weatherSound = bool.Parse(v[7]);
                                weatherSelected = bool.Parse(v[8]);
                                weatherVolume = Math.Max(10,Math.Min(100,int.Parse(v[9])));
                            }
                        }

                        Location = new Point(int.Parse(v[0]), int.Parse(v[1]));
                    }
                }
            }
            catch (Exception)
            {
                scale = 4;
            }

            while(scale>4 && !Fits(scale)) scale-=2;
            Canvas();
            Fit();
        }

        internal static bool ShouldSleep(double now, double last) { return now - last >= 1800; }

        void Peek(Mood m, double duration, int variant = -1)
        {
            tour = false;
            since = Now;
            extra = m;
            requestedVariant = variant;
            until = Now + duration;
            ChangeScene(m, variant, Now);
            pause = false;
            frame = 0;
            paint = -1;
            Step();
        }

        // A single UI timer schedules both animation and the lower-frequency log poll.
        void Step()
        {
            double now = Now;
            if (!smoke && restore != null && restore.WaitOne(0))
                Reveal();
            if (smoke && now > 3.1)
            {
                Close();
                return;
            }

            if (smoke)
            {
                switch (++smokeStep)
                {
                    case 3:
                        scale = 10;
                        Canvas();
                        Fit();
                        break;
                    case 5:
                        scale = 4;
                        Canvas();
                        Fit();
                        break;
                    case 7:
                        MenuAt(Location);
                        break;
                    case 9:
                        menu.Close();
                        break;
                    case 11:
                        MenuAt(Location);
                        break;
                    case 13:
                        menu.Close();
                        break;
                    case 15:
                        Hide();
                        Show();
                        break;
                }
            }

            SyncForwarding();
            if (now >= poll)
            {
                SyncWeather();
                int n = activity.Count, completed = activity.Completions;
                if (forwarding)
                {
                    tail.Poll(activity, now);
                    signals.Poll(activity, now);
                    incoming.Poll(DateTime.UtcNow);
                }
                if (!smoke && !pause && completed != activity.Completions && !activity.Waiting
                    && !Letter.ShowingLetter() && !Letter.ShowingLetter(Letter.QuestionFlag))
                    sound.Celebrate();
                poll = now + .45;
                if (activity.Count != n)
                {
                    since = now;
                    until = 0;
                    tour = false;
                    next = now + 10;
                }
            }

            Mood m = activity.Get(now);
            if (!activity.Delegating) summonFrame = 0;
            else if (current == Mood.Delegating) summonFrame = frame;
            if (forwarding) Letters(now);
            if (activity.Delegating || activity.Waiting || letterLive || questionLive) since = now;
            if (!Visible || pause || WindowState == FormWindowState.Minimized)
            {
                tick.Interval = 500;
                return;
            }

            bool permission = m == Mood.Permission;
            art.AstraCount = incoming == null ? 0 : incoming.Count;
            string ending = incoming == null ? "" : incoming.Outcome;
            bool assigned = art.AstraCount > 0 || ending != "";
            if (assigned) since = now;
            int desired = m == Mood.Art ? activity.ArtPose : m == Mood.Study ? activity.StudyPose : -1;
            // Keep Hermes signal IDs stable even though the gallery has been regrouped.
            if (m==Mood.Study && desired==2) { m=Mood.Idle; desired=5; }
            if (tour)
            {
                int i = (int)((now - showSince) / 3.5);
                tour = TourPose(i, out m, out desired);
            }

            if (!tour)
            {
                if (assigned && !(now < until && requestedVariant >= 0))
                {
                    until = 0;
                    m = Mood.Incoming;
                    desired = 0;
                }
                else if (m == Mood.Idle && desired < 0 && ShouldSleep(now, since))
                {
                    m = Mood.Resting;
                    desired = 3;
                }
                else if (now < until)
                {
                    m = extra;
                    desired = requestedVariant;
                }
                else if (m == Mood.Idle && desired<0)
                {
                    if (now >= next)
                    {
                        requestedVariant = -1;
                        extra = dice.Next(2) == 0 ? Mood.Pet : Mood.Tea;
                        until = now + 4;
                        next = now + 18 + dice.Next(22);
                        m = extra;
                    }
                    else if (now - since > 115 && (int)(now - since) % 90 < 50)
                        m = Mood.Resting;
                }
            }

            if (smoke)
            {
                m = (Mood)((int)(now * 6) % labels.Length);
                desired = -1;
            }
            if (permission && !smoke) { m = Mood.Permission; desired = -1; }
            if (letterLive || questionLive || activity.Waiting)
            {
                m = m == Mood.Permission && !questionLive ? m : Mood.Approval;
                desired = -1;
            }

            string result = m == Mood.Incoming && !tour && now >= until ? ending : "";
            if (m != current || now >= changeAt || art.AstraResult != result || (desired >= 0 && sourcePose != desired))
            {
                art.AstraResult = result;
                ChangeScene(m, desired, now);
                if (m == Mood.Delegating && activity.Delegating) frame = summonFrame;
            }
            tick.Interval = smoke ? 65 : m == Mood.Resting ? 330 : m == Mood.Idle && art.Variant != 5 && art.Variant < 7 ? 245 : 125;
            if (now >= paint)
            {
                PaintPixels();
                paint = now + .75 * tick.Interval / 1000;
            }

            string label = "Hermes-chan  ·  " + (tour ? "Tour  ·  " : "") + (questionLive && !letterLive ? "A question" : labels[(int)m].Replace("&&", "&")) + " · " + Library.PoseTitle((int)m, art.Variant);
            if (radio.Playing && !questionLive)
                label = "♫ " + radio.Label + " · " + labels[(int)m].Replace("&&", "&");
            if (label.Length > 62)
                label = label.Substring(0, char.IsHighSurrogate(label[60]) ? 60 : 61) + "…";
            if (tray.Text != label)
                tray.Text = label;
        }

        ToolStripMenuItem Add(ToolStripItemCollection items, string name, Action fn, bool check = false)
        {
            var item = new ToolStripMenuItem(name);
            item.Checked = check;
            if (fn != null)
                item.Click += delegate
                {
                    fn();
                };
            else
                item.Enabled = false;
            items.Add(item);
            return item;
        }

        void SetPalette(int selection)
        {
            sound.Size = new Options().Size;
            sound.Theme = selection;
            sound.Save();
            PaintPixels();
        }

        void Tune(int station)
        {
            sound.Size = new Options().Size;
            radio.Tune(station);
            PaintPixels();
        }

        void AudioMenu(ToolStripItemCollection list, ToolStripItemCollection room, ToolStripItemCollection mail)
        {
            sound.Size = new Options().Size;
            string name = radio.Label;
            if (name.Length > 38)
                name = name.Substring(0, 37) + "…";
            string stationName = sound.Folder == "" ? Radio.Channels[sound.Station] : "My collection";
            var music = Add(list, "Radio  ·  " + stationName, delegate
            {
            }).DropDownItems;
            Add(music, name.Replace("&", "&&"), null);
            for (int i = 0; i < Radio.Channels.Length; i++)
            {
                int s = i;
                Add(music, "0" + (s + 1) + "   " + Radio.Channels[i] + "  ·  " + Radio.Genres[i].Replace("&", "&&"), delegate
                {
                    Tune(s);
                }, sound.Folder == "" && sound.Station == i);
            }

            music.Add(new ToolStripSeparator());
            Add(music, radio.Playing ? "Stop radio" : "Play radio", delegate
            {
                radio.Toggle();
                PaintPixels();
            });
            Add(music, "Next track", radio.Next);
            Add(music, "Previous track", radio.Previous);
            var volume = Add(music, "Radio volume", delegate
            {
            }).DropDownItems;
            foreach (int n in new[]
            {
                15,
                30,
                50,
                70,
                85,
                100
            }

            )
            {
                int v = n;
                Add(volume, v + "%", delegate
                {
                    radio.Volume(v);
                }, sound.MusicLevel == v);
            }

            music.Add(new ToolStripSeparator());
            Add(music, "Choose MIDI folder…", delegate
            {
                using (var f = new FolderBrowserDialog())
                {
                    f.Description = "Choose a folder of .mid or .midi files";
                    f.SelectedPath = radio.Folder;
                    if (f.ShowDialog() == DialogResult.OK)
                    {
                        bool resume = radio.Playing;
                        radio.Choose(f.SelectedPath);
                        if (resume)
                            radio.Toggle();
                    }
                }
            }).ToolTipText = radio.Folder;
            var themes = Add(room, "Palette  ·  " + Library.Themes[sound.Theme], delegate
            {
            }).DropDownItems;
            for (int i = 0; i < Library.Themes.Length; i++)
            {
                int j = i;
                Add(themes, Library.Themes[i], delegate
                {
                    SetPalette(j);
                }, sound.Theme == j);
            }

            var letters = Add(mail, "Letters  ·  " + sound.Size + "%  ·  " + Options.Names[sound.Chime], delegate
            {
            }).DropDownItems;
            var zoom = Add(letters, "Letter size", delegate
            {
            }).DropDownItems;
            foreach (int n in Options.Sizes)
            {
                int v = n;
                Add(zoom, v + "%", delegate
                {
                    sound.Size = v;
                    sound.Save();
                }, sound.Size == v);
            }

            var tones = Add(letters, "Chime", delegate
            {
            }).DropDownItems;
            for (int i = 0; i < Options.Names.Length; i++)
            {
                int v = i;
                Add(tones, Options.Names[i], delegate
                {
                    sound.Chime = v;
                    sound.Save();
                    sound.Ring();
                }, sound.Chime == v);
            }

            var levels = Add(letters, "Chime volume", delegate
            {
            }).DropDownItems;
            foreach (int n in new[]
            {
                10,
                20,
                35,
                50,
                75,
                100
            }

            )
            {
                int v = n;
                Add(levels, v + "%", delegate
                {
                    sound.BellLevel = v;
                    sound.Save();
                    sound.Ring();
                }, sound.BellLevel == v);
            }

            Add(letters, "Preview chime", sound.Ring);
            var tunes = Add(mail, "Completion jingle  ·  " + Options.Tunes[sound.Tune], delegate {}).DropDownItems;
            for (int i = 0; i < Options.Tunes.Length; i++)
            {
                int choice = i;
                Add(tunes, Options.Tunes[i], delegate {
                    sound.Tune = choice;
                    sound.Save();
                    sound.Celebrate();
                }, sound.Tune == i);
            }
            tunes.Add(new ToolStripSeparator());
            var tuneVolume = Add(tunes, "Volume", delegate {}).DropDownItems;
            foreach (int n in new[] { 10, 20, 35, 50, 75, 100 })
            {
                int level = n;
                Add(tuneVolume, level + "%", delegate {
                    sound.TuneLevel = level;
                    sound.Save();
                    sound.Celebrate();
                }, sound.TuneLevel == level);
            }
            Add(tunes, "Preview jingle", sound.Celebrate);
        }

        static EventWaitHandle restore = null;
        void Reveal()
        {
            if (WindowState == FormWindowState.Minimized)
                WindowState = FormWindowState.Normal;
            if (!Visible)
                Toggle();
            else
            {
                Fit();
                PaintPixels();
            }

            Activate();
        }

        void Toggle()
        {
            if (Visible)
                Hide();
            else
            {
                Fit();
                Show();
                paint = -1;
                Step();
                if (pause)
                    PaintPixels();
            }
        }

        readonly string pluginHome;
        string pluginStatus;
        bool pluginUpdate;

        void CheckPlugin()
        {
            if (pluginHome == null) return;
            pluginStatus = PluginUpdate.Inspect(pluginHome, out pluginUpdate);
            if (pluginUpdate)
                tray.ShowBalloonTip(8000, "Moonleaf letters need an update",
                    "Right-click the library and choose Update letter plugin. " + pluginStatus, ToolTipIcon.Info);
        }

        void UpdatePlugin()
        {
            if (MessageBox.Show(pluginStatus + "\n\nBack up and replace the letter plugin and helper in\n" +
                Path.Combine(pluginHome, "plugins", "moonleaf-cues") + "?\n\nRestart Hermes afterwards. Your settings stay in place.",
                "Moonleaf letters", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button2) != DialogResult.Yes) return;
            try {
                string backup = PluginUpdate.Install(pluginHome);
                CheckPlugin();
                MessageBox.Show("Letter files updated. Restart Hermes to load the plugin.\n\nBackup\n" + backup, "Moonleaf letters");
            } catch (Exception ex) {
                MessageBox.Show("Couldn't finish the update.\n" + ex.Message, "Moonleaf letters", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        void MenuAt(Point point)
        {
            if (menu.Visible)
                return;
            while (menu.Items.Count > 0)
                menu.Items[0].Dispose();
            var list = menu.Items;
            var status=Add(list, "Hermes-chan  ·  " + labels[(int)current], delegate {}).DropDownItems;
            Add(status, "Familiar  " + Application.ProductVersion, null);
            string input = !forwarding ? "Disconnected" : tail.Connected ? "Watching agent.log" : "Waiting for agent.log";
            Add(status, input + "  ·  " + activity.Count + " cues", null).ToolTipText = tail.Path;
            if (activity.Count > 0)
                Add(status, "Last cue  ·  " + labels[(int)activity.Last], null);
            list.Add(new ToolStripSeparator());
            var room = Add(list, "Library", delegate {}).DropDownItems;
            var poses = Add(list, "Animations", delegate {}).DropDownItems;
            var mail = Add(list, "Letters and sounds", delegate {}).DropDownItems;
            if (pluginStatus != null && connect) {
                Add(mail, pluginStatus, null);
                Add(mail, "Check letter plugin", delegate {
                    CheckPlugin();
                    MessageBox.Show(pluginStatus + (pluginUpdate ? "\nChoose Update letter plugin on the main menu." :
                        "\nRestart Hermes if you recently changed the plugin.") +
                        "\n\nThis check compares the installed files. Hermes decides whether each request can offer This session.", "Moonleaf letters");
                });
                if (pluginUpdate) Add(list, "Update letter plugin…", UpdatePlugin);
            }
            Add(list, "Connect to Hermes", delegate
            {
                connect = !connect;
                if (connect) CheckPlugin();
                Save();
                Step();
            }, connect);
            Add(list, "Hermes messenger", ShowChats).Enabled = connect && !pause;
            Add(list, "Open Hermes Canary", ChatWindow.OpenHermes);
            Add(room, "Keep on top", delegate
            {
                TopMost = !TopMost;
                Save();
            }, TopMost);
            Add(poses, pause ? "Resume animation" : "Pause animation", delegate
            {
                pause = !pause;
                Step();
            });
            AudioMenu(list, room, mail);
            Add(room, "Desk lamp", ToggleLamp, art.LampOn);
            Add(room, "CRT pixel filter", delegate
            {
                crt = !crt;
                Save();
                PaintPixels();
            }, crt);
            var sizes = Add(room, "Library size", delegate {}).DropDownItems;
            foreach (int i in LibrarySizes)
            {
                int units=i;
                var option=Add(sizes, (i/2)+"×   ·   "+Library.W*i/2+" × "+Library.H*i/2,
                    delegate { ResizeLibrary(units, false); }, scale==i);
                option.Enabled = Fits(i);
            }

            Add(poses, tour ? "End tour" : "Tour all animations", delegate
            {
                tour = !tour;
                showSince = Now;
                until = 0;
                pause = false;
                if (!Visible)
                    Show();
                Step();
            });
            var skyMenu = Add(room, "Window sky  ·  " + Library.Lights[art.Daylight], delegate
            {
            });
            for (int i = 0; i < Library.Lights.Length; i++)
            {
                int j = i;
                Add(skyMenu.DropDownItems, Library.Lights[j], delegate
                {
                    art.TimeMode = j;
                    SyncWeather();
                    Save();
                    PaintPixels();
                }, art.TimeMode == j);
            }

            var weatherMenu = Add(list, "Weather  ·  " + Library.Skies[art.Weather], delegate
            {
            });
            foreach (int j in new[] {Library.Seasonal, Library.Clear, Library.Overcast,
                Library.Breeze, Library.Wind, Library.Drizzle, Library.Rain, Library.Snow, Library.Twinkle})
            {
                Add(weatherMenu.DropDownItems, Library.Skies[j], delegate
                {
                    art.WeatherMode = j;
                    weatherSelected = true;
                    SyncWeather();
                    Save();
                    PaintPixels();
                }, art.WeatherMode == j);
            }

            weatherMenu.DropDownItems.Add(new ToolStripSeparator());
            Add(weatherMenu.DropDownItems, "Weather sound", delegate
            {
                weatherSound = !(weatherSound && weatherSelected);
                weatherSelected = true;
                SyncWeather();
                Save();
            }, weatherSound && weatherSelected);
            var windVolume = Add(weatherMenu.DropDownItems, "Weather volume", delegate {}).DropDownItems;
            foreach (int value in new[] { 10, 25, 50, 75, 100 })
            {
                int level = value;
                Add(windVolume, level + "%", delegate
                {
                    weatherVolume = level;
                    SyncWeather();
                    Save();
                }, weatherVolume == level);
            }

            Add(mail, "Show review reminders", delegate
            {
                notices = !notices;
                Save();
            }, notices);
            Add(mail, "Try a sample letter", delegate
            {
                new Letter(Bounds, "Read the catalogue of spring flowers", "Preview only. No action will run.", "Library practice", 60, true, allowSession: true).Show();
            });
            Add(mail, "Try a sample question", delegate {
                Letter.SampleQuestion(Bounds).Show();
            });
            poses.Add(new ToolStripSeparator());
            var computer = Add(poses, "Computer use", delegate {}).DropDownItems;
            for (int i = 0; i < labels.Length; i++)
            {
                var m = (Mood)i;
                if (Library.IsComputer(m))
                {
                    Add(computer, labels[i], delegate
                    {
                        if (!Visible) Show();
                        Peek(m, 8, 0);
                    });
                    continue;
                }
                var entry = Add(poses, labels[i], delegate
                {
                });
                for (int v = 0; v < Library.PoseCount(m); v++)
                {
                    int j = v;
                    Add(entry.DropDownItems, Library.PoseTitle(i, v), delegate
                    {
                        if (!Visible)
                            Show();
                        Peek(m, 8, j);
                    });
                }
            }

            Add(poses, "Follow Hermes", delegate
            {
                tour = pause = false;
                until = 0;
                if (!Visible)
                    Show();
                Step();
            });
            list.Add(new ToolStripSeparator());
            Add(list, Visible ? "Hide in tray" : "Show library", Toggle);
            Add(list, "Close the library", Close);
            SetForegroundWindow(Handle);
            menu.Show(point);
        }

        public Window(string[] args)
        {
            radio = new Radio(sound);
            smoke = args.Length > 0 && args[0] == "--smoke";
            Text = smoke ? "Moonleaf smoke test" : Letter.Title;
            FormBorderStyle = FormBorderStyle.None;
            ShowInTaskbar = !smoke;
            if (!smoke)
                Icon = Icon.ExtractAssociatedIcon(Assembly.GetExecutingAssembly().Location);
            AutoScaleMode = AutoScaleMode.None;
            tail = new Tail(LogPath(args));
            if (!smoke && args.Length == 0)
                pluginHome = Path.GetDirectoryName(Path.GetDirectoryName(Path.GetFullPath(tail.Path)));
            LoadPosition();
            tray.Icon = Icon.ExtractAssociatedIcon(Assembly.GetExecutingAssembly().Location);
            tray.Text = "Hermes-chan";
            tray.Visible = !smoke;
            tray.MouseClick += delegate (object o, MouseEventArgs e)
            {
                if (e.Button == MouseButtons.Left)
                    Reveal();
                else if (e.Button == MouseButtons.Right)
                    MenuAt(Cursor.Position);
            };
            MouseDown += delegate (object o, MouseEventArgs e)
            {
                since = Now;
                if (e.Button == MouseButtons.Left)
                {
                    down = Cursor.Position;
                    home = Location;
                    drag = true;
                    move = false;
                    Capture = true;
                }
            };
            MouseMove += delegate
            {
                if (!drag)
                    return;
                var p = Cursor.Position;
                int x = p.X - down.X, y = p.Y - down.Y;
                if (move || Math.Abs(x) + Math.Abs(y) > 4)
                {
                    move = true;
                    Location = new Point(home.X + x, home.Y + y);
                }
            };
            MouseWheel += delegate (object o, MouseEventArgs e)
            {
                since = Now;
                if (Library.HitsRadio(LocalX(e.X), LocalY(e.Y)) && e.Delta != 0)
                    Tune((sound.Station + (e.Delta > 0 ? Radio.Channels.Length - 1 : 1)) % Radio.Channels.Length);
            };
            MouseUp += delegate (object o, MouseEventArgs e)
            {
                if (e.Button == MouseButtons.Right)
                {
                    MenuAt(Cursor.Position);
                    return;
                }

                if (!drag)
                    return;
                drag = false;
                Capture = false;
                if (move)
                {
                    Fit();
                    Save();
                }
                else if (Math.Abs(LocalX(e.X)-88)<=10 && Math.Abs(LocalY(e.Y)+17)<=10)
                {
                    int next = 4;
                    foreach (int candidate in LibrarySizes)
                        if (candidate > scale && Fits(candidate))
                        {
                            next = candidate;
                            break;
                        }
                    ResizeLibrary(next, true);
                }
                else if (Math.Abs(LocalX(e.X)-48)<=7 && LocalY(e.Y)>=124 && LocalY(e.Y)<=151)
                    ShowChats();
                else if (Math.Abs(LocalX(e.X)-128)<=7 && LocalY(e.Y)>=124 && LocalY(e.Y)<=151)
                {
                    if (ledger != null && !ledger.IsDisposed) ledger.Close();
                    else
                    {
                        ledger = new Ledger(DatabasePath(), Reveal, forwarding ? (Action)ShowChats : null);
                        ledger.Show(this);
                    }
                }
                else if (Math.Abs(LocalX(e.X)-88)<=9 && Math.Abs(LocalY(e.Y)-132)<=9)
                    SetPalette(sound.Theme >= Library.Automatic ? 0 : (sound.Theme + 1) % Library.Automatic);
                else if (Math.Abs(LocalX(e.X)-33)<=13 && LocalY(e.Y)>=69 && LocalY(e.Y)<=103)
                    ToggleLamp();
                else if (Library.HitsDial(LocalX(e.X), LocalY(e.Y)))
                    Tune((sound.Station + 1) % Radio.Channels.Length);
                else if (Library.HitsRadio(LocalX(e.X), LocalY(e.Y)))
                {
                    radio.Toggle();
                    PaintPixels();
                }
                else if (!pause && !letterLive && activity.Get(Now) != Mood.Approval)
                    Peek(LocalX(e.X) > 124 ? Mood.Pet : LocalX(e.X) < 55 ? Mood.Tea : Mood.Hello, 3.3);
            };
            VisibleChanged += delegate { SyncForwarding(); };
            Resize += delegate { SyncForwarding(); };
            HandleDestroyed += delegate { SyncForwarding(true); };
            FormClosing += delegate { SyncForwarding(true); };
            Shown += delegate
            {
                if (connect) CheckPlugin();
                until = Now + 2.5;
                Step();
                tick.Start();
            };
            tick.Tick += delegate
            {
                Step();
            };
            FormClosed += delegate
            {
                tick.Dispose();
                ambience.Dispose();
                radio.Dispose();
                if (alert != null)
                    alert.Dispose();
                tray.Visible = false;
                tray.Dispose();
                menu.Dispose();
                signals.Dispose();
                Release();
            };
        }

        [STAThread]
        static int Main(string[] args)
        {
            SetProcessDPIAware();
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            Application.SetUnhandledExceptionMode(UnhandledExceptionMode.ThrowException);
            if (args.Length == 1 && (args[0] == "--letter-session" || args[0] == "--letter" || args[0] == "--question"))
            {
                try
                {
                    return args[0] == "--question" ? Letter.Ask() : Letter.Run(args[0] == "--letter-session");
                }
                catch (Exception)
                {
                    return 2;
                }
            }

            if (args.Length == 1 && args[0] == "--undelivered")
            {
                if (Letter.Opening() == IntPtr.Zero) return 2;
                MessageBox.Show("I couldn't confirm your answer. Please check the request in Hermes.", "Moonleaf · Letter", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return 0;
            }
#if LETTER_HELPER
            // A pinned helper must never start an unpaired library from the plugin folder.
            return 2;
#else
            bool smoke = args.Length > 0 && args[0] == "--smoke";
            bool fresh;
            using (restore = new EventWaitHandle(false, EventResetMode.AutoReset, @"Local\MoonleafMiniRestore" + (smoke ? "Test" : "")))
            using (var mutex = new System.Threading.Mutex(true, @"Local\MoonleafMini" + (smoke ? "Test" : ""), out fresh))
            {
                if (!fresh)
                {
                    if (!smoke)
                        restore.Set();
                    return 0;
                }

                try
                {
                    Application.Run(new Window(args));
                    return 0;
                }
                catch (Exception ex)
                {
                    if (smoke)
                    {
                        Console.Error.WriteLine(ex);
                        return 1;
                    }

                    MessageBox.Show(ex.Message, "Moonleaf Library");
                    return 1;
                }
            }
#endif
        }
    }
}
