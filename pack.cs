using System;
using System.IO;
using System.Drawing;
using System.Drawing.Imaging;
using Moonleaf;

class Pack
{
    static void Main()
    {
        var art = new Library();
        art.Draw(Mood.Idle, 12, 12);
        using (Bitmap src = art.Bitmap(1))
        using (var buf = new MemoryStream())
        using (var icon = new BinaryWriter(File.Create("src/Moonleaf.ico")))
        {
            // Display the portrait on a tiny teal medallion.
            using (var b = new Bitmap(72, 72))
            using (var g = Graphics.FromImage(b))
            {
                g.Clear(Color.Transparent);
                g.FillEllipse(Brushes.Goldenrod, 0, 0, 72, 72);
                g.SetClip(new Rectangle(2, 2, 68, 68));
                var circle = new System.Drawing.Drawing2D.GraphicsPath();
                circle.AddEllipse(2, 2, 68, 68);
                g.SetClip(circle);
                g.DrawImageUnscaled(src, -52 - Library.X, -35 - Library.Y);
                circle.Dispose();
                b.Save(buf, ImageFormat.Png);
            }

            icon.Write((short)0);
            icon.Write((short)1);
            icon.Write((short)1);
            icon.Write((byte)72);
            icon.Write((byte)72);
            icon.Write((short)0);
            icon.Write((short)1);
            icon.Write((short)32);
            icon.Write((int)buf.Length);
            icon.Write(22);
            icon.Write(buf.ToArray());
        }
    }
}
