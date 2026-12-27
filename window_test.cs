using System;
using System.Drawing;
using System.Linq;
using System.Reflection;
using System.Windows.Forms;
using Moonleaf;

class WindowTest
{
    const BindingFlags Private = BindingFlags.Instance | BindingFlags.NonPublic;
    static T Field<T>(Window form, string name)
    {
        return (T)typeof(Window).GetField(name,Private).GetValue(form);
    }
    static void Click(Window form, int x, int y)
    {
        int units=Field<int>(form,"scale");
        var e=new MouseEventArgs(MouseButtons.Left,1,((x+Library.X)*units+1)/2,((y+Library.Y)*units+1)/2,0);
        foreach (string method in new[]{"OnMouseDown","OnMouseUp"})
            typeof(Control).GetMethod(method,Private).Invoke(form,new object[]{e});
    }
    [STAThread] static void Main()
    {
        Application.EnableVisualStyles();
        typeof(Options).GetField("file", BindingFlags.Static | BindingFlags.NonPublic)
            .SetValue(null, System.IO.Path.GetFullPath("tmp-window-test.txt"));
        foreach (string choice in new[] {"Approve once","This session","Deny"})
        using (var card=new Letter(Rectangle.Empty,"Sample","Practice only","Practice",8,allowSession:choice=="This session"))
        {
            card.Show();
            var button=card.Controls.OfType<Button>().Single(b=>b.Text==choice);
            var session=card.Controls.OfType<Button>().Single(b=>b.Text=="This session");
            if(choice!="Deny" && button.Enabled) throw new Exception("grace period");
            var clock=System.Diagnostics.Stopwatch.StartNew();
            while(!button.Enabled && clock.Elapsed.TotalSeconds<4)
            {
                Application.DoEvents();
                System.Threading.Thread.Sleep(20);
            }
            if (choice!="This session")
            {
                session.PerformClick();
                if (session.Enabled || card.Session || card.IsDisposed ||
                    !card.Controls.OfType<Button>().Any(b=>b.Text=="Open Hermes" && b.Enabled))
                    throw new Exception("one-time request offered session approval");
            }
            button.PerformClick();
            Application.DoEvents();
            if(!card.IsDisposed || card.Once!=(choice=="Approve once") || card.Session!=(choice=="This session"))
                throw new Exception("sample decision " + choice);
        }
        using (var sample=new Letter(Rectangle.Empty,"Sample","Practice only","Practice",8,true))
        {
            if(!sample.Controls.OfType<Button>().Any(b=>b.Text=="This session"))
                throw new Exception("sample missing session choice");
        }
        Console.WriteLine("PASS sample choices and session gating");
        using(var form=new Window(new[]{"--smoke"}))
        {
            form.Show();
            Field<Timer>(form,"tick").Stop();
            var art=Field<Library>(form,"art");
            var sound=Field<Options>(form,"sound");
            int station=sound.Station;
            for(int i=1;i<=Radio.Channels.Length+1;i++)
            {
                Click(form,9,102);
                int expected=(station+i)%Radio.Channels.Length;
                if(sound.Station!=expected || new Options().Station!=expected || Field<Radio>(form,"radio").Playing)
                    throw new Exception("dial or saved station "+expected);
            }
            int scale=Field<int>(form,"scale");
            var wheel=new MouseEventArgs(MouseButtons.None,0,(9+Library.X)*scale/2,(102+Library.Y)*scale/2,120);
            typeof(Control).GetMethod("OnMouseWheel",Private).Invoke(form,new object[]{wheel});
            if(sound.Station!=station || Library.HitsDial(-5,99) || !Library.HitsRadio(-5,99))
                throw new Exception("wheel or power");
            int palette=sound.Theme;
            Click(form,88,132);
            if(sound.Theme==palette) throw new Exception("desk diamond");
            bool on=art.LampOn;
            for(int step=0;step<8;step++)
            {
                int units=Field<int>(form,"scale");
                Click(form,33,82);
                if(art.LampOn==on) throw new Exception("lamp");
                Click(form,33,82);
                if(art.LampOn!=on) throw new Exception("lamp return");
                bool fit=(bool)typeof(Window).GetMethod("Fits",Private).Invoke(form,new object[]{units+2});
                Click(form,88,-17);
                int next=units==10 || !fit ? 4 : units+2;
                if(form.Width!=Library.W*next/2 || form.Height!=Library.H*next/2) throw new Exception("cycle");
            }
            typeof(Window).GetMethod("MenuAt",Private).Invoke(form,new object[]{form.Location});
            var menu=Field<ContextMenuStrip>(form,"menu");
            var entries=menu.Items.OfType<ToolStripMenuItem>().ToArray();
            Console.WriteLine(String.Join(" / ", entries.Select(i=>i.Text)));
            if(entries.Length!=11) throw new Exception("root menu");
            if (!entries.Any(i=>i.Text.StartsWith("Hermes messenger")) || !entries.Any(i=>i.Text=="Open Hermes Canary"))
                throw new Exception("chat controls");
            if (!entries.Any(i=>i.Text=="Connect to Hermes")) throw new Exception("forwarding menu");
            var computer=entries.First(i=>i.Text=="Animations").DropDownItems.OfType<ToolStripMenuItem>()
                .Single(i=>i.Text=="Computer use");
            var actions=computer.DropDownItems.OfType<ToolStripMenuItem>().ToArray();
            if(!actions.Select(a=>a.Text).SequenceEqual(new[]{"Pointing","Typing","Processing","Permission"}) ||
                actions.Any(a=>a.HasDropDownItems || !a.Enabled)) throw new Exception("computer menu");
            foreach(var action in actions) action.PerformClick();
            var forecast=entries.First(i=>i.Text.StartsWith("Weather"));
            foreach (var option in forecast.DropDownItems.OfType<ToolStripMenuItem>().Take(9))
            {
                option.PerformClick();
                if(Library.Skies[art.WeatherMode]!=option.Text) throw new Exception("weather selection");
            }
            Console.WriteLine("Peak working set (bytes) " + System.Diagnostics.Process.GetCurrentProcess().PeakWorkingSet64);
            entries.Last().PerformClick();
            if(!form.IsDisposed) throw new Exception("close");
            Console.WriteLine("PASS diamonds, dial, wheel, lamp, computer scenes, weather and exit");
        }
    }
}
