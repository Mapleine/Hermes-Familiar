using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using System.Web.Script.Serialization;
using System.Runtime.InteropServices;
using System.Windows.Forms;

namespace Moonleaf
{
    sealed partial class Ledger
    {
        [DllImport(Sqlite, CallingConvention=CallingConvention.Cdecl, CharSet=CharSet.Unicode)]
        static extern int sqlite3_bind_text16(IntPtr stmt, int index, string text, int length, IntPtr destructor);

        internal sealed class Chat
        {
            internal string Id, Label;
            public override string ToString() { return Label; }
        }

        // A title is only a label. Bind the exact ID and check visibility again
        // on every refresh, including when a conversation was just archived.
        internal static List<Chat> Chats(string path, string id, bool generation = false, string pin = null)
        {
            var rows = new List<Chat>();
            if (path == null) return rows;
            const string list = @"SELECT id,substr(coalesce(nullif(title,''),nullif(display_name,''),model,'Untitled'),1,100),
                    source, coalesce(last_activity_at,started_at)
                FROM sessions WHERE hidden=0 AND archived=0 AND parent_session_id IS NULL
                  AND source IN ('gui','desktop','local','tui','cli')
                ORDER BY (id=?1) DESC, coalesce(last_activity_at,started_at) DESC LIMIT 40";
            const string reply = @"SELECT substr(m.content,1,16000) FROM messages m
                JOIN sessions s ON m.session_id=s.id
                WHERE s.id=?1 AND s.hidden=0 AND s.archived=0 AND s.parent_session_id IS NULL
                  AND s.source IN ('gui','desktop','local','tui','cli') AND m.role='assistant'
                  AND m.active=1 AND m._compressed_summary=0 AND m.compacted=0
                  AND (m.tool_calls IS NULL OR m.tool_calls IN ('','[]','null'))
                  AND length(trim(m.content))>0 ORDER BY m.id DESC LIMIT 1";
            string sql = id == null ? list : generation ? "SELECT runtime_generation FROM sessions WHERE id=?1 AND hidden=0 AND archived=0" : reply;
            string keyParam = id ?? pin;
            IntPtr db = IntPtr.Zero, stmt = IntPtr.Zero;
            try
            {
                if (sqlite3_open_v2(System.Text.Encoding.UTF8.GetBytes(path + "\0"), out db, 1, IntPtr.Zero) != 0 ||
                    sqlite3_prepare16_v2(db,sql,-1,out stmt,IntPtr.Zero) != 0) return rows;
                if (keyParam != null && sqlite3_bind_text16(stmt,1,keyParam,keyParam.Length*2,new IntPtr(-1)) != 0) return rows;
                Func<int,string> field = i => Marshal.PtrToStringUni(sqlite3_column_text16(stmt,i)) ?? "";
                while (sqlite3_step(stmt) == 100)
                {
                    if (id != null) rows.Add(new Chat { Id=id, Label=field(0) });
                    else
                    {
                        string key=field(0);
                        if (key.Length == 0 || key.Length > 512) continue;
                        string suffix=key.Substring(Math.Max(0,key.Length-6));
                        double seconds;
                        string date = "";
                        if (Double.TryParse(field(3),System.Globalization.NumberStyles.Float,
                            System.Globalization.CultureInfo.InvariantCulture,out seconds) && seconds>=0 && seconds<253402214400)
                            date = new DateTime(1970,1,1,0,0,0,DateTimeKind.Utc).AddSeconds(seconds).ToLocalTime().ToString("MMM d HH:mm")+"  ·  ";
                        rows.Add(new Chat { Id=key, Label=date+field(2)+"  ·  "+suffix+"  ·  "+field(1).Replace('\n',' ') });
                    }
                }
            }
            catch (DllNotFoundException) { }
            catch (EntryPointNotFoundException) { }
            finally
            {
                if (stmt != IntPtr.Zero) sqlite3_finalize(stmt);
                if (db != IntPtr.Zero) sqlite3_close(db);
            }
            return rows;
        }
    }

    sealed class ChatWindow : MoonleafPanel
    {
        readonly ComboBox picker = new ComboBox { DropDownStyle=ComboBoxStyle.DropDownList };
        readonly TextBox message = new TextBox { Multiline=true, ReadOnly=true, ScrollBars=ScrollBars.Vertical };
        readonly TextBox draft = new TextBox { Multiline=true, AcceptsReturn=true, ScrollBars=ScrollBars.Vertical };
        readonly PictureBox portrait = new PictureBox { SizeMode=PictureBoxSizeMode.StretchImage };
        readonly Label heading = new Label { Text="Moonleaf Messenger", AutoSize=false };
        readonly Label status = new Label { AutoEllipsis=true };
        readonly Label file = new Label { AutoEllipsis=true };
        readonly CheckBox pin = new CheckBox { Text="Pin chat" };
        readonly CheckBox top = new CheckBox { Text="Always on top" };
        readonly Timer timer = new Timer { Interval=4000 };
        readonly Button attach, send, steer, refresh, open, room;
        readonly string path, prefs;
        string attachment, pinned, generation;
        bool loading, pending;
        Font body, title, actions;
        const int W=620, H=470;
        Ledger.Chat Selected { get { return picker.SelectedItem as Ledger.Chat; } }

        internal ChatWindow(string database, Action library)
        {
            path=database;
            Text="Moonleaf  ·  Messenger";
            AutoScaleMode=AutoScaleMode.None;
            StartPosition=FormStartPosition.CenterScreen;
            SizeToScreen(806,611,558,423);
            DragFrom(portrait);
            DragFrom(heading);
            MaximizeBox=false;
            BackColor=Color.FromArgb(57,36,57);
            ForeColor=Color.FromArgb(255,239,206);
            status.ForeColor=file.ForeColor=Color.FromArgb(255,205,118);
            message.BackColor=Color.FromArgb(255,245,220);
            message.ForeColor=draft.ForeColor=BackColor;
            picker.DropDownWidth=Math.Min(860,Screen.PrimaryScreen.WorkingArea.Width);
            draft.AccessibleName="Message to Hermes";
            message.AccessibleName="Latest saved reply";
            var art=new Library { TimeMode=4, WeatherMode=Library.Clear };
            art.Draw(Mood.Hello,5,5);
            using(var roomImage=art.Bitmap(3))
                portrait.Image=roomImage.Clone(new Rectangle(72*3,62*3,80*3,74*3),roomImage.PixelFormat);
            Controls.AddRange(new Control[]{portrait,heading,status,picker,message,draft,file,pin,top});
            refresh=AddButton("Refresh",delegate { if(picker.Enabled) Reload(); else ReadReply(); });
            open=AddButton("Open Hermes",OpenHermes);
            room=AddButton("Library",library);
            attach=AddButton("Attach",ChooseFile);
            send=AddButton("Send",delegate { Deliver(false); });
            steer=AddButton("Steer",delegate { Deliver(true); });
            send.BackColor=Color.FromArgb(34,101,94);
            foreach(Control c in Controls) c.Anchor=AnchorStyles.Top|AnchorStyles.Left;
            prefs=Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),"MoonleafMini","messenger.txt");
            try {
                string[] settings=File.ReadAllLines(prefs);
                if(settings.Length==3 && settings[0]==path) {
                    pinned=settings[1];
                    top.Checked=settings[2]=="True";
                    TopMost=top.Checked;
                }
            } catch(IOException) {} catch(UnauthorizedAccessException) {}
            top.CheckedChanged+=delegate { TopMost=top.Checked; Save(); };
            pin.CheckedChanged+=delegate {
                if(loading) return;
                pinned=pin.Checked && Selected!=null ? Selected.Id : null;
                Save();
            };
            picker.SelectedIndexChanged+=delegate { if(!loading) SelectChat(); };
            timer.Tick+=delegate {
                if(!pending && !picker.DroppedDown && WindowState!=FormWindowState.Minimized) ReadReply();
            };
            draft.TextChanged+=delegate { EnableActions(); };
            draft.KeyDown+=delegate(object sender,KeyEventArgs e){
                if(e.Control && e.KeyCode==Keys.Enter) { e.SuppressKeyPress=true; send.PerformClick(); }
            };
            Shown+=delegate { if(Selected!=null) draft.Focus(); else picker.Focus(); };
            FormClosed+=delegate { timer.Dispose(); };
            Resize+=delegate { if(WindowState!=FormWindowState.Minimized) FitControls(); };
            FitControls();
            Reload();
            timer.Start();
        }

        void Save()
        {
            try {
                Directory.CreateDirectory(Path.GetDirectoryName(prefs));
                File.WriteAllLines(prefs,new[]{path,pinned??"",top.Checked.ToString()});
            } catch(IOException) { status.Text="Could not save preferences"; }
              catch(UnauthorizedAccessException) { status.Text="Could not save preferences"; }
        }

        // Keep the opposite corner fixed while scaling the entire writing surface.
        [StructLayout(LayoutKind.Sequential)]
        struct Edges { public int left,top,right,bottom; }
        protected override void WndProc(ref Message m)
        {
            const int sizing=0x214;
            if(m.Msg==sizing) {
                int edge=m.WParam.ToInt32();
                var r=(Edges)Marshal.PtrToStructure(m.LParam,typeof(Edges));
                int dx=Width-ClientSize.Width, dy=Height-ClientSize.Height;
                double scale=edge==3 || edge==6 ? (r.bottom-r.top-dy)/(double)H : (r.right-r.left-dx)/(double)W;
                scale=Math.Max(.9,scale);
                int w=(int)Math.Round(W*scale)+dx,h=(int)Math.Round(H*scale)+dy;
                if(edge==1 || edge==4 || edge==7) r.left=r.right-w; else r.right=r.left+w;
                if(edge>=3 && edge<=5) r.top=r.bottom-h; else r.bottom=r.top+h;
                Marshal.StructureToPtr(r,m.LParam,false);
                m.Result=new IntPtr(1);
                return;
            }
            base.WndProc(ref m);
        }

        void FitControls()
        {
            float z=Math.Max(.9f,Math.Min(ClientSize.Width/(float)W,ClientSize.Height/(float)H));
            var old=body; var oldTitle=title; var oldActions=actions;
            body=new Font("Segoe UI",17*z,GraphicsUnit.Pixel);
            title=new Font("Segoe UI",22*z,FontStyle.Bold,GraphicsUnit.Pixel);
            Font=body;
            heading.Font=title;
            actions=new Font("Segoe UI",16*z,GraphicsUnit.Pixel);
            foreach(Control c in Controls) if(c is Button) c.Font=actions;
            if(oldActions!=null) oldActions.Dispose();
            if(old!=null) old.Dispose();
            if(oldTitle!=null) oldTitle.Dispose();
            Action<Control,int,int,int,int> box=(c,x,y,w,h)=>c.SetBounds((int)(x*z),(int)(y*z),(int)(w*z),(int)(h*z));
            headerHeight=(int)(58*z);
            box(portrait,18,8,45,42); box(heading,71,11,260,34); box(top,332,12,185,32);
            box(minimize,520,10,36,34); box(close,564,10,36,34);
            box(picker,20,61,465,32); box(pin,500,59,105,32);
            box(status,20,95,580,26); box(message,20,124,580,140);
            box(file,20,271,580,26); box(draft,20,300,580,88);
            box(attach,20,406,88,42); box(refresh,115,406,84,42); box(room,206,406,82,42);
            box(open,295,406,132,42); box(steer,435,406,78,42); box(send,520,406,80,42);
        }

        protected override void Dispose(bool disposing)
        {
            if(disposing && portrait.Image!=null) { portrait.Image.Dispose(); portrait.Image=null; }
            base.Dispose(disposing);
            if(disposing) {
                timer.Dispose();
                if(body!=null) body.Dispose();
                if(actions!=null) actions.Dispose();
                if(title!=null) title.Dispose();
            }
        }

        void Reload()
        {
            string id=Selected==null ? pinned : Selected.Id;
            loading=true;
            picker.Items.Clear();
            picker.Items.Add("Choose a conversation…");
            int index=0;
            foreach(var chat in Ledger.Chats(path,null,false,id)) {
                int i=picker.Items.Add(chat);
                if(chat.Id==id) index=i;
            }
            picker.SelectedIndex=index;
            loading=false;
            SelectChat();
        }

        void SelectChat()
        {
            loading=true;
            pin.Checked=Selected!=null && pinned==Selected.Id;
            loading=false;
            generation=null;
            status.Text=Selected==null ? "Choose a chat to read its latest reply" : "Latest saved reply";
            ReadReply();
            EnableActions();
        }

        void ReadReply()
        {
            var rows=Selected==null ? new List<Ledger.Chat>() : Ledger.Chats(path,Selected.Id);
            string text=rows.Count==0 ? "" : rows[0].Label.Replace("\r\n","\n").Replace("\n","\r\n");
            if(message.Text!=text) message.Text=text;
        }

        void EnableActions()
        {
            bool writing=draft.TextLength!=0 || attachment!=null;
            picker.Enabled=!pending && !writing;
            refresh.Enabled=!pending;
            draft.Enabled=pin.Enabled=attach.Enabled=!pending && Selected!=null;
            send.Enabled=steer.Enabled=draft.Enabled;
            if(!writing) generation=null;
            else if(generation==null && Selected!=null) {
                var row=Ledger.Chats(path,Selected.Id,true).FirstOrDefault();
                if(row!=null) generation=row.Label;
            }
            attach.Text=attachment==null ? "Attach" : "Remove";
            file.Text=attachment==null ? "Message  ·  Ctrl+Enter to send" : attachment;
        }

        void ChooseFile()
        {
            if(attachment!=null) attachment=null;
            else using(var dialog=new OpenFileDialog { RestoreDirectory=true, CheckFileExists=true }) {
                if(dialog.ShowDialog(this)==DialogResult.OK) attachment=dialog.FileName;
            }
            EnableActions();
        }

        async void Deliver(bool steering)
        {
            if(pending || Selected==null) return;
            if(String.IsNullOrWhiteSpace(draft.Text) && attachment==null) {
                status.Text="Write a message or attach a file first.";
                draft.Focus();
                return;
            }
            var row=Ledger.Chats(path,Selected.Id,true).FirstOrDefault();
            if(row==null || String.IsNullOrEmpty(row.Label)) {status.Text="Session unavailable. Check Canary.";return;}
            if(row.Label!=generation) {
                generation=row.Label;
                status.Text="Turn changed. Check the reply and press again to confirm.";
                ReadReply();
                return;
            }
            if(attachment!=null && !File.Exists(attachment)) {status.Text="File unavailable. Remove or reattach it.";return;}
            string packet=new JavaScriptSerializer().Serialize(new {id=Selected.Id, generation=generation,
                action=steering?"steer":"send", text=draft.Text, file=attachment});
            pending=true;
            EnableActions();
            status.Text="Checking the selected turn…";
            string result=await Task.Run(()=>Dispatch(path,packet));
            if(IsDisposed) return;
            pending=false;
            switch(result) {
                case "sent": case "queued": case "accepted": case "steered":
                    attachment=null;
                    draft.Clear();
                    status.Text=result=="steered" ? "Guidance queued for this turn" : result=="queued" ? "Message queued" : "Message accepted";
                    break;
                case "idle": status.Text="Nothing running. Use Send for a new turn."; break;
                case "busy": status.Text="Hermes is working. Use Steer to guide this turn."; break;
                case "offline": status.Text="Open Canary to connect to the local gateway."; break;
                case "changed": status.Text="Session changed. Check Hermes before trying again."; break;
                default: status.Text="Delivery unconfirmed. Check Hermes before retrying."; break;
            }
            EnableActions();
            ReadReply();
        }

        internal static string Dispatch(string db, string packet)
        {
            try {
                string local=Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData);
                string installs=Path.Combine(local,"hermes","installs");
                var runtime=Directory.GetDirectories(installs).Where(d=>Directory.Exists(Path.Combine(d,"environments"))).SelectMany(d=>Directory.GetDirectories(Path.Combine(d,"environments")))
                    .Where(d=>File.Exists(Path.Combine(d,"workspace","hermes_cli","gateway_client.py")))
                    .OrderByDescending(d=>File.GetLastWriteTimeUtc(Path.Combine(d,"workspace","agent","conversation_loop.py")))
                    .Select(d=>Path.Combine(d,"venv","Scripts","python.exe")).FirstOrDefault(File.Exists);
                string script=Path.Combine(AppDomain.CurrentDomain.BaseDirectory,"optional","Messenger.py");
                if(runtime==null || !File.Exists(script)) return "offline";
                var options=new ProcessStartInfo(runtime,"-I -B \""+script+"\"") {
                    UseShellExecute=false, CreateNoWindow=true, RedirectStandardInput=true,
                    RedirectStandardOutput=true, RedirectStandardError=true
                };
                options.EnvironmentVariables["HERMES_HOME"]=Path.GetDirectoryName(db);
                using(var process=Process.Start(options)) {
                    process.BeginErrorReadLine();
                    var output=process.StandardOutput.ReadToEndAsync();
                    byte[] input=System.Text.Encoding.UTF8.GetBytes(packet);
                    process.StandardInput.BaseStream.Write(input,0,input.Length);
                    process.StandardInput.Close();
                    if(!process.WaitForExit(35000)) {process.Kill();return "unknown";}
                    return output.Result.Trim();
                }
            } catch(Exception) { return "unknown"; }
        }
        internal static void OpenHermes()
        {
            // Activate Canary by its registered application ID. No log, title,
            // session identifier or message is ever passed to the shell.
            try {
                Process.Start(Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.Windows),"explorer.exe"),
                    @"shell:AppsFolder\NousResearch.HermesBundledCanary_e60prshbsznhj!HermesBundledCanary");
            }
            catch (System.ComponentModel.Win32Exception) {
                MessageBox.Show("Could not open Hermes Agent Canary.", "Moonleaf");
            }
        }

    }
}
