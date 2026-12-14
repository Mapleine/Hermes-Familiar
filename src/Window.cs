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
        readonly Tail tail;
        readonly Activity activity = new Activity();
        readonly Signals signals = new Signals();
        readonly Stopwatch clock = Stopwatch.StartNew();
        readonly Random dice = new Random();
        readonly NotifyIcon tray = new NotifyIcon();
        readonly ContextMenuStrip menu = new ContextMenuStrip();
        readonly string prefs = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "MoonleafMini", "window.txt");
        int scale = 2, frame, ambient;
        double poll = -1, next = 8, until, since, paint = -1, showSince;
        bool pause, tour, drag, move, smoke;
        int smokeStep;
        readonly int[] previous = new int[14];
        double changeAt, checkAt;
        int requestedVariant = -1, seenRequests;
        bool studio;
        bool notices = true, letterLive;
        Letter alert;
        EventWaitHandle liveFlag;
        void Letters(double now)
        {
            if (smoke)
                return;
            if (now >= checkAt)
            {
                try
                {
                    if (liveFlag == null)
                        liveFlag = new EventWaitHandle(false, EventResetMode.ManualReset, @"Local\Moonleaf_LetterOpen");
                    letterLive = liveFlag.WaitOne(0);
                }
                catch (UnauthorizedAccessException)
                {
                    letterLive = false;
                }
                catch (System.Threading.WaitHandleCannotBeOpenedException)
                {
                    letterLive = false;
                }

                checkAt = now + .35;
            }

            if (alert != null && !alert.IsDisposed && (!activity.Waiting || !notices || letterLive))
                alert.Close();
            if (activity.Requests != seenRequests)
            {
                seenRequests = activity.Requests;
                if (activity.Waiting && notices && !letterLive)
                {
                    if (alert != null && !alert.IsDisposed)
                        alert.Close();
                    alert = new Letter(Visible ? Bounds : Letter.FindLibrary());
                    alert.Show();
                }
            }
        }

        void ChangeScene(Mood m, int variant, double now)
        {
            if (variant < 0)
            {
                int i = (int)m;
                int count = Library.PoseCount(m);
                variant = m == Mood.Composing ? previous[i] % count : previous[i] == 0 ? dice.Next(count) : (previous[i] + dice.Next(count - 1)) % count;
                previous[i] = variant + 1;
            }

            art.Variant = variant;
            if (m == Mood.Resting && variant == 2)
                art.Dream = dice.Next(5);
            current = m;
            changeAt = now + (m == Mood.Idle ? 14 : m == Mood.Resting ? 19 : m == Mood.Composing ? 6 : 8);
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
            "Hello!"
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

        void Canvas()
        {
            Release();
            int w = Library.W * scale, h = Library.H * scale;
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
            art.Station = sound.Folder == "" ? sound.Station : 3;
            art.Theme = sound.Theme;
            art.Draw(current, frame++, ambient++);
            int w = Library.W * scale;
            for (int y = 0; y < Library.H; y++)
            {
                int row = y * w * scale;
                for (int x = 0; x < Library.W; x++)
                {
                    int c = art.px[y * Library.W + x];
                    for (int i = 0; i < scale; i++)
                        pixels[row + x * scale + i] = c;
                }

                for (int k = 1; k < scale; k++)
                    Array.Copy(pixels, row, pixels, row + k * w, w);
            }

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
                File.WriteAllLines(prefs, new[] { Left.ToString(), Top.ToString(), scale.ToString(), TopMost.ToString(), art.TimeMode.ToString(), art.WeatherMode.ToString(), notices.ToString() });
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
                        scale = Math.Min(5, Math.Max(2, int.Parse(v[2])));
                        TopMost = bool.Parse(v[3]);
                        if (v.Length >= 7)
                        {
                            art.TimeMode = Math.Max(0, Math.Min(4, int.Parse(v[4])));
                            art.WeatherMode = Math.Max(0, Math.Min(7, int.Parse(v[5])));
                            notices = bool.Parse(v[6]);
                        }

                        Location = new Point(int.Parse(v[0]), int.Parse(v[1]));
                    }
                }
            }
            catch (Exception)
            {
                scale = 2;
            }

            Canvas();
            Fit();
        }

        void Peek(Mood m, double duration, int variant = -1)
        {
            tour = false;
            extra = m;
            requestedVariant = variant;
            ChangeScene(m, variant, Now);
            until = Now + duration;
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
                        scale = 5;
                        Canvas();
                        Fit();
                        break;
                    case 5:
                        scale = 2;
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

            if (now >= poll)
            {
                int n = activity.Count;
                tail.Poll(activity, now);
                signals.Poll(activity, now);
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
            Letters(now);
            if (studio && (m == Mood.Writing || m == Mood.Thinking))
                m = Mood.Composing;
            if (!Visible || pause || WindowState == FormWindowState.Minimized)
            {
                tick.Interval = 500;
                return;
            }

            int desired = -1;
            if (tour)
            {
                int i = (int)((now - showSince) / 3.5);
                if (i >= 44)
                    tour = false;
                else
                {
                    m = i >= 42 ? Mood.Idle : (Mood)((i + 1) % 14);
                    desired = i >= 42 ? i - 39 : i / 14;
                }
            }

            if (!tour)
            {
                if (now < until)
                {
                    m = extra;
                    desired = requestedVariant;
                }
                else if (m == Mood.Idle)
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
                m = (Mood)((int)(now * 6) % 14);
            if (letterLive || activity.Waiting)
            {
                m = Mood.Approval;
                desired = -1;
            }

            if (m != current || now >= changeAt || (desired >= 0 && art.Variant != desired))
                ChangeScene(m, desired, now);
            tick.Interval = smoke ? 65 : m == Mood.Resting ? 330 : m == Mood.Idle ? 245 : 125;
            if (now >= paint)
            {
                PaintPixels();
                paint = now + .75 * tick.Interval / 1000;
            }

            string label = "Hermes-chan  ·  " + (tour ? "Tour  ·  " : "") + labels[(int)m] + " · " + Library.PoseTitle((int)m, art.Variant);
            if (radio.Playing)
                label = "♫ " + radio.Label + " · " + labels[(int)m];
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

        void AudioMenu(ToolStripItemCollection list)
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
            for (int i = 0; i < 3; i++)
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
            var themes = Add(list, "Palette  ·  " + Library.Themes[sound.Theme], delegate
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

            var letters = Add(list, "Letters  ·  " + sound.Size + "%  ·  " + Options.Names[sound.Chime], delegate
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
        }

        static EventWaitHandle restore;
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

        void MenuAt(Point point)
        {
            if (menu.Visible)
                return;
            while (menu.Items.Count > 0)
                menu.Items[0].Dispose();
            var list = menu.Items;
            Add(list, "Hermes-chan  ·  " + labels[(int)current], null);
            string input = tail.Connected ? "Watching agent.log" : "Waiting for agent.log";
            Add(list, input + "  ·  " + activity.Count + " cues", null).ToolTipText = tail.Path;
            if (activity.Count > 0)
                Add(list, "Last cue  ·  " + labels[(int)activity.Last], null);
            list.Add(new ToolStripSeparator());
            Add(list, "Music studio for this session", delegate
            {
                studio = !studio;
                Step();
            }, studio);
            Add(list, Visible ? "Hide in tray" : "Show library", Toggle);
            Add(list, "Keep on top", delegate
            {
                TopMost = !TopMost;
                Save();
            }, TopMost);
            Add(list, pause ? "Resume animation" : "Pause animation", delegate
            {
                pause = !pause;
                Step();
            });
            AudioMenu(list);
            var sizes = Add(list, "Library size", delegate
            {
            });
            for (int i = 2; i <= 5; i++)
            {
                int s = i;
                Add(sizes.DropDownItems, s + "×   ·   " + Library.W * s + " × " + Library.H * s, delegate
                {
                    Point corner = new Point(Right, Bottom);
                    scale = s;
                    Canvas();
                    Location = new Point(corner.X - Width, corner.Y - Height);
                    Fit();
                    PaintPixels();
                    Save();
                }, scale == i);
            }

            list.Add(new ToolStripSeparator());
            Add(list, tour ? "End tour" : "Tour all animations", delegate
            {
                tour = !tour;
                showSince = Now;
                until = 0;
                pause = false;
                if (!Visible)
                    Show();
                Step();
            });
            var skyMenu = Add(list, "Window sky  ·  " + Library.Lights[art.Daylight], delegate
            {
            });
            for (int i = 0; i < Library.Lights.Length; i++)
            {
                int j = i;
                Add(skyMenu.DropDownItems, Library.Lights[j], delegate
                {
                    art.TimeMode = j;
                    Save();
                    PaintPixels();
                }, art.TimeMode == j);
            }

            var weatherMenu = Add(list, "Weather  ·  " + Library.Skies[art.Weather], delegate
            {
            });
            for (int i = 0; i < Library.Skies.Length; i++)
            {
                int j = i;
                Add(weatherMenu.DropDownItems, Library.Skies[j], delegate
                {
                    art.WeatherMode = j;
                    Save();
                    PaintPixels();
                }, art.WeatherMode == j);
            }

            Add(list, "Show review reminders", delegate
            {
                notices = !notices;
                Save();
            }, notices);
            Add(list, "Try a sample letter", delegate
            {
                new Letter(Bounds, "Read the catalogue of spring flowers", "Preview only. No action will run.", "Library practice", 60, true).Show();
            });
            var poses = Add(list, "Preview a pose", delegate
            {
            });
            for (int i = 0; i < labels.Length; i++)
            {
                var m = (Mood)i;
                var entry = Add(poses.DropDownItems, labels[i], delegate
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

            Add(list, "Follow Hermes", delegate
            {
                tour = pause = false;
                until = 0;
                if (!Visible)
                    Show();
                Step();
            });
            list.Add(new ToolStripSeparator());
            Add(list, "Close the library", Close);
            SetForegroundWindow(Handle);
            menu.Show(point);
        }

        public Window(string[] args)
        {
            radio = new Radio(sound);
            smoke = args.Length > 0 && args[0] == "--smoke";
            Text = "Hermes-chan · Moonleaf Library";
            FormBorderStyle = FormBorderStyle.None;
            ShowInTaskbar = !smoke;
            if (!smoke)
                Icon = Icon.ExtractAssociatedIcon(Assembly.GetExecutingAssembly().Location);
            AutoScaleMode = AutoScaleMode.None;
            tail = new Tail(LogPath(args));
            tail.Poll(activity, 0);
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
                if (Library.HitsRadio(e.X / scale - Library.X, e.Y / scale - Library.Y) && e.Delta != 0)
                    Tune((sound.Station + (e.Delta > 0 ? 2 : 1)) % 3);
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
                else if (Math.Abs(e.X / scale - Library.X - 88) <= 9 && Math.Abs(e.Y / scale - Library.Y - 132) <= 9)
                    SetPalette(sound.Theme == 5 ? 7 : (sound.Theme + 1) % Library.Themes.Length);
                else if (Library.HitsRadio(e.X / scale - Library.X, e.Y / scale - Library.Y))
                {
                    radio.Toggle();
                    PaintPixels();
                }
                else if (!pause && !letterLive && activity.Get(Now) != Mood.Approval)
                    Peek(e.X > (124 + Library.X) * scale ? Mood.Pet : e.X < (55 + Library.X) * scale ? Mood.Tea : Mood.Hello, 3.3);
            };
            Shown += delegate
            {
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
                radio.Dispose();
                if (liveFlag != null)
                    liveFlag.Dispose();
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
            if (args.Length == 1 && args[0] == "--letter")
            {
                try
                {
                    return Letter.Run();
                }
                catch (Exception)
                {
                    return 2;
                }
            }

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
        }
    }
}
