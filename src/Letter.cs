using System;
using System.Text;
using System.IO;
using System.Drawing;
using System.Windows.Forms;
using System.Diagnostics;
using System.Runtime.InteropServices;
using System.Threading;

namespace Moonleaf
{
    // One child process per redacted request. Private, inherited streams carry the
    // decision. The named event lets the mascot pose, and carries no authority.
    partial class Letter : Form
    {
        const string Flag = @"Local\Moonleaf_LetterOpen";
        internal const string Title = "Hermes-chan · Moonleaf Library";
        [DllImport("user32", CharSet = CharSet.Unicode)]
        static extern IntPtr FindWindow(string cls, string title);
        [DllImport("user32")]
        static extern bool GetWindowRect(IntPtr w, out RectangleEdges r);
        [DllImport("user32")]
        static extern bool SetForegroundWindow(IntPtr w);
        [DllImport("user32")]
        static extern bool ShowWindowAsync(IntPtr w, int mode);
        [DllImport("user32")]
        static extern bool IsIconic(IntPtr w);
        [DllImport("user32")]
        static extern bool IsWindowVisible(IntPtr w);
        struct RectangleEdges
        {
            public int l, t, r, b;
        }

        readonly Color ink = Color.FromArgb(44, 27, 51), wine = Color.FromArgb(109, 48, 69), cream = Color.FromArgb(255, 240, 201), amber = Color.FromArgb(255, 192, 98);
        readonly bool direct;
        readonly System.Windows.Forms.Timer timer = new System.Windows.Forms.Timer();
        readonly Stopwatch shown = new Stopwatch();
        readonly Label countdown = new Label();
        readonly Button accept = new Button();
        readonly int limit;
        internal bool Once, Session;
        Bitmap stamp;
        readonly Options audioPrefs = new Options();
        float zoom = 1;
        int baseW, baseH;
        Rectangle[] originalBounds;
        Font[] originalFonts;
        void ResizeLetter(int percentage, Rectangle anchor)
        {
            var screen = Screen.FromRectangle(anchor).WorkingArea;
            zoom = Math.Min(percentage / 100f, Math.Min((screen.Width - 12f) / baseW, (screen.Height - 12f) / baseH));
            SuspendLayout();
            Size = new Size((int)Math.Round(baseW * zoom), (int)Math.Round(baseH * zoom));
            for (int i = 0; i < Controls.Count; i++)
            {
                var ctrl = Controls[i];
                var p = originalBounds[i];
                var f = originalFonts[i];
                var prior = ctrl.Font;
                // At the screen limit several zoom settings have the same size.
                // WinForms may keep the old font when assigned an equal one.
                float target = f.Size * zoom;
                if (Math.Abs(prior.Size - target) > .001f)
                {
                    var replacement = new Font(f.FontFamily, target, f.Style, GraphicsUnit.Pixel);
                    ctrl.Font = replacement;
                    if (!Object.ReferenceEquals(ctrl.Font, replacement)) replacement.Dispose();
                    if (!Object.ReferenceEquals(ctrl.Font, prior) && !Object.ReferenceEquals(prior, f)) prior.Dispose();
                }
                ctrl.Bounds = new Rectangle((int)Math.Round(p.Left * zoom), (int)Math.Round(p.Top * zoom), (int)Math.Round(p.Width * zoom), (int)Math.Round(p.Height * zoom));
            }

            if (questions != null) ShowPage();
            Place(anchor);
            ResumeLayout();
            Invalidate(true);
        }

        void ZoomBy(int delta)
        {
            var settings = new Options();
            int j = Math.Min(Options.Sizes.Length - 1, Math.Max(0, Array.IndexOf(Options.Sizes, audioPrefs.Size) + delta));
            audioPrefs.Size = settings.Size = Options.Sizes[j];
            settings.Save();
            ResizeLetter(audioPrefs.Size, FindLibrary());
        }

        internal static bool ShowingLetter(string flag = Flag)
        {
            try
            {
                using (var e = EventWaitHandle.OpenExisting(flag))
                    return e.WaitOne(0);
            }
            catch (WaitHandleCannotBeOpenedException)
            {
                return false;
            }
            catch (UnauthorizedAccessException)
            {
                return false;
            }
        }

        internal const string Forwarding = "Moonleaf.Forwarding";
        [DllImport("user32", CharSet = CharSet.Unicode)]
        static extern IntPtr GetProp(IntPtr window, string name);

        internal static IntPtr Opening()
        {
            IntPtr window = FindWindow(null, Title);
            if (window == IntPtr.Zero || !IsWindowVisible(window) || IsIconic(window)) return IntPtr.Zero;
            return GetProp(window, Forwarding);
        }

        // The helper may outlive both its launching hook and the original
        // window. A new opening must never pick up an earlier queued letter.
        internal static bool ShowLive(Letter card, IntPtr opening)
        {
            if (opening == IntPtr.Zero || Opening() != opening) return false;
            using (var watch = new System.Windows.Forms.Timer { Interval = 200 })
            {
                watch.Tick += delegate { if (Opening() != opening) card.Close(); };
                watch.Start();
                Application.Run(card);
            }
            return Opening() == opening;
        }

        public static Rectangle FindLibrary()
        {
            var hwnd = FindWindow(null, Title);
            RectangleEdges r;
            if (hwnd != IntPtr.Zero && IsWindowVisible(hwnd) && GetWindowRect(hwnd, out r))
                return Rectangle.FromLTRB(r.l, r.t, r.r, r.b);
            var b = Screen.PrimaryScreen.WorkingArea;
            return new Rectangle(b.Right - 10, b.Bottom - 10, 1, 1);
        }

        public void Place(Rectangle a)
        {
            var b = Screen.FromRectangle(a).WorkingArea;
            int x = a.Left - Width - 6;
            if (x < b.Left)
                x = a.Right + 6;
            if (x + Width > b.Right)
                x = b.Right - Width - 8;
            int y = a.Top + (a.Height - Height) / 2;
            Location = new Point(Math.Max(b.Left, x), Math.Max(b.Top, Math.Min(b.Bottom - Height - 8, y)));
        }

        protected override bool ShowWithoutActivation
        {
            get
            {
                return true;
            }
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            var g = e.Graphics;
            g.ScaleTransform(zoom, zoom);
            g.InterpolationMode = System.Drawing.Drawing2D.InterpolationMode.NearestNeighbor;
            g.PixelOffsetMode = System.Drawing.Drawing2D.PixelOffsetMode.Half;
            int Width = baseW, Height = baseH;
            Action<Color, int, int, int, int> box = (c, x, y, w, h) =>
            {
                using (var brush = new SolidBrush(c))
                    g.FillRectangle(brush, x, y, w, h);
            };
            box(ink, 0, 0, Width, Height);
            box(amber, 3, 3, Width - 6, Height - 6);
            box(wine, 6, 6, Width - 12, Height - 12);
            box(cream, 10, 10, Width - 20, Height - 20);
            box(ink, 10, 10, Width - 20, 76);
            box(wine, 10, 86, Width - 20, 4);
            for (int i = 0; i < 4; i++)
            {
                int x = i % 2 == 0 ? 8 : Width - 9, y = i < 2 ? 8 : Height - 9;
                for (int j = -6; j <= 6; j++)
                {
                    int w = 6 - Math.Abs(j);
                    box(ink, x - w, y + j, 2 * w + 1, 1);
                }

                box(amber, x - 2, y - 2, 5, 5);
            }

            if (risk != null)
            {
                using (var brush = new SolidBrush(risk.Lamp))
                {
                    g.FillEllipse(brush, direct ? 332 : 285, 24, 16, 16);
                    g.FillRectangle(Brushes.White, direct ? 336 : 289, 27, 4, 4);
                }
            }
            if (stamp != null)
                g.DrawImage(stamp, new Rectangle(17, 13, 76, 71));
        }

        Label LabelAt(string text, Rectangle r, Color fg, Color bg, int size, bool bold)
        {
            var l = new Label
            {
                Text = text,
                UseMnemonic = false,
                Bounds = r,
                ForeColor = fg,
                BackColor = bg,
                Font = new Font("Segoe UI", size, bold ? FontStyle.Bold : FontStyle.Regular, GraphicsUnit.Pixel),
                TextAlign = ContentAlignment.MiddleLeft
            };
            Controls.Add(l);
            return l;
        }

        void ButtonAt(Button button, string text, Rectangle r, Color color, Action action)
        {
            button.Bounds = r;
            button.Text = text;
            button.BackColor = color;
            button.ForeColor = Color.White;
            button.Font = new Font("Segoe UI", 15, FontStyle.Bold, GraphicsUnit.Pixel);
            button.FlatStyle = FlatStyle.Flat;
            button.FlatAppearance.BorderColor = ink;
            button.FlatAppearance.BorderSize = 2;
            button.Click += delegate
            {
                action();
            };
            Controls.Add(button);
        }

        static string Plain(string value)
        {
            var s = new StringBuilder();
            foreach (char c in (value ?? "").Replace("\r\n", "\n"))
            {
                if (c == '\n')
                    s.Append('\n');
                else if (char.IsControl(c) || char.GetUnicodeCategory(c) == System.Globalization.UnicodeCategory.Format || c == '\u2028' || c == '\u2029')
                    s.Append("\\u" + ((int)c).ToString("X4"));
                else
                    s.Append(c);
            }

            return s.ToString().Replace("\n", "\r\n");
        }

        internal static string RequestText(string command, string description, string surface, Risk estimate, bool demo)
        {
            return (demo ? "SAMPLE APPROVAL" : "APPROVAL REQUEST") + " / " + Plain(surface)
                + "\r\nRISK / " + estimate.Level + " (estimate)\r\n" + estimate.Summary
                + "\r\n\r\nCOMMAND / CODE\r\n" + Plain(command)
                + "\r\n\r\nREASON\r\n" + Plain(description);
        }

        internal Action<string> CopyText = text => Clipboard.SetText(text, TextDataFormat.UnicodeText);
        readonly Risk risk;
        public Letter(Rectangle a, string command = null, string description = null, string surface = null, int seconds = 0, bool demo = false, Question[] pages = null, bool allowSession = false)
        {
            questions = pages;
            allowSession = allowSession || demo;
            bool asking = questions != null;
            direct = command != null;
            risk = asking ? null : Risk.Assess(command, description, surface);
            int palette = audioPrefs.Theme;
            ink = Color.FromArgb(Library.Tone(palette, 0) | unchecked((int)0xff000000));
            wine = Color.FromArgb(Library.Tone(palette, 1) | unchecked((int)0xff000000));
            amber = Color.FromArgb(Library.Tone(palette, 5) | unchecked((int)0xff000000));
            limit = seconds;
            Text = asking ? "Hermes-chan · A question for you" : demo ? "Moonleaf · Sample letter" : direct ? "Hermes-chan · Approval request" : "Hermes-chan · A letter for you";
            FormBorderStyle = FormBorderStyle.None;
            StartPosition = FormStartPosition.Manual;
            TopMost = true;
            ShowInTaskbar = direct || asking;
            AutoScaleMode = AutoScaleMode.None;
            DoubleBuffered = true;
            KeyPreview = true;
            BackColor = ink;
            Rectangle area = Screen.FromRectangle(a).WorkingArea;
            // Lay out all three choices at their design width. ResizeLetter
            // scales the entire row to fit, including narrow work areas.
            int w = direct ? 560 : Math.Min(area.Width - 10, asking ? 560 : 488);
            int h = direct ? 470 : Math.Min(area.Height - 10, asking ? 500 : 224);
            baseW = w;
            baseH = h;
            Size = new Size(w, h);
            Place(a);
            var art = new Library
            {
                Theme = audioPrefs.Theme
            };
            art.Draw(Mood.Approval, 6, 6);
            using (var full = art.Bitmap(1))
                stamp = full.Clone(new Rectangle(52 + Library.X, 42 + Library.Y, 76, 71), full.PixelFormat);
            LabelAt(demo ? "SAMPLE   /   No live request" : "MOONLEAF   /   HERMES", new Rectangle(108, 18, direct || asking ? 216 : 172, 22), amber, ink, 13, true);
            LabelAt(asking ? "A question for you" : direct ? "Allow this action?" : "Reminder", new Rectangle(107, 40, direct || asking ? 213 : 177, 36), cream, ink, 22, true);
            if (asking)
                BuildQuestions(w,h);
            else
            {
                int leftLamp = direct ? 354 : 307;
                LabelAt(risk.Level, new Rectangle(leftLamp, 20, 103, 24), risk.Lamp, ink, 15, true);
                if (direct)
                    LabelAt(risk.Reason, new Rectangle(322, 46, 151, 29), cream, ink, 12, false);
                else
                    LabelAt("See Hermes", new Rectangle(leftLamp, 46, 94, 26), cream, ink, 12, false);
                var cancel = new Button();
                ButtonAt(cancel, direct ? "Deny" : "Later", new Rectangle(24, h - 61, direct ? 112 : (w - 60) / 2, 39), wine, delegate
                {
                    Close();
                });
                ButtonAt(accept, direct ? "Approve once" : "Review in Hermes", new Rectangle(direct ? w - 189 : (w + 12) / 2, h - 61, direct ? 165 : (w - 60) / 2, 39), Color.FromArgb(25, 98, 95), delegate
                {
                    if (!direct)
                    {
                        if (FocusHermes())
                            Close();
                        else
                            accept.Text = "Open Hermes manually";
                        return;
                    }

                    if (shown.Elapsed.TotalSeconds < 1.2 || shown.Elapsed.TotalSeconds >= limit)
                        return;
                    Once = true;
                    Close();
                });
                if (direct)
                {
                    var session = new Button();
                    ButtonAt(session, "This session", new Rectangle(146, h - 61, w - 345, 39),
                        allowSession ? Color.FromArgb(67, 67, 96) : Color.FromArgb(234, 223, 205), delegate
                    {
                        if (!allowSession || !session.Enabled || shown.Elapsed.TotalSeconds < 1.2 || shown.Elapsed.TotalSeconds >= limit) return;
                        Session = true;
                        Close();
                    });
                    session.Enabled = false;
                    LabelAt("REQUEST  /  " + Plain(surface), new Rectangle(24, 95, w - 164, 26), wine, cream, 14, true);
                    countdown.Bounds = new Rectangle(w - 142, 95, 117, 26);
                    countdown.Text = Math.Max(0,limit) + " s left";
                    countdown.TextAlign = ContentAlignment.MiddleRight;
                    countdown.ForeColor = wine;
                    countdown.BackColor = cream;
                    countdown.Font = new Font("Consolas", 14, FontStyle.Bold, GraphicsUnit.Pixel);
                    Controls.Add(countdown);
                    var details = new TextBox
                    {
                        Multiline = true,
                        ReadOnly = true,
                        WordWrap = true,
                        ShortcutsEnabled = true,
                        ScrollBars = ScrollBars.Vertical,
                        BackColor = Color.FromArgb(255, 251, 235),
                        ForeColor = ink,
                        BorderStyle = BorderStyle.FixedSingle,
                        MaxLength = 0,
                        Font = new Font("Consolas", 15, FontStyle.Regular, GraphicsUnit.Pixel),
                        Bounds = new Rectangle(24, 124, w - 48, h - 224)
                    };
                    string content = RequestText(command, description, surface, risk, demo);
                    details.Text = content;
                    Controls.Add(details);
                    if (details.Text != content)
                        throw new InvalidDataException();
                    if (allowSession)
                        LabelAt("Read the full command before deciding.", new Rectangle(24, h - 99, w - 215, 30), wine, cream, 14, false);
                    else
                    {
                        const string scope = "Hermes allows one run only.";
                        session.AccessibleDescription = scope;
                        LabelAt(scope, new Rectangle(24, h - 99, w - 344, 30), wine, cream, 14, true);
                        var review = new Button();
                        ButtonAt(review, "Open Hermes", new Rectangle(w - 314, h - 99, 128, 31), Color.FromArgb(67, 67, 96), delegate
                        {
                            if (!FocusHermes()) review.Text = "Open manually";
                        });
                    }
                    var copy = new Button();
                    ButtonAt(copy, "Copy request", new Rectangle(w - 178, h - 99, 154, 31), Color.FromArgb(55, 72, 101), delegate
                    {
                        try
                        {
                            CopyText(content);
                            copy.Text = "Copied";
                        }
                        catch (ExternalException) { copy.Text = "Retry copy"; }
                    });
                    copy.AccessibleName = "Copy full approval request and risk estimate";
                    accept.Enabled = false;
                    timer.Interval = 200;
                    timer.Tick += delegate
                    {
                        int left = limit - (int)shown.Elapsed.TotalSeconds;
                        countdown.Text = Math.Max(0, left) + " s left";
                        if (left <= 0)
                        {
                            Once = false;
                            Close();
                        }
                        else if (shown.Elapsed.TotalSeconds >= 1.2)
                        {
                            accept.Enabled = true;
                            if (allowSession) session.Enabled = true;
                        }
                    };
                    Shown += delegate
                    {
                        shown.Start();
                        timer.Start();
                        details.SelectionStart = 0;
                        details.SelectionLength = 0;
                        details.ScrollToCaret();
                    };
                }
                else
                {
                    LabelAt("No approval card arrived. Check the pending request in Hermes.", new Rectangle(24, 95, w - 48, 60), ink, cream, 16, false);
                }

            }
            ButtonAt(new Button(), "−", new Rectangle(w - 85, 32, 32, 32), wine, delegate
            {
                ZoomBy(-1);
            });
            ButtonAt(new Button(), "+", new Rectangle(w - 50, 32, 32, 32), wine, delegate
            {
                ZoomBy(1);
            });
            originalBounds = new Rectangle[Controls.Count];
            originalFonts = new Font[Controls.Count];
            for (int i = 0; i < Controls.Count; i++)
            {
                originalBounds[i] = Controls[i].Bounds;
                originalFonts[i] = Controls[i].Font;
            }

            ResizeLetter(audioPrefs.Size, a);
            Shown += delegate
            {
                audioPrefs.Ring();
            };
            Point grab = Point.Empty;
            foreach (Control part in new Control[]
            {
                this,
                Controls[0],
                Controls[1]
            }

            )
            {
                part.MouseDown += delegate (object sender, MouseEventArgs e)
                {
                    if (e.Button == MouseButtons.Left)
                        grab = Point.Subtract(Cursor.Position, new Size(Location));
                };
                part.MouseMove += delegate (object sender, MouseEventArgs e)
                {
                    if (e.Button != MouseButtons.Left || grab.IsEmpty)
                        return;
                    var desktop = Screen.FromPoint(Cursor.Position).WorkingArea;
                    Location = new Point(Math.Max(desktop.Left, Math.Min(Cursor.Position.X - grab.X, desktop.Right - Width)), Math.Max(desktop.Top, Math.Min(Cursor.Position.Y - grab.Y, desktop.Bottom - Height)));
                };
                part.MouseUp += delegate
                {
                    grab = Point.Empty;
                };
            }

            KeyDown += delegate (object sender, KeyEventArgs e)
            {
                if (e.Control && (e.KeyCode == Keys.Oemplus || e.KeyCode == Keys.Add))
                    ZoomBy(1);
                if (e.Control && (e.KeyCode == Keys.OemMinus || e.KeyCode == Keys.Subtract))
                    ZoomBy(-1);
                if (e.KeyCode == Keys.Escape)
                    Close();
            };
            FormClosed += delegate
            {
                timer.Dispose();
                foreach (Font f in originalFonts)
                    f.Dispose();
                if (stamp != null)
                {
                    stamp.Dispose();
                    stamp = null;
                }
            };
        }

        static bool FocusHermes()
        {
            foreach (var proc in Process.GetProcesses())
            {
                using (proc)
                    try
                    {
                        if (!proc.ProcessName.StartsWith("hermes", StringComparison.OrdinalIgnoreCase) || proc.MainWindowHandle == IntPtr.Zero)
                            continue;
                        string path = proc.MainModule.FileName;
                        if (path.IndexOf(@"\NousResearch.Hermes", StringComparison.OrdinalIgnoreCase) < 0)
                            continue;
                        if (IsIconic(proc.MainWindowHandle))
                            ShowWindowAsync(proc.MainWindowHandle, 9);
                        return SetForegroundWindow(proc.MainWindowHandle);
                    }
                    catch (Exception)
                    {
                    }
            }

            return false;
        }

        static string Decode(string s)
        {
            return Encoding.UTF8.GetString(Convert.FromBase64String(s));
        }

        public static int Run(bool allowSession = false)
        {
            using (var reader = new StreamReader(Console.OpenStandardInput(), Encoding.ASCII))
            {
                string id = reader.ReadLine(), digest = reader.ReadLine();
                int timeout = int.Parse(reader.ReadLine());
                string command = Decode(reader.ReadLine()), reason = Decode(reader.ReadLine()), surface = Decode(reader.ReadLine());
                if (id.Length != 32 || digest.Length != 64 || timeout < 2 || String.IsNullOrWhiteSpace(command))
                    return 2;
                IntPtr opening = Opening();
                if (opening == IntPtr.Zero) return 2;
                Stopwatch clock = Stopwatch.StartNew();
                using (var gate = new Mutex(false, @"Local\Moonleaf_ReviewDesk"))
                {
                    bool owns = false;
                    try
                    {
                        try
                        {
                            owns = gate.WaitOne(TimeSpan.FromSeconds(timeout - 1));
                        }
                        catch (AbandonedMutexException)
                        {
                            owns = true;
                        }

                        bool once = false, session = false;
                        if (owns && clock.Elapsed.TotalSeconds < timeout - 1)
                        {
                            using (var e = new EventWaitHandle(false, EventResetMode.ManualReset, Flag))
                            {
                                e.Set();
                                try
                                {
                                    using (var card = new Letter(FindLibrary(), command, reason, surface, timeout - (int)Math.Ceiling(clock.Elapsed.TotalSeconds), allowSession: allowSession))
                                    {
                                        if (!ShowLive(card, opening)) return 2;
                                        session = allowSession && card.Session && clock.Elapsed.TotalSeconds < timeout;
                                        once = card.Once && clock.Elapsed.TotalSeconds < timeout;
                                    }
                                }
                                finally { e.Reset(); }
                            }
                        }

                        using (var writer = new StreamWriter(Console.OpenStandardOutput(), Encoding.ASCII))
                            writer.WriteLine(id + " " + digest + " " + (session ? "session" : once ? "once" : "deny"));
                        return 0;
                    }
                    finally
                    {
                        if (owns)
                            gate.ReleaseMutex();
                    }
                }
            }
        }
    }
}
