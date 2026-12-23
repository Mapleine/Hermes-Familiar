using System;
using System.Drawing;
using System.IO;
using System.Text;
using System.Threading;
using System.Windows.Forms;

namespace Moonleaf
{
    internal sealed class Question
    {
        internal string Title, Written = "";
        internal string[] Choices;
        internal bool Multi;
        internal int Mask;
        internal bool Answered { get { return Mask != 0 || Written.Trim().Length > 0; } }
        internal string Encode()
        {
            return Mask != 0 ? "pick " + Mask : "text " + Convert.ToBase64String(Encoding.UTF8.GetBytes(Written.Trim()));
        }
    }

    partial class Letter
    {
        readonly Question[] questions;
        Panel body;
        Label pageNumber;
        Button previous;
        int page;
        internal bool Submitted;
        internal static Letter SampleQuestion(Rectangle anchor)
        {
            return new Letter(anchor, demo:true, pages:new[] {
                new Question { Title="Which sky should I paint for the library?", Choices=new[]{"Peach sunset (Recommended)", "Starry night", "Summer rain"} },
                new Question { Title="What should I tuck into the picture?", Multi=true, Choices=new[]{"A sleeping calico", "Forget-me-nots", "A paper crane"} }
            });
        }

        void BuildQuestions(int w, int h)
        {
            pageNumber = LabelAt("",new Rectangle(24,95,w-48,26),wine,cream,14,true);
            body = new Panel { Font=new Font("Segoe UI",14,GraphicsUnit.Pixel), Bounds = new Rectangle(24,124,w-48,h-201), AutoScroll=true, BackColor=cream };
            Controls.Add(body);
            ButtonAt(new Button(),limit == 0 ? "Close sample" : "Use Hermes",new Rectangle(24,h-61,142,39),wine,delegate {
                if (limit > 0) FocusHermes();
                Close();
            });
            previous = new Button();
            ButtonAt(previous,"Back",new Rectangle(177,h-61,96,39),Color.FromArgb(67,67,96),delegate {
                if (page > 0) { page--; ShowPage(); }
            });
            ButtonAt(accept,"Send answer",new Rectangle(w-214,h-61,190,39),Color.FromArgb(25,98,95),delegate {
                if (!questions[page].Answered) return;
                if (page+1 < questions.Length) { page++; ShowPage(); return; }
                foreach (var q in questions) if (!q.Answered) return;
                Submitted = limit == 0 || shown.Elapsed.TotalSeconds < limit;
                Close();
            });
            if (limit > 0)
            {
                timer.Interval = 500;
                timer.Tick += delegate { if (shown.Elapsed.TotalSeconds >= limit) Close(); };
                Shown += delegate { shown.Start(); timer.Start(); };
            }
        }

        int Scaled(int n) { return (int)Math.Round(n*zoom); }

        void ShowPage()
        {
            var q = questions[page];
            pageNumber.Text = "QUESTION  " + (page+1) + " / " + questions.Length + "     " +
                (q.Choices.Length == 0 ? "Write your reply" : q.Multi ? "Choose one or more, or write a reply" : "Choose one, or write a reply");
            previous.Enabled = page > 0;
            accept.Text = page+1 < questions.Length ? "Next" : limit == 0 ? "Finish sample" : "Send to Hermes";
            accept.Enabled = q.Answered;
            body.SuspendLayout();
            while (body.Controls.Count > 0) body.Controls[0].Dispose();
            body.AutoScrollPosition = Point.Empty;
            int width = body.Width - SystemInformation.VerticalScrollBarWidth - 5;
            int top = 0;
            var reply = new TextBox { Multiline=true, AcceptsReturn=true, MaxLength=3500, Text=q.Written,
                ScrollBars=ScrollBars.Vertical, ForeColor=ink, BackColor=Color.FromArgb(255,251,235),
                Font=new Font("Segoe UI",15*zoom,GraphicsUnit.Pixel) };
            var rows = new CheckBox[q.Choices.Length];
            for (int i=-1;i<q.Choices.Length;i++)
            {
                int j = i;
                string value = Plain(i<0 ? q.Title : q.Choices[i]);
                var font = new Font("Segoe UI",(i<0?17:15)*zoom,i<0?FontStyle.Bold:FontStyle.Regular,GraphicsUnit.Pixel);
                int height = TextRenderer.MeasureText(value,font,new Size(width-Scaled(42),Int32.MaxValue),
                    TextFormatFlags.WordBreak | TextFormatFlags.NoPrefix | TextFormatFlags.TextBoxControl).Height;
                Control row;
                if (i<0)
                    row = new Label { UseMnemonic=false, TextAlign=ContentAlignment.MiddleLeft };
                else
                {
                    var box = rows[j] = new CheckBox { UseMnemonic=false, Appearance=Appearance.Button,
                        FlatStyle=FlatStyle.Flat, TextAlign=ContentAlignment.MiddleLeft, AutoCheck=false };
                    box.FlatAppearance.BorderColor=wine;
                    box.FlatAppearance.CheckedBackColor=Color.FromArgb(181,230,202);
                    box.Click += delegate {
                        reply.Clear();
                        q.Mask = q.Multi ? q.Mask ^ (1<<j) : 1<<j;
                        for(int k=0;k<rows.Length;k++) rows[k].Checked = (q.Mask & (1<<k)) != 0;
                        accept.Enabled = q.Answered;
                    };
                    box.CheckedChanged += delegate {
                        box.Text = (box.Checked ? "✓   " : "○   ") + value;
                        box.AccessibleName = (box.Checked ? "Selected " : "") + value;
                    };
                    box.Checked = (q.Mask & (1<<j)) != 0;
                    row=box;
                }
                row.Font=font;
                row.ForeColor=ink;
                row.BackColor=i<0?cream:Color.FromArgb(255,251,235);
                row.Text = i<0 ? value : (rows[i].Checked ? "✓   " : "○   ") + value;
                row.Bounds=new Rectangle(0,top,width,Math.Max(Scaled(36),height+Scaled(15)));
                top += row.Height+Scaled(5);
                body.Controls.Add(row);
            }
            var hint = new Label { Text=q.Choices.Length>0?"Or type your own answer":"Your answer",ForeColor=wine,
                Font=pageNumber.Font, Bounds=new Rectangle(0,top,width,Scaled(23)) };
            body.Controls.Add(hint);
            reply.Bounds=new Rectangle(0,top+Scaled(23),width,Scaled(q.Choices.Length==0?110:55));
            reply.TextChanged += delegate {
                q.Written = reply.Text;
                if (reply.Text.Length > 0) {
                    q.Mask=0;
                    foreach(var box in rows) box.Checked=false;
                }
                accept.Enabled = q.Answered;
            };
            body.Controls.Add(reply);
            body.ResumeLayout(true);
            body.AutoScrollPosition = Point.Empty;
        }

        internal static int Ask()
        {
            using (var reader = new StreamReader(Console.OpenStandardInput(),Encoding.ASCII))
            {
                string nonce = reader.ReadLine();
                int timeout = int.Parse(reader.ReadLine()), count = int.Parse(reader.ReadLine());
                if (nonce.Length != 32 || count<1 || count>5 || timeout<2 || timeout>3600) return 2;
                var pages = new Question[count];
                for(int i=0;i<count;i++)
                {
                    string title = Decode(reader.ReadLine());
                    bool multi = reader.ReadLine()=="1";
                    int n = int.Parse(reader.ReadLine());
                    if (String.IsNullOrWhiteSpace(title) || n<0 || n>4) return 2;
                    var q = pages[i] = new Question { Title=title, Multi=multi, Choices=new string[n] };
                    for(int j=0;j<n;j++) q.Choices[j]=Decode(reader.ReadLine());
                }
                IntPtr opening = Opening();
                if (opening == IntPtr.Zero) return 2;
                var clock=System.Diagnostics.Stopwatch.StartNew();
                using(var desk=new Mutex(false,@"Local\Moonleaf_QuestionDesk"))
                {
                    try { if (!desk.WaitOne(TimeSpan.FromSeconds(timeout-1))) return 0; }
                    catch (AbandonedMutexException) {}
                    try
                    {
                        int left=timeout-(int)Math.Ceiling(clock.Elapsed.TotalSeconds);
                        if(left<1) return 0;
                        using(var flag=new EventWaitHandle(false,EventResetMode.ManualReset,QuestionFlag))
                        using(var card=new Letter(FindLibrary(),seconds:left,pages:pages))
                        {
                            flag.Set();
                            try { if (!ShowLive(card, opening)) return 2; }
                            finally { flag.Reset(); }
                            if(!card.Submitted || clock.Elapsed.TotalSeconds>=timeout) return 0;
                            using(var writer=new StreamWriter(Console.OpenStandardOutput(),Encoding.ASCII))
                            {
                                writer.WriteLine(nonce);
                                foreach(var q in pages) writer.WriteLine(q.Encode());
                            }
                        }
                    }
                    finally { desk.ReleaseMutex(); }
                }
            }
            return 0;
        }
        internal const string QuestionFlag = @"Local\Moonleaf_QuestionOpen";
    }
}
