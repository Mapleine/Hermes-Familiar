using System;
using System.Linq;
using System.IO;
using System.Drawing;
using System.Reflection;
using System.Windows.Forms;
using Moonleaf;

class QuestionTest
{
    static Button ButtonOn(Form f,string label) { return f.Controls.OfType<Button>().First(x=>x.Text==label); }
    static void Click(CheckBox c)
    {
        typeof(CheckBox).GetMethod("OnClick",BindingFlags.NonPublic|BindingFlags.Instance).Invoke(c,new object[]{EventArgs.Empty});
        Application.DoEvents();
    }
    static void Save(Form f,string path)
    {
        Application.DoEvents();
        using (var b=new Bitmap(f.Width,f.Height)) {
            f.DrawToBitmap(b,f.ClientRectangle);
            b.Save(path,System.Drawing.Imaging.ImageFormat.Png);
        }
    }
    [STAThread] static void Main()
    {
        Application.EnableVisualStyles();
        Application.SetCompatibleTextRenderingDefault(false);
        string path=Path.GetFullPath("question-test.txt");
        typeof(Options).GetField("file",BindingFlags.Static|BindingFlags.NonPublic).SetValue(null,path);
        File.WriteAllLines(path,new[]{"150","0","35","50","","1","0"});
        var prefs=new Options();
        if(prefs.Tune!=1 || prefs.Chime!=0 || prefs.Station!=0) throw new Exception("Migration");
        prefs.Tune=3; prefs.TuneLevel=20; prefs.Save(); if (new Options().Station!=0) throw new Exception("Station roundtrip");
        var anchor = new Rectangle(0,0,400,400);
        using(var f=Letter.SampleQuestion(anchor))
        {
            f.Show(); Application.DoEvents();
            var panel=f.Controls.OfType<Panel>().Single();
            if(ButtonOn(f,"Next").Enabled || f.Controls.OfType<Label>().Any(l=>l.Text=="CAUTION")) throw new Exception("unsafe default");
            Click(panel.Controls.OfType<CheckBox>().First());
            if(!ButtonOn(f,"Next").Enabled) throw new Exception("not selected");
            Save(f,"question.png");
            ButtonOn(f,"Next").PerformClick();
            Click(panel.Controls.OfType<CheckBox>().First());
            Click(panel.Controls.OfType<CheckBox>().Last());
            ButtonOn(f,"Back").PerformClick();
            ButtonOn(f,"Next").PerformClick();
            ButtonOn(f,"+").PerformClick();
            if(panel.Controls.OfType<CheckBox>().Count(x=>x.Checked)!=2) throw new Exception("lost selection");
            panel.Controls.OfType<TextBox>().Single().Text="月と星";
            if(panel.Controls.OfType<CheckBox>().Any(x=>x.Checked)) throw new Exception("text conflict");
            ButtonOn(f,"Finish sample").PerformClick();
            if(!f.Submitted || f.Once || new Options().TuneLevel!=20 || new Options().Tune!=3) throw new Exception("submission");
        }
        using(var f=new Letter(anchor,"Remove-Item .\\old-sketch.png","Remove the old test drawing.","Library practice",60,true))
        {
            f.Show(); Save(f,"risk.png");
            var body=f.Controls.OfType<TextBox>().Single();
            body.Select(1,2);
            string copied=null;
            var copy=ButtonOn(f,"Copy request");
            f.CopyText=text=>{ throw new System.Runtime.InteropServices.ExternalException(); };
            copy.PerformClick();
            if(copy.Text!="Retry copy" || f.Once || !f.Visible) throw new Exception("busy clipboard");
            f.CopyText=text=>copied=text;
            copy.PerformClick();
            if(copied!=body.Text || !copied.Contains("HIGH") || !copied.Contains("delete") ||
                !copied.Contains("old-sketch.png") || !copied.Contains("Library practice") ||
                !copied.Contains("Remove the old test drawing.") || !f.Visible || f.Once) throw new Exception("copy");
            Console.WriteLine("PASS copy button, busy clipboard retry, complete request, no decision");
            f.Close();
            if(f.Once)throw new Exception("approval");
        }
        using(var f=new Letter(anchor,pages:new[]{new Question{Title=new string('Q',900),Choices=new[]{new string('a',8000),"Two"}}}))
        {
            f.Show(); Application.DoEvents();
            if (!f.Controls.OfType<Panel>().Single().VerticalScroll.Visible) throw new Exception("long question");
            f.Close();
            if(f.Submitted || f.Once)throw new Exception("close");
        }
        Console.WriteLine("PASS question selection, back, multiple, zoom, typed override, scroll, close, independent settings");
    }
}
