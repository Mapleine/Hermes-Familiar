using System;
using System.Drawing;
using System.Globalization;
using System.Runtime.InteropServices;
using System.Web.Script.Serialization;
using System.Windows.Forms;

namespace Moonleaf
{
    // Both panels use the painted header as their native drag surface.
    abstract class MoonleafPanel : Form
    {
        protected readonly Color ink = Color.FromArgb(53,34,52), cream = Color.FromArgb(252,239,205);
        protected readonly Button close, minimize;
        protected int headerHeight;

        protected MoonleafPanel()
        {
            AutoScaleMode = AutoScaleMode.None;
            FormBorderStyle = FormBorderStyle.None;
            StartPosition = FormStartPosition.CenterScreen;
            DoubleBuffered = ResizeRedraw = true;
            BackColor = ink;
            ForeColor = cream;
            close = AddButton("×", Close);
            close.AccessibleName = "Close";
            minimize = AddButton("−", delegate { WindowState = FormWindowState.Minimized; });
            minimize.AccessibleName = "Minimize";
        }

        protected void SizeToScreen(int w, int h, int minW, int minH)
        {
            var area = Screen.FromPoint(Cursor.Position).WorkingArea;
            MinimumSize = new Size(minW, minH);
            float scale = Math.Min(1.6f, Math.Min((area.Width-20f)/w, (area.Height-20f)/h));
            using (var g = CreateGraphics()) scale = Math.Min(scale, g.DpiX/96f);
            ClientSize = new Size((int)(w*scale), (int)(h*scale));
        }

        protected Button AddButton(string label, Action click)
        {
            var button = new Button {
                Text=label, FlatStyle=FlatStyle.Flat, BackColor=Color.FromArgb(75,47,70),
                ForeColor=cream, Cursor=Cursors.Hand, UseMnemonic=false
            };
            button.FlatAppearance.BorderColor=Color.FromArgb(174,124,102);
            button.Click += delegate { click(); };
            Controls.Add(button);
            return button;
        }

        [DllImport("user32.dll")]
        static extern bool ReleaseCapture();
        [DllImport("user32.dll")]
        static extern IntPtr SendMessage(IntPtr window, int message, IntPtr w, IntPtr l);
        protected void DragFrom(Control control)
        {
            control.MouseDown += delegate(object sender, MouseEventArgs e) {
                if (e.Button != MouseButtons.Left) return;
                ReleaseCapture();
                SendMessage(Handle, 0xA1, new IntPtr(2), IntPtr.Zero);
            };
        }

        protected override void WndProc(ref Message m)
        {
            base.WndProc(ref m);
            if (m.Msg != 0x84 || m.Result.ToInt32() != 1) return; // WM_NCHITTEST
            var p = PointToClient(new Point(unchecked((int)m.LParam.ToInt64())));
            bool left=p.X<7, right=p.X>=Width-7;
            int hit = p.Y<7 ? (left?13:right?14:12) : p.Y>=Height-7 ? (left?16:right?17:15) :
                      left?10:right?11:p.Y<headerHeight?2:1;
            m.Result=new IntPtr(hit);
        }
    }

    sealed partial class Ledger : MoonleafPanel
    {
        const string Sqlite = "winsqlite3.dll";
        [DllImport(Sqlite, CallingConvention=CallingConvention.Cdecl)]
        static extern int sqlite3_open_v2(byte[] path, out IntPtr db, int flags, IntPtr vfs);
        [DllImport(Sqlite, CallingConvention=CallingConvention.Cdecl, CharSet=CharSet.Unicode)]
        static extern int sqlite3_prepare16_v2(IntPtr db, string sql, int len, out IntPtr stmt, IntPtr tail);
        [DllImport(Sqlite, CallingConvention=CallingConvention.Cdecl)]
        static extern int sqlite3_step(IntPtr stmt);
        [DllImport(Sqlite, CallingConvention=CallingConvention.Cdecl)]
        static extern IntPtr sqlite3_column_text16(IntPtr stmt, int column);
        [DllImport(Sqlite, CallingConvention=CallingConvention.Cdecl)]
        static extern int sqlite3_finalize(IntPtr stmt);
        [DllImport(Sqlite, CallingConvention=CallingConvention.Cdecl)]
        static extern int sqlite3_close(IntPtr db);

        public class UsageAnchor { public long? prompt_tokens { get; set; } }
        public class Route { public long? context_length { get; set; } }
        public class Config {
            public UsageAnchor _usage_anchor { get; set; }
            public Route _context_route { get; set; }
        }

        internal sealed class Usage
        {
            public string Model, Updated, Notice;
            public long? Prompt, Limit, Input, Output, Cache, Compactions;
            public double? Capacity { get { return Limit>0 && Prompt.HasValue ? (double?)Prompt.Value/Limit.Value : null; } }
            public double? Hits { get { return Cache.HasValue && Input.HasValue && (Cache>0 || Input>0) ?
                Cache.Value/((double)Cache.Value+Input.Value) : (double?)null; } }
        }

        internal static string Tokens(long? n)
        {
            if (!n.HasValue) return "—";
            double v=n.Value;
            return v>=1e9 ? (v/1e9).ToString("0.##")+"B" : v>=1e6 ? (v/1e6).ToString("0.##")+"M" :
                   v>=1000 ? (v/1000).ToString("0.#")+"K" : n.ToString();
        }

        internal static Usage Read(string path)
        {
            if (path == null) return new Usage { Notice="Turn on Connect to Hermes" };
            var missing = new Usage { Notice="No usage yet. Open a Hermes session." };
            IntPtr db=IntPtr.Zero, stmt=IntPtr.Zero;
            try {
                if (sqlite3_open_v2(System.Text.Encoding.UTF8.GetBytes(path+"\0"), out db, 1, IntPtr.Zero)!=0) return missing;
                const string query=@"SELECT model, cache_read_tokens, input_tokens, output_tokens, model_config,
                    coalesce(last_activity_at,started_at), {0}
                    FROM sessions WHERE hidden=0 AND archived=0 AND (input_tokens>0 OR cache_read_tokens>0 OR output_tokens>0)
                    ORDER BY coalesce(last_activity_at,started_at) DESC LIMIT 1";
                const string summaries="(SELECT count(*) FROM messages WHERE session_id=sessions.id AND _compressed_summary=1)";
                if (sqlite3_prepare16_v2(db,String.Format(query,summaries),-1,out stmt,IntPtr.Zero)!=0 &&
                    sqlite3_prepare16_v2(db,String.Format(query,"NULL"),-1,out stmt,IntPtr.Zero)!=0) return missing;
                if (sqlite3_step(stmt)!=100) return missing;
                Func<int,string> field=i=>Marshal.PtrToStringUni(sqlite3_column_text16(stmt,i));
                Func<int,long?> count=i=> { long n; return long.TryParse(field(i),out n) && n>=0 ? (long?)n : null; };
                var usage=new Usage {Model=field(0),Cache=count(1),Input=count(2),Output=count(3),Compactions=count(6)};
                double seconds;
                if (Double.TryParse(field(5), NumberStyles.Float, CultureInfo.InvariantCulture, out seconds) &&
                    seconds>=0 && seconds<253402214400)
                    usage.Updated=new DateTime(1970,1,1,0,0,0,DateTimeKind.Utc).AddSeconds(seconds).ToLocalTime().ToString("MMM d, yyyy  HH:mm");
                try {
                    var config=new JavaScriptSerializer().Deserialize<Config>(field(4)??"{}");
                    if (config!=null && config._usage_anchor!=null && config._usage_anchor.prompt_tokens>=0)
                        usage.Prompt=config._usage_anchor.prompt_tokens;
                    if (config!=null && config._context_route!=null && config._context_route.context_length>0)
                        usage.Limit=config._context_route.context_length;
                } catch (ArgumentException) { }
                  catch (FormatException) { }
                  catch (OverflowException) { }
                  catch (InvalidOperationException) { }
                return usage;
            } catch (DllNotFoundException) { return missing; }
              catch (EntryPointNotFoundException) { return missing; }
            finally {
                if (stmt!=IntPtr.Zero) sqlite3_finalize(stmt);
                if (db!=IntPtr.Zero) sqlite3_close(db);
            }
        }

        Usage data;
        readonly Button[] actions;
        static string Percent(double? ratio) { return ratio.HasValue ? (100*ratio.Value).ToString("0.#")+"%" : "—"; }

        public Ledger(string path, Action library=null, Action chats=null)
        {
            Text="Moonleaf Ledger";
            KeyPreview=true;
            ShowInTaskbar=false;
            minimize.Visible=false;
            SizeToScreen(696,602,468,446);
            Action refresh=delegate { data=Read(path); Invalidate(); };
            var buttons=new System.Collections.Generic.List<Button>();
            buttons.Add(AddButton("Refresh",refresh));
            if (chats!=null) buttons.Add(AddButton("Chats",chats));
            if (library!=null) buttons.Add(AddButton("Library",delegate { Close(); library(); }));
            actions=buttons.ToArray();
            Click+=delegate { refresh(); };
            KeyDown+=delegate(object sender,KeyEventArgs e) {
                if(e.KeyCode==Keys.Escape) Close();
                if(e.KeyCode==Keys.F5) refresh();
            };
            Resize+=delegate { if(WindowState!=FormWindowState.Minimized) Fit(); };
            refresh();
            Fit();
        }

        float z;
        Font panelFont;
        protected override void Dispose(bool disposing)
        {
            base.Dispose(disposing);
            if (disposing && panelFont!=null) panelFont.Dispose();
        }
        void Fit()
        {
            z=Math.Max(.74f,Math.Min(1.8f,Math.Min(Width/620f,Height/602f)));
            headerHeight=(int)(86*z);
            int inset=(int)(20*z), gap=(int)(9*z), h=(int)(44*z);
            int width=(Width-2*inset+gap)/actions.Length;
            close.SetBounds(Width-inset-h,headerHeight/2-h/2,h,h);
            for(int i=0;i<actions.Length;i++)
                actions[i].SetBounds(inset+i*width,Height-inset-h,width-gap,h);
            var old=panelFont;
            Font=panelFont=new Font("Segoe UI",19*z,GraphicsUnit.Pixel);
            if (old!=null) old.Dispose();
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            var g=e.Graphics;
            int w=Width, h=Height, pad=(int)(20*z), top=headerHeight;
            using (var header=new SolidBrush(ink))
            using (var border=new Pen(Color.FromArgb(181,133,93),3))
            using (var line=new Pen(Color.FromArgb(210,181,145)))
            using (var track=new SolidBrush(Color.FromArgb(225,207,170)))
            using (var fill=new SolidBrush(Color.FromArgb(137,91,127)))
            using (var title=new Font("Segoe UI",26*z,FontStyle.Bold,GraphicsUnit.Pixel))
            using (var body=new Font("Segoe UI",21*z,GraphicsUnit.Pixel))
            using (var value=new Font("Segoe UI Semibold",22*z,GraphicsUnit.Pixel))
            using (var small=new Font("Segoe UI",18*z,GraphicsUnit.Pixel))
            {
                var secondary=Color.FromArgb(97,70,61);
                g.Clear(cream);
                g.DrawRectangle(border,1,1,w-3,h-3);
                g.FillRectangle(header,5,5,w-10,top-5);
                var flags=TextFormatFlags.VerticalCenter|TextFormatFlags.SingleLine|TextFormatFlags.EndEllipsis|TextFormatFlags.NoPrefix;
                Action<string,Font,Color,int,int,int,int,bool> label=(text,font,color,x,y,width,height,right)=>
                    TextRenderer.DrawText(g,text,font,new Rectangle(x,y,width,height),color,flags|(right?TextFormatFlags.Right:0));
                string model=data.Model=="deepseek-v4.1-flash" ? "DeepSeek V4.1 Flash" : data.Model;
                label("✦  Moonleaf Ledger",title,cream,pad,7,close.Left-pad-6,top/2,false);
                label("Latest session"+(String.IsNullOrWhiteSpace(model)?"":"  ·  "+model),small,Color.FromArgb(255,219,164),
                      pad,top/2,close.Left-pad-6,top/2-4,false);
                if (data.Notice!=null) {
                    label(data.Notice,body,ink,pad,top,w-2*pad,h-top-(int)(80*z),false);
                    AccessibleDescription=data.Notice;
                    return;
                }
                int row=(actions[0].Top-top-(int)(51*z))/6;
                int bar=(int)(16*z);
                label("Context capacity",body,ink,pad,top,w/2,row,false);
                label(Percent(data.Capacity),value,ink,w/2,top,w/2-pad,row,true);
                int inset=w/6;
                g.FillRectangle(track,inset,top+row-bar/2,w-2*inset,bar);
                if (data.Capacity.HasValue) g.FillRectangle(fill,inset,top+row-bar/2,(int)((w-2*inset)*Math.Min(1,data.Capacity.Value)),bar);
                string used=Tokens(data.Prompt)+" / "+Tokens(data.Limit)+" tokens";
                string remaining=data.Capacity.HasValue ? Tokens(Math.Max(0,data.Limit.Value-data.Prompt.Value))+" remaining" : "Usage unavailable";
                label(used,small,secondary,pad,top+row+bar/2,w/2-pad,row-bar/2,false);
                label(remaining,small,secondary,w/2,top+row+bar/2,w/2-pad,row-bar/2,true);
                string[] names={"Cache hit rate","Context compactions","Uncached input","Output generated"};
                string[] values={Percent(data.Hits), Tokens(data.Compactions), Tokens(data.Input), Tokens(data.Output)};
                string description=model+", "+used+", "+remaining;
                for(int i=0;i<4;i++) {
                    int y=top+(i+2)*row;
                    g.DrawLine(line,pad,y,w-pad,y);
                    label(names[i],body,ink,pad,y,w*2/3-pad,row,false);
                    label(values[i],value,ink,w*2/3,y,w/3-pad,row,true);
                    description+=", "+names[i]+" "+values[i];
                }
                AccessibleDescription=description;
                g.DrawLine(line,pad,top+6*row,w-pad,top+6*row);
                label("Last updated  ·  "+(data.Updated??"—"),small,secondary,pad,top+6*row,w-pad*2,actions[0].Top-top-6*row,false);
            }
        }
    }
}
