using System;
using System.Drawing;
using System.Drawing.Imaging;
using System.IO;
using Moonleaf;

class Gallery
{
    static void Main(string[] args)
    {
        var art = new Library { TimeMode=4, WeatherMode=1, PreviewClock=new DateTime(2026,9,12,12,0,0) };
        using (var sheet = new Bitmap(1344, 1212))
        using (var g = Graphics.FromImage(sheet))
        using (var font = new Font("Georgia", 23, FontStyle.Bold, GraphicsUnit.Pixel))
        using (var small = new Font("Segoe UI", 13, FontStyle.Bold, GraphicsUnit.Pixel))
        using (var name = new SolidBrush(Color.FromArgb(255,232,192)))
        using (var align = new StringFormat { Alignment=StringAlignment.Center })
        {
            g.Clear(Color.FromArgb(31,24,46));
            for (int i=0; i<9; i++)
            {
                art.TimeMode = i==6 || i==8 ? 4 : 2;
                art.Theme = i;
                int a = i%3*448, b = i/3*404;
                if (i == Library.Automatic)
                {
                    for (int phase=1; phase<=4; phase++)
                    {
                        int left=a+(phase-1)%2*224, top=b+(phase-1)/2*180;
                        art.TimeMode=phase;
                        art.Draw(Mood.Idle, 5, 6);
                        using (var img=art.Bitmap(1))
                            g.DrawImage(img,new Rectangle(left,top,224,156),new Rectangle(0,0,224,156),GraphicsUnit.Pixel);
                        g.DrawString(Library.Lights[phase],small,name,left+112,top+157,align);
                    }
                }
                else
                {
                    art.Draw(Mood.Idle, 5, 6);
                    using (var img=art.Bitmap(2)) g.DrawImageUnscaled(img,a,b);
                }
                g.DrawString(Library.Themes[i],font,name,a+224,b+366,align);
            }
            sheet.Save("previews/palettes.png",ImageFormat.Png);
        }
        art.Theme=0;
        bool export = args.Length > 0;
        if (export)
        {
            Directory.CreateDirectory(args[0]);
            using (var page=new Bitmap(896,800))
            using (var g=Graphics.FromImage(page))
            using (var font=new Font("Georgia",20,FontStyle.Bold,GraphicsUnit.Pixel))
            using (var name=new SolidBrush(Color.FromArgb(255,232,192)))
            using (var align=new StringFormat {Alignment=StringAlignment.Center})
            {
                for (int k=0;k<Library.TransferFrames;k++)
                {
                    g.Clear(Color.FromArgb(31,24,46));
                    for (int v=0;v<4;v++)
                    {
                        var mood=v==3 ? Mood.Idle : Mood.Downloading;
                        art.Theme=new[]{0,2,6,1}[v];
                        art.TimeMode=new[]{2,1,4,3}[v];
                        art.Variant=v==3 ? 5 : v;
                        art.Draw(mood,k,k+5);
                        int a=v%2*448,b=v/2*400;
                        using(var img=art.Bitmap(2)) g.DrawImageUnscaled(img,a,b);
                        g.DrawString(Library.PoseTitle((int)mood,art.Variant),font,name,a+224,b+364,align);
                    }
                    page.Save(Path.Combine(args[0],"scene-"+k.ToString("D2")+".png"),ImageFormat.Png);
                }
            }
        }
        art.Theme=0;
        art.TimeMode=4;
        using (var sheet = new Bitmap(1320,1120))
        using (var g = Graphics.FromImage(sheet))
        {
            g.Clear(Color.FromArgb(34,26,52));
            for (int v=0; v<4; v++)
            {
                art.Variant = v==3 ? 5 : v;
                for (int k=0; k<Library.TransferFrames; k++)
                {
                    art.Draw(v==3 ? Mood.Idle : Mood.Downloading,k,k+5);
                    using (var img = art.Bitmap(2))
                    {
                        int i=Array.IndexOf(new[]{3,16,31,40},k);
                        if (i>=0) g.DrawImage(img,new Rectangle(330*i,280*v,330,280),new Rectangle(55,72,330,280),GraphicsUnit.Pixel);
                    }
                }
            }
            sheet.Save("gallery.png",ImageFormat.Png);
        }
    }
}
