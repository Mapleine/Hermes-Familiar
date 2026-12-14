using System;
using System.Threading;
using System.IO;
using Moonleaf;
class CheckRadio {
 static void Require(bool ok,string what){if(!ok)throw new Exception(what);Console.WriteLine("PASS "+what);}
 static void Main(){
 typeof(Options).GetField("file",System.Reflection.BindingFlags.Static|System.Reflection.BindingFlags.NonPublic).SetValue(null,Path.GetFullPath("radio-test.txt"));
 var cfg=new Options{MusicLevel=0,Folder=Path.Combine(AppDomain.CurrentDomain.BaseDirectory,"Radio")};
 using(var r=new Radio(cfg)){
 r.Toggle();Thread.Sleep(700);Console.WriteLine(r.Label);Require(r.Playing&&r.Label.StartsWith("01"),"radio opened");
 r.Next();Thread.Sleep(550);Require(r.Playing&&r.Label.StartsWith("02"),"skip");
 r.Previous();Thread.Sleep(550);Require(r.Playing&&r.Label.StartsWith("01"),"previous");
 r.Toggle();Thread.Sleep(400);Require(!r.Playing&&r.Label=="Off","off");
 r.Tune(1);Require(!r.Playing,"tune while stopped");r.Toggle();Thread.Sleep(550);Require(r.Label.Contains("Passport"),"Skybound first tune");
 r.Tune(2);Thread.Sleep(650);Require(r.Playing&&r.Label.Contains("Starboard")&&new Options().Station==2,"live switch to Neon Harbor");
 r.Tune(0);Thread.Sleep(600);Require(r.Playing&&r.Label.Contains("Apricot"),"return to first channel");
 r.Stop();
 cfg.Folder=Path.Combine(AppDomain.CurrentDomain.BaseDirectory,"short");
 r.Toggle();for(int j=0;j<50&&!r.Label.StartsWith("b");j++)Thread.Sleep(50);Console.WriteLine(r.Label);Require(r.Playing&&r.Label.StartsWith("b"),"automatic advance");
 for(int j=0;j<50&&!r.Label.StartsWith("a");j++)Thread.Sleep(50);Console.WriteLine(r.Label);Require(r.Playing&&r.Label.StartsWith("a"),"wrap");
 r.Stop();
 }
 }
}
