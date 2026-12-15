using System;
using System.Drawing;
using System.Drawing.Imaging;
using System.IO;
using Moonleaf;
class StudioPreview
{
    static void Main()
    {
        Directory.CreateDirectory("samples");
        Directory.CreateDirectory("frames");
        for (int i=1; i<Options.Tunes.Length; i++)
        {
            short[] samples = Options.Jingle(i,65);
            using(var w = new BinaryWriter(File.Create("samples/" + Options.Tunes[i] + ".wav")))
            {
                w.Write("RIFF".ToCharArray()); w.Write(36+samples.Length*2);
                w.Write("WAVEfmt ".ToCharArray()); w.Write(16); w.Write((short)1); w.Write((short)2);
                w.Write(Score.Rate); w.Write(Score.Rate*4); w.Write((short)4); w.Write((short)16);
                w.Write("data".ToCharArray()); w.Write(samples.Length*2);
                foreach(short s in samples) w.Write(s);
            }
        }
        Library lib = new Library();
        for(int i=0;i<48;i++)
        using(var b = new Bitmap(Library.W*6,Library.H*2))
        using(var g = Graphics.FromImage(b))
        {
            g.Clear(Color.FromArgb(32,26,48));
            for(int v=0;v<3;v++)
            {
                lib.Theme = new[]{0,1,2}[v];
                lib.TimeMode = new[]{3,2,4}[v];
                lib.WeatherMode = 1;
                lib.Variant = v;
                lib.Draw(Mood.Art,i,i+v*6);
                using(var pane = lib.Bitmap(2)) g.DrawImageUnscaled(pane,v*Library.W*2,0);
            }
            b.Save("frames/studio-"+i.ToString("D2")+".png",ImageFormat.Png);
        }
    }
}
