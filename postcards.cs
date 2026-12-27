using System;
using System.Drawing;
using System.Drawing.Imaging;
using Moonleaf;
class Postcards{
static void Main(){
 var a=new Library{Playing=true};
 using(var sheet=new Bitmap(1344,1080))
 using(var g=Graphics.FromImage(sheet)){
 g.Clear(Color.FromArgb(32,27,47));
 for(int i=0;i<9;i++){
 a.TimeMode=i==8?4:2;a.WeatherMode=1;
 a.Station=i%Radio.Channels.Length;a.Theme=new[]{0,1,3,2,4,5,7,6,8}[i];a.Variant=new[]{0,1,2,3,2,2,1,0,0}[i];
 a.PreviewClock=new DateTime(2026,12,13,0,0,i==8?5:30);
 a.Draw(new[]{Mood.Reading,Mood.Thinking,Mood.Approval,Mood.Idle,Mood.Complete,Mood.Reading,Mood.Reading,Mood.Researching,Mood.Writing}[i],new[]{12,13,4,21,6,0,4,1,2}[i],45);
 using(var img=a.Bitmap(2))g.DrawImageUnscaled(img,i%3*448,i/3*360);
 }
 sheet.Save("postcards.png",ImageFormat.Png);
 }
}
}
