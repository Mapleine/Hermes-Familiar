using System;
using System.IO;
using System.Diagnostics;
using Moonleaf;
class Listen {
 internal static void Header(BinaryWriter b,int count){
 b.Write(0x46464952);b.Write(count*4+36);b.Write(0x45564157);b.Write(0x20746d66);b.Write(16);b.Write((short)1);b.Write((short)2);b.Write(Score.Rate);b.Write(Score.Rate*4);b.Write((short)4);b.Write((short)16);b.Write(0x61746164);b.Write(count*4);}
 static void Main(){
 int i=0;var sw=Stopwatch.StartNew();
 foreach(string root in new[]{"Radio","Radio/Skybound","Radio/Neon Harbor"})foreach(var f in Directory.GetFiles(root,"*.mid")){
 var score=new Score(f);var o=new Orchestra(score);int frames=0;
 using(var b=new BinaryWriter(File.Create("demo"+(++i)+".wav"))){
 Header(b,score.Frames);
 short[] pcm=new short[2400];byte[] chunk=new byte[4800];double energy=0;int peak=0;
 while(o.Position<score.Frames){int n=o.Render(pcm,.48f);for(int j=0;j<n*2;j++){energy+=pcm[j]*pcm[j];peak=Math.Max(peak,Math.Abs((int)pcm[j]));}
 Buffer.BlockCopy(pcm,0,chunk,0,n*4);b.Write(chunk,0,n*4);frames+=n;}
 Console.WriteLine("{0} {1:F1}s peak {2:F1} dB RMS {3:F1}",f,frames/(float)Score.Rate,20*Math.Log10(peak/32768.0),10*Math.Log10(energy/frames/2/32768/32768));
 }}
 Console.WriteLine("Synthesis elapsed ms = "+sw.ElapsedMilliseconds);
 }
}
