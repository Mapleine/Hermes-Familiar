using System;
using System.IO;
using System.Drawing;
using System.Reflection;
using System.Windows.Forms;
using Moonleaf;
class Zoom {
 [STAThread] static void Main(){
 Application.SetUnhandledExceptionMode(UnhandledExceptionMode.ThrowException);
 Application.EnableVisualStyles();
 Application.SetCompatibleTextRenderingDefault(false);
 string pref=Path.GetFullPath("zoomtest.txt");
 typeof(Options).GetField("file",BindingFlags.Static|BindingFlags.NonPublic).SetValue(null,pref);
 var test=new Options{Chime=0,Size=100};test.Save();
 using(var card=new Letter(new Rectangle(700,300,200,200),"Practice only","No live decisions.","Sample",45,true)){
 card.Show();Application.DoEvents();
 Button bigger=null,smaller=null;
 foreach(Control c in card.Controls){if(c.Text=="+")bigger=(Button)c;else if(c.Text=="−")smaller=(Button)c;}
 for(int j=0;j<12;j++){
 if(j<6)bigger.PerformClick();else smaller.PerformClick();
 Application.DoEvents();
 int v=new Options().Size;
 Console.WriteLine("{0}% {1}",v,card.Size);
 if(v!=(j<6?125+j*25:225-(j-6)*25))throw new Exception("Zoom persistence");
 if(!Screen.FromRectangle(card.Bounds).WorkingArea.Contains(card.Bounds))throw new Exception("Fit");
 foreach(Control c in card.Controls)if(!card.ClientRectangle.Contains(c.Bounds))throw new Exception("Clipping");
 }
 card.Close();
 if(card.Once)throw new Exception("Zoom changed consent");
 }
 Console.WriteLine("PASS sample zoom cycle and persisted sizes");
 }
}
