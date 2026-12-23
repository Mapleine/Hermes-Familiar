using System;
using System.Diagnostics;
using System.Reflection;
using System.Windows.Forms;
using Moonleaf;

class PresenceTest
{
    const BindingFlags Private = BindingFlags.Instance | BindingFlags.NonPublic;
    static void Set(Window window, string field, object value)
    {
        typeof(Window).GetField(field,Private).SetValue(window,value);
    }
    static void Step(Window window)
    {
        typeof(Window).GetMethod("Step",Private).Invoke(window,null);
    }
    static void Assert(bool ok, string label)
    {
        if(!ok) throw new Exception(label);
        Console.WriteLine("PASS "+label);
    }
    static void CheckHelper(Window form, bool question, bool connected)
    {
        var info=new ProcessStartInfo(@"optional\moonleaf-cues\MoonleafLetter.exe", question?"--question":"--letter");
        info.CreateNoWindow=true;
        info.UseShellExecute=false;
        info.RedirectStandardInput=info.RedirectStandardOutput=true;
        using(var child=Process.Start(info))
        {
            child.StandardInput.WriteLine(new string('a',32));
            child.StandardInput.WriteLine(question?"12\n1\nUHJhY3RpY2U/\n0\n0":new string('b',64)+"\n12\nUHJhY3RpY2U=\nVGVzdA==\nVGVzdA==");
            child.StandardInput.Close();
            string kind=question?"question":"approval";
            var clock=Stopwatch.StartNew();
            if(connected) {
                string flag=question?Letter.QuestionFlag:@"Local\Moonleaf_LetterOpen";
                while(clock.ElapsedMilliseconds<4000 && !Letter.ShowingLetter(flag) && !child.HasExited)
                {
                    Application.DoEvents();
                    System.Threading.Thread.Sleep(25);
                }
                Assert(Letter.ShowingLetter(flag), "opened practice "+kind);
                System.Threading.Thread.Sleep(350);
                form.Hide();
                form.Show();
            }
            while(!child.HasExited && clock.ElapsedMilliseconds<5500) {
                Application.DoEvents();
                System.Threading.Thread.Sleep(25);
            }
            if(!child.HasExited) { child.Kill(); throw new Exception("helper remained open"); }
            Assert(child.ExitCode!=0 && child.StandardOutput.ReadToEnd()=="",kind+" emits no decision "+(connected?"after rapid hide/show":"when disconnected"));
        }
    }
    [STAThread] static void Main()
    {
        Application.EnableVisualStyles();
        if(Letter.Opening()!=IntPtr.Zero) throw new Exception("Run with the live library closed");
        using(var form=new Window(new[]{"--smoke"}))
        {
            form.Show();
            ((Timer)typeof(Window).GetField("tick",Private).GetValue(form)).Stop();
            // This CI-only fixture switches from a smoke preview to the live helper protocol.
            form.Text = Letter.Title;
            Set(form,"smoke",false);
            Set(form,"connect",true);
            Set(form,"weatherSound",false);
            Set(form,"tail",new Tail(System.IO.Path.GetFullPath(@"tmp-no-profile\logs\agent.log")));
            Set(form,"since",-1801.0);
            Set(form,"until",0.0);
            Step(form);
            var art=(Library)typeof(Window).GetField("art",Private).GetValue(form);
            Assert(art.Variant==3 && (Mood)typeof(Window).GetField("current",Private).GetValue(form)==Mood.Resting,"automatic deep sleep");
            IntPtr id=Letter.Opening();
            Assert(id!=IntPtr.Zero,"connected and visible");
            typeof(Window).GetMethod("ShowChats",Private).Invoke(form,null);
            var chats=(ChatWindow)typeof(Window).GetField("chats",Private).GetValue(form);
            Assert(chats!=null && chats.Visible, "open messenger");
            form.Hide();
            Assert(chats.Visible && chats.Owner==null, "independent messenger survives hiding");
            chats.Close();
            form.Show();
            CheckHelper(form,true,true);
            CheckHelper(form,false,true);
            Assert(Letter.Opening()!=id,"fresh opening");
            Set(form,"pause",true);
            Step(form);
            Assert(Letter.Opening()==IntPtr.Zero,"paused");
            Set(form,"pause",false);
            Set(form,"connect",false);
            Step(form);
            Assert(Letter.Opening()==IntPtr.Zero,"disconnected");
            CheckHelper(form,true,false);
            CheckHelper(form,false,false);
            form.Close();
        }
        Assert(Letter.Opening()==IntPtr.Zero,"closed");
    }
}
