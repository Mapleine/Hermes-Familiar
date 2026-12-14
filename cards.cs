using System;
using System.Drawing;
using System.Drawing.Imaging;
using System.Windows.Forms;
using Moonleaf;
class Cards{
 [STAThread] static void Main(){
 Application.EnableVisualStyles();Application.SetCompatibleTextRenderingDefault(false);
 typeof(Options).GetField("file",System.Reflection.BindingFlags.Static|System.Reflection.BindingFlags.NonPublic).SetValue(null,System.IO.Path.GetFullPath("letter-test.txt"));
 new Options{Size=200,Chime=0,Theme=0}.Save();
 using(var card=new Letter(new Rectangle(10,10,500,480),"python render_score.py --input \"Moonlight.mid\"\r\n    --output \"Moonlight.wav\"","Render the library's theme song. This is a sample only.","Library practice",60,true))
 using(var review=new Letter(new Rectangle(10,10,500,480))){
 foreach(var f in new[]{card,review}){
 using(var bmp=new Bitmap(f.Width,f.Height)){f.Show();Application.DoEvents();System.Threading.Thread.Sleep(1450);Application.DoEvents();foreach(Control c in f.Controls){IntPtr h = c.Handle;}f.DrawToBitmap(bmp,new Rectangle(0,0,f.Width,f.Height));bmp.Save(f==card?"letter.png":"review.png",ImageFormat.Png);
 foreach(Control ctrl in f.Controls){
 if(ctrl.Text=="Review in Hermes"&&f==card){((Button)ctrl).PerformClick();if(card.Once||card.IsDisposed)throw new Exception("Unexpected approval");}
 if(ctrl.Text=="Approve once"&&f!=card)throw new Exception("Unexpected button");}
 if(f==card){foreach(Control c in f.Controls)if(c.Text=="Approve once"){((Button)c).PerformClick();break;}
 if(!card.Once)throw new Exception("Sample click failed");}
 else f.Close();}
 }}
 }
}
