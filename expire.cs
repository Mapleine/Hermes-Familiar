using System;
using System.Windows.Forms;
using System.Drawing;
using Moonleaf;
class Expire {
  [STAThread] static void Main(){
    Application.EnableVisualStyles();
    Application.SetCompatibleTextRenderingDefault(false);
    typeof(Options).GetField("file",System.Reflection.BindingFlags.Static|System.Reflection.BindingFlags.NonPublic).SetValue(null,System.IO.Path.GetFullPath("expiry-test.txt"));
    new Options{Size=100,Chime=0}.Save();
    using (var l = new Letter(new Rectangle(70,70,500,500),"Test","No action","Test",3,true)){
        l.Enabled=false;
        l.TopMost=false;
        l.Opacity=0;
        l.ShowInTaskbar=false;
        var t=System.Diagnostics.Stopwatch.StartNew();
        l.Show();
        while(!l.IsDisposed && t.ElapsedMilliseconds<5000){
          Application.DoEvents();
          System.Threading.Thread.Sleep(20);
        }
        if(!l.IsDisposed || t.ElapsedMilliseconds<3000 || l.Once) throw new Exception("Unexpected timeout result");
        Console.WriteLine("PASS unattended letter expired without permission after {0} ms",t.ElapsedMilliseconds);
    }
  }
}
