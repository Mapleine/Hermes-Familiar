// Optional preview of track five from each station and all six mixes through Familiar's synth.
using System;
using System.IO;
using Moonleaf;
class Listen
{
    static void Main()
    {
        using (var output=new BinaryWriter(File.Create("listen.pcm")))
        {
            for(int ch=0;ch<Radio.Channels.Length;ch++)
            {
                var score=new Score(Directory.GetFiles(Radio.StationFolder(ch),"05*.mid")[0]);
                var synth=new Orchestra(score);
                short[] sample=new short[Score.Rate*2*28];
                synth.Render(sample,.75f);
                Clip(output,sample,11,16,2.0);
            }
            foreach(int sky in new[]{Library.Breeze,Library.Wind,Library.Drizzle,Library.Rain,Library.Snow,Library.Twinkle})
                Clip(output,WeatherScore.Render(sky),sky==Library.Twinkle ? 24 : 3,8,4.0);
        }
    }
    static void Clip(BinaryWriter writer, short[] data,int start,int duration,double gain)
    {
        int size=duration*Score.Rate;
        for(int i=0;i<size;i++)
        {
            double f=gain*Math.Min(1,Math.Min(i/(.4*Score.Rate),(size-i)/(.66*Score.Rate)));
            for(int ch=0;ch<2;ch++) writer.Write((short)(data[(start*Score.Rate+i)*2+ch]*f));
        }
    }
}
