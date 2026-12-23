using System;
using System.Drawing;
using System.Globalization;
using System.Runtime.InteropServices;
using System.Web.Script.Serialization;
using System.Windows.Forms;

namespace Moonleaf
{
    sealed class Ledger : Form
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
        public Ledger(string path)
        {
            Text = "Moonleaf Ledger";
            ClientSize = new Size(384,296);
            DoubleBuffered = true;
            StartPosition = FormStartPosition.CenterParent;
            FormBorderStyle = FormBorderStyle.FixedToolWindow;
            ShowInTaskbar = false;
            Cursor = Cursors.Hand;
            rows = Read(path);
            Click += delegate { rows = Read(path); Invalidate(); };
            KeyDown += delegate(object sender, KeyEventArgs e) { if(e.KeyCode==Keys.Escape) Close(); };
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            var g = e.Graphics;
            var ink = Color.FromArgb(57,36,57);
            using (var dark = new SolidBrush(ink))
            using (var gold = new SolidBrush(Color.FromArgb(255,205,118)))
            using (var paper = new SolidBrush(Color.FromArgb(255,239,206)))
            using (var title = new Font("Consolas",18,FontStyle.Bold,GraphicsUnit.Pixel))
            using (var body = new Font("Consolas",14,GraphicsUnit.Pixel))
            {
                g.Clear(ink);
                g.FillRectangle(gold,6,6,372,284);
                g.FillRectangle(paper,9,9,366,278);
                g.FillRectangle(dark,9,9,366,58);
                string[] book = {"     g     ","    ggg    ","     g     "," rrr   rrr ","rgggr rgggr","rggggrggggr","rggggrggggr","rggggrggggr","rrrrr rrrrr","     r     "};
                for(int y=0;y<book.Length;y++)
                    for(int x=0;x<book[y].Length;x++)
                        if(book[y][x]!=' ') g.FillRectangle(book[y][x]=='g' ? gold : Brushes.Salmon,24+x*3,22+y*3,3,3);
                g.DrawString("Moonleaf Ledger",title,paper,70,15);
                g.DrawString("Latest session  •  click to refresh",body,gold,70,39);
                for(int i=0;i<rows.GetLength(0);i++) {
                    int y=81+i*34;
                    g.DrawLine(Pens.Tan,23,y+24,361,y+24);
                    TextRenderer.DrawText(g,rows[i,0],body, new Rectangle(20,y,122,22),ink,TextFormatFlags.NoPrefix);
                    TextRenderer.DrawText(g,rows[i,1],body,new Rectangle(142,y,222,22),ink,
                        TextFormatFlags.Right|TextFormatFlags.EndEllipsis|TextFormatFlags.SingleLine|TextFormatFlags.NoPrefix);
                }
            }
        }
    }
}
