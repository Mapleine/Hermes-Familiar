using System;
using System.Drawing;
using System.Drawing.Imaging;
using Moonleaf;

class Render
{
    static void Main(string[] args)
    {
        Library art = new Library();
        System.IO.Directory.CreateDirectory("frames");
        for (int v = 0; v < 5; v++)
        {
            using (Bitmap chart = new Bitmap(4 * 448, 4 * 360))
            using (Graphics g = Graphics.FromImage(chart))
            {
                g.Clear(Color.FromArgb(30, 24, 47));
                foreach (Mood m in Enum.GetValues(typeof(Mood)))
                {
                    if (v >= Library.PoseCount(m))
                        continue;
                    int n = (int)m;
                    art.Playing = true;
                    art.Theme = (m == Mood.Idle ? 1 : m == Mood.Writing ? 0 : m == Mood.Composing ? 2 : m == Mood.Pet ? 3 : m == Mood.Reading ? 5 : 4);
                    art.Station = v % Radio.Channels.Length;
                    art.Variant = v;
                    art.TimeMode = (n + v) % 4 + 1;
                    art.WeatherMode = 1 + (n * 3 + v) % 7;
                    if (m == Mood.Thinking && v == 0)
                    {
                        art.TimeMode = 4;
                        art.WeatherMode = 3;
                    }

                    art.Draw(m, 6, 16);
                    using (Bitmap bmp = art.Bitmap(2))
                        g.DrawImageUnscaled(bmp, n % 4 * 448, n / 4 * 360);
                    if (args.Length > 0)
                        for (int i = 0; i < (m == Mood.Idle ? 40 : m == Mood.Thinking ? 36 : m == Mood.Resting ? 80 : 24); i++)
                        {
                            art.PreviewClock = new DateTime(2026, 12, 13, 0, 0, 0).AddSeconds(m == Mood.Writing ? 1 + i * .4 : 30);
                            art.Draw(m, i, 83 + i);
                            using (Bitmap bmp = art.Bitmap(2))
                                bmp.Save("frames/" + m + "-" + v + "-" + i + ".png", ImageFormat.Png);
                        }
                }

                chart.Save("sheet" + v + ".png", ImageFormat.Png);
            }
        }
    }
}
