using System;
using System.Drawing;
using System.Globalization;
using System.Runtime.InteropServices;
using System.Web.Script.Serialization;
using System.Windows.Forms;

namespace Moonleaf
{
    sealed partial class Ledger : Form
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

        static string Tokens(long? value) { return value.HasValue ? value.Value.ToString("N0") : "—"; }
        static string Count(string value) {
            long n;
            return Int64.TryParse(value, out n) ? Tokens(n) : "—";
        }

        internal static string[,] Read(string path)
        {
            if (path == null) return new string[,] {{"Offline", "Turn on Connect to Hermes"}};
            var missing = new string[,] {{"No usage yet", "Open a Hermes session"}};
            IntPtr db = IntPtr.Zero, stmt = IntPtr.Zero;
            try {
                const string query = @"SELECT model, actual_cost_usd, estimated_cost_usd, cache_read_tokens,
                   input_tokens, output_tokens, api_call_count, model_config
                   FROM sessions WHERE api_call_count > 0 AND hidden = 0 AND archived = 0
                   ORDER BY coalesce(last_activity_at, started_at) DESC LIMIT 1";
                if (sqlite3_open_v2(System.Text.Encoding.UTF8.GetBytes(path + "\0"), out db, 1, IntPtr.Zero) != 0 ||
                    sqlite3_prepare16_v2(db,query,-1,out stmt,IntPtr.Zero) != 0 || sqlite3_step(stmt) != 100)
                    return missing;
                Func<int,string> field = i => Marshal.PtrToStringUni(sqlite3_column_text16(stmt,i));
                var config = new Config();
                try { config = new JavaScriptSerializer().Deserialize<Config>(field(7) ?? "{}") ?? config; }
                catch (ArgumentException) { }
                catch (InvalidOperationException) { }
                decimal cost;
                bool known = Decimal.TryParse(field(1) ?? field(2), NumberStyles.Float, CultureInfo.InvariantCulture, out cost);
                return new string[,] {
                    {"Model",field(0) ?? "—"},
                    {known && field(1)==null ? "Est. API cost" : "API cost",known ? "$"+cost.ToString("F4",CultureInfo.InvariantCulture) : "Unknown"},
                    {"Prompt / limit",Tokens(config._usage_anchor == null ? null : config._usage_anchor.prompt_tokens)
                         + " / " + Tokens(config._context_route == null ? null : config._context_route.context_length)},
                    {"Cache reads",field(3)==null ? "—" : field(3)=="0" ? "No hits" : Count(field(3))+" tokens"},
                    {"Input / output",Count(field(4))+" / "+Count(field(5))},
                    {"API calls",field(6) ?? "—"}
                };
            } catch (DllNotFoundException) { return missing; }
              catch (EntryPointNotFoundException) { return missing; }
            finally {
                if (stmt != IntPtr.Zero) sqlite3_finalize(stmt);
                if (db != IntPtr.Zero) sqlite3_close(db);
            }
        }

        string[,] rows;
        readonly Color ink = Color.FromArgb(57,36,57);
        readonly Color cream = Color.FromArgb(255,239,206);
        readonly Color amber = Color.FromArgb(255,205,118);

        public Ledger(string path, Action library = null, Action chats = null)
        {
            Text = "Moonleaf Ledger";
            Font = new Font("Segoe UI", 16, GraphicsUnit.Pixel);
            ClientSize = new Size(552,418);
            MinimumSize = SizeFromClientSize(new Size(454,370));
            DoubleBuffered = ResizeRedraw = KeyPreview = true;
            StartPosition = FormStartPosition.CenterScreen;
            ShowInTaskbar = false;
            BackColor = ink;
            rows = Read(path);
            Action refresh = delegate { rows = Read(path); Invalidate(); };
            AddButton(this,"Refresh",22,refresh);
            if (chats != null) AddButton(this,"Chats",134,chats);
            if (library != null) AddButton(this,"Library",ClientSize.Width-126,delegate { Close(); library(); },true);
            Click += delegate { refresh(); };
            KeyDown += delegate(object sender, KeyEventArgs e) {
                if(e.KeyCode==Keys.Escape) Close();
                if(e.KeyCode==Keys.F5) refresh();
            };
        }

        internal static Button AddButton(Form form, string label, int x, Action click, bool right = false)
        {
            var button = new Button {
                Text = label, Bounds = new Rectangle(x, form.ClientSize.Height-54,104,34),
                Anchor = AnchorStyles.Bottom | (right ? AnchorStyles.Right : AnchorStyles.Left),
                FlatStyle = FlatStyle.Flat, BackColor = Color.FromArgb(75,47,70),
                ForeColor = Color.FromArgb(255,239,206), Cursor = Cursors.Hand
            };
            button.FlatAppearance.BorderColor = Color.FromArgb(207,144,98);
            button.Click += delegate { click(); };
            form.Controls.Add(button);
            return button;
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            var g = e.Graphics;
            int w=ClientSize.Width, h=ClientSize.Height;
            int pitch = (h-144)/6;
            int size = Math.Min(26,Math.Min(w/26,pitch/2));
            using (var dark = new SolidBrush(ink))
            using (var gold = new SolidBrush(amber))
            using (var paper = new SolidBrush(cream))
            using (var title = new Font("Segoe UI",23,FontStyle.Bold,GraphicsUnit.Pixel))
            using (var body = new Font("Segoe UI",size,GraphicsUnit.Pixel))
            using (var value = new Font("Segoe UI Semibold",size,GraphicsUnit.Pixel))
            {
                g.Clear(ink);
                g.FillRectangle(gold,6,6,w-12,h-12);
                g.FillRectangle(paper,9,9,w-18,h-18);
                g.FillRectangle(dark,9,9,w-18,63);
                string[] book = {"     g     ","    ggg    ","     g     "," rrr   rrr ","rgggr rgggr","rggggrggggr","rggggrggggr","rggggrggggr","rrrrr rrrrr","     r     "};
                for(int y=0;y<book.Length;y++)
                    for(int x=0;x<book[y].Length;x++)
                        if(book[y][x]!=' ') g.FillRectangle(book[y][x]=='g' ? gold : Brushes.Salmon,24+x*3,24+y*3,3,3);
                TextRenderer.DrawText(g,"Moonleaf Ledger",title,new Point(69,11),cream);
                TextRenderer.DrawText(g,"Latest session",Font,new Point(72,42),amber);
                var flags = TextFormatFlags.VerticalCenter | TextFormatFlags.EndEllipsis |
                            TextFormatFlags.SingleLine | TextFormatFlags.NoPrefix;
                int split = 26 + size*8;
                for(int i=0;i<rows.GetLength(0);i++) {
                    int y=76+i*pitch;
                    g.DrawLine(Pens.Tan,26,y+pitch,w-26,y+pitch);
                    TextRenderer.DrawText(g,rows[i,0],body,new Rectangle(22,y,split-24,pitch),ink,flags);
                    TextRenderer.DrawText(g,rows[i,1],value,new Rectangle(split,y,w-22-split,pitch),ink,flags|TextFormatFlags.Right);
                }
            }
        }
    }
}
