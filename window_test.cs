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
        using(var form=new Window(new[]{"--smoke"}))
        {
            form.Show();
            Field<Timer>(form,"tick").Stop();
            var art=Field<Library>(form,"art");
            bool on=art.LampOn;
            for(int step=0;step<8;step++)
            {
                int units=Field<int>(form,"scale");
                Click(form,33,82);
                if(art.LampOn==on) throw new Exception("lamp");
                Click(form,33,82);
                if(art.LampOn!=on) throw new Exception("lamp return");
                bool fit=(bool)typeof(Window).GetMethod("Fits",Private).Invoke(form,new object[]{units+1});
                Click(form,88,-17);
                int next=units==10 || !fit ? 4 : units+1;
                if(form.Width!=Library.W*next/2 || form.Height!=Library.H*next/2) throw new Exception("cycle");
            }
            typeof(Window).GetMethod("MenuAt",Private).Invoke(form,new object[]{form.Location});
            var menu=Field<ContextMenuStrip>(form,"menu");
            var entries=menu.Items.OfType<ToolStripMenuItem>().ToArray();
            Console.WriteLine(String.Join(" / ", entries.Select(i=>i.Text)));
            if(entries.Length!=8) throw new Exception("root menu");
            var forecast=entries.First(i=>i.Text.StartsWith("Weather"));
            foreach (var option in forecast.DropDownItems.OfType<ToolStripMenuItem>().Take(9))
            {
                option.PerformClick();
                if(Library.Skies[art.WeatherMode]!=option.Text) throw new Exception("weather selection");
            }
            entries.Last().PerformClick();
            if(!form.IsDisposed) throw new Exception("close");
            Console.WriteLine("PASS top diamond, lamp, weather menu and menu exit");
        }
    }
}
