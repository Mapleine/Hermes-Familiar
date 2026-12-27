using System;
using System.Drawing;
using System.Threading;
using System.IO;
using System.Text;
using System.Runtime.InteropServices;
using System.Collections.Generic;
using System.Windows.Forms;

namespace Moonleaf
{
    // Stream four 50 ms blocks at a time. No global mixer changes or system sounds.
    internal sealed class Speaker : IDisposable
    {
        [StructLayout(LayoutKind.Sequential, Pack = 2)]
        struct Format
        {
            public ushort tag, channels;
            public uint rate, bytes;
            public ushort align, bits, extra;
        }

        [StructLayout(LayoutKind.Sequential)]
        struct Header
        {
            public IntPtr data;
            public uint size, recorded;
            public IntPtr user;
            public uint flags, loops;
            public IntPtr next, reserved;
        }

        [DllImport("winmm.dll")]
        static extern int waveOutOpen(out IntPtr handle, uint device, ref Format f, IntPtr signal, IntPtr p, int flags);
        [DllImport("winmm.dll")]
        static extern int waveOutPrepareHeader(IntPtr h, IntPtr header, int size);
        [DllImport("winmm.dll")]
        static extern int waveOutUnprepareHeader(IntPtr h, IntPtr header, int size);
        [DllImport("winmm.dll")]
        static extern int waveOutWrite(IntPtr h, IntPtr header, int size);
        [DllImport("winmm.dll")]
        static extern int waveOutReset(IntPtr h);
        [DllImport("winmm.dll")]
        static extern int waveOutClose(IntPtr h);
        IntPtr handle;
        readonly AutoResetEvent ready = new AutoResetEvent(false);
        readonly int hs = Marshal.SizeOf(typeof(Header)), flagOffset = (int)Marshal.OffsetOf(typeof(Header), "flags");
        readonly IntPtr[] ring = new IntPtr[4];
        int head;
        internal const int Block = 2400;
        public Speaker()
        {
            var f = new Format
            {
                tag = 1,
                channels = 2,
                rate = Score.Rate,
                bytes = Score.Rate * 4,
                align = 4,
                bits = 16
            };
            try
            {
                if (waveOutOpen(out handle, 0xffffffff, ref f, ready.SafeWaitHandle.DangerousGetHandle(), IntPtr.Zero, 0x50000) != 0)
                    throw new IOException("No playback device");
                for (int i = 0; i < ring.Length; i++)
                {
                    IntPtr p = ring[i] = Marshal.AllocHGlobal(hs + Block * 2);
                    var h = new Header
                    {
                        data = IntPtr.Add(p, hs),
                        size = Block * 2
                    };
                    Marshal.StructureToPtr(h, p, false);
                    if (waveOutPrepareHeader(handle, p, hs) != 0)
                        throw new IOException();
                }
            }
            catch
            {
                Dispose();
                throw;
            }
        }

        bool InFlight(IntPtr p)
        {
            return (Marshal.ReadInt32(p, flagOffset) & 16) != 0;
        }

        void Wait(IntPtr p, Func<bool> playing)
        {
            int attempts = 0;
            while (InFlight(p) && playing())
            {
                if (!ready.WaitOne(100) && ++attempts > 25)
                    throw new IOException();
            }
        }

        public void Send(short[] pcm, Func<bool> playing)
        {
            IntPtr p = ring[head];
            Wait(p, playing);
            if (!playing())
                return;
            Marshal.Copy(pcm, 0, IntPtr.Add(p, hs), Block);
            if (waveOutWrite(handle, p, hs) != 0)
                throw new IOException();
            head = (head + 1) % ring.Length;
        }

        public void Finish(Func<bool> playing)
        {
            foreach (IntPtr p in ring)
                Wait(p, playing);
        }

        public void Dispose()
        {
            if (handle != IntPtr.Zero)
            {
                waveOutReset(handle);
                foreach (IntPtr p in ring)
                    if (p != IntPtr.Zero)
                    {
                        if (waveOutUnprepareHeader(handle, p, hs) != 33)
                            Marshal.FreeHGlobal(p);
                    }

                waveOutClose(handle);
                handle = IntPtr.Zero;
            }

            ready.Dispose();
        }
    }

    internal class Options
    {
        static string file = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.UserProfile), "AppData", "Local", "MoonleafMini", "sound.txt");
        public static readonly string[] Tunes = { "Silent", "Ribbon parade", "Dewdrop waltz", "Pocket arcade", "Moonlit harp" };
        public int Tune = 1, TuneLevel = 35;
        public int Size = 150, Chime = 1, BellLevel = 35, MusicLevel = 50;
        public string Folder = "";
        public int Station = 1, Theme;
        public static readonly string[] Names =
        {
            "Silent",
            "Maple bells",
            "Felt piano",
            "Bamboo drops",
            "Stardust"
        };
        public static readonly int[] Sizes =
        {
            100,
            125,
            150,
            175,
            200,
            225,
            250
        };
        internal Options()
        {
            try
            {
                var v = File.ReadAllLines(file);
                if (v.Length >= 5)
                {
                    int size = int.Parse(v[0]);
                    if (Array.IndexOf(Sizes, size) >= 0)
                        Size = size;
                    Chime = Math.Min(4, Math.Max(0, int.Parse(v[1])));
                    BellLevel = Math.Min(100, Math.Max(0, int.Parse(v[2])));
                    MusicLevel = Math.Min(100, Math.Max(0, int.Parse(v[3])));
                    Folder = v[4];
                    if (v.Length >= 9)
                    {
                        Tune = Math.Max(0, Math.Min(Tunes.Length - 1, int.Parse(v[7])));
                        TuneLevel = Math.Max(0, Math.Min(100, int.Parse(v[8])));
                    }
                    if (v.Length >= 7)
                    {
                        Station = Math.Max(0, Math.Min(3, int.Parse(v[5])));
                        // Saved indices 0 and 1 traded places in 1.3.0.
                        if (v.Length < 11 || v[10] != "radio-v2")
                        {
                            if ((v.Length < 11 || v[10] != "comet-first") && Station < 2) Station = 1 - Station;
                            Station = new[] { 1, 0, 0, 2 }[Station];
                        }
                        Station = Math.Min(Station, Radio.Channels.Length - 1);
                        Theme = Library.LoadTheme(int.Parse(v[6]), v.Length < 10 || v[9] != "palette-v2");
                    }
                }
            }
            catch (IOException)
            {
            }
            catch (UnauthorizedAccessException)
            {
            }
            catch (FormatException)
            {
            }
            catch (OverflowException)
            {
            }
        }

        internal void Save()
        {
            try
            {
                Directory.CreateDirectory(Path.GetDirectoryName(file));
                File.WriteAllLines(file, new[] { Size.ToString(), Chime.ToString(), BellLevel.ToString(), MusicLevel.ToString(), Folder, Station.ToString(), Theme.ToString(), Tune.ToString(), TuneLevel.ToString(), "palette-v2", "radio-v2" });
            }
            catch (IOException)
            {
            }
            catch (UnauthorizedAccessException)
            {
            }
        }

        internal static short[] Sound(int tone, int level)
        {
            var result = new short[Score.Rate * 3];
            if (tone <= 0 || level == 0)
                return result;
            double[] pitches = tone == 1 ? new[]
            {
                523.25,
                659.25,
                784
            }

            : tone == 2 ? new[]
            {
                293.66,
                440,
                554.37
            }

            : tone == 3 ? new[]
            {
                659.25,
                493.88
            }

            : new[]
            {
                587.33,
                880,
                987.77,
                1174.66
            };
            for (int n = 0; n < pitches.Length; n++)
            {
                double start = n * (tone == 2 ? .076 : tone == 4 ? .109 : .149);
                for (int i = (int)(start * Score.Rate) + 1; i < result.Length / 2; i++)
                {
                    double t = i / (double)Score.Rate - start, theta = 2 * Math.PI * pitches[n] * t;
                    double env = (1 - Math.Exp(-t / .021)) * Math.Exp(-t / (tone == 3 ? .105 : .255)) * Math.Min(1, (1.5 - start - t) / .12);
                    double w = Math.Sin(theta) + .13 * Math.Sin((tone == 2 ? 2 : 2.01) * theta) * Math.Exp(-5 * t);
                    if (tone == 2)
                        w += .22 * Math.Sin(3 * theta);
                    if (tone == 3)
                        w += .09 * Math.Sin(4.14 * theta);
                    if (tone == 4)
                        w += .1 * Math.Sin(1.50 * theta);
                    short x = (short)(w * env * level * 46 * (1 - n * .075));
                    result[i * 2] += x;
                    result[i * 2 + 1] += x;
                }
            }

            return result;
        }

        // Time (ms), MIDI note, decay (ms), relative strength. Final notes form a chord.
        static readonly int[][,] scores = {
            null,
            new int[,] {{0,67,110,78},{104,72,140,87},{218,76,135,84},{310,81,86,60},
                        {379,79,190,83},{379,60,280,62},{379,76,230,56},{535,83,95,53},
                        {606,84,230,76},{716,91,126,36},{812,88,168,40}},
            new int[,] {{0,62,260,70},{0,78,200,82},{180,81,150,78},{345,86,150,65},{520,83,175,80},{710,81,245,84},{710,66,240,62},{710,74,255,58}},
            new int[,] {{0,64,78,88},{85,71,75,80},{170,76,90,82},{270,80,130,85},{450,83,85,80},{545,88,175,84},{545,64,195,65},{545,76,170,52}},
            new int[,] {{0,57,330,96},{80,64,315,76},{160,71,300,74},{240,72,245,64},{320,76,240,62},{400,83,210,57},{615,81,300,86},{615,65,320,68},{705,72,270,60}}
        };
        internal static short[] Jingle(int tune, int level)
        {
            int rate = Score.Rate;
            var pcm = new short[3 * rate];
            if (tune <= 0 || level <= 0) return pcm;
            var notes = scores[tune];
            for (int n = 0; n < notes.GetLength(0); n++)
            {
                double f = 440 * Math.Pow(2, (notes[n,1] - 69) / 12.0);
                int start = notes[n,0]*rate/1000;
                double pan = (n % 3 - 1)*.13;
                for (int i = start; i < pcm.Length/2; i++)
                {
                    double t = (i-start)/(double)rate, a = 2*Math.PI*f*t;
                    double env = (1-Math.Exp(-t*210))*Math.Exp(-1000*t/notes[n,2])*Math.Min(1, (1.5-i/(double)rate)/.12);
                    double wave = Math.Sin(a);
                    if (tune == 1)
                    {
                        // Ribbon Parade: a tiny scooped pickup and two music-box answers.
                        double p = a - .65*(1-Math.Exp(-85*t));
                        wave = Math.Sin(p) + .24*Math.Sin(2*p) + .14*Math.Sin(3.01*p)*Math.Exp(-8*t);
                    }
                    if (tune == 2) wave += .22*Math.Sin(2.01*a)*Math.Exp(-6*t);
                    if (tune == 3) wave += .32*Math.Sin(3*a)+.19*Math.Sin(5*a);
                    if (tune == 4) wave += .26*Math.Sin(2*a)*Math.Exp(-5*t)+.09*Math.Sin(4*a);
                    double sample = wave * env * level * notes[n,3] * .43;
                    pcm[2*i] += (short)(sample*(1-pan));
                    pcm[2*i+1] += (short)(sample*(1+pan));
                }
            }
            return pcm;
        }

        public void Ring() { Play(Chime, BellLevel, false); }
        public void Celebrate() { Play(Tune, TuneLevel, true); }

        static void Play(int tone, int level, bool jingle)
        {
            if (tone <= 0 || level <= 0)
                return;
            ThreadPool.QueueUserWorkItem(delegate
            {
                try
                {
                    var samples = jingle ? Jingle(tone, level) : Sound(tone, level);
                    Func<bool> ok = () => true;
                    using (var device = new Speaker())
                    {
                        var block = new short[Speaker.Block];
                        for (int i = 0; i < samples.Length; i += block.Length)
                        {
                            Array.Copy(samples, i, block, 0, block.Length);
                            device.Send(block, ok);
                        }

                        device.Finish(ok);
                    }
                }
                catch (Exception)
                { /* Silence is preferable to a fallback system alert. */
                }
            });
        }
    }

    internal sealed class Radio : IDisposable
    {
        internal static readonly string[] Channels =
        {
            "Blue Haven",
            "Cometline",
            "Endless Fantasy",
            "Porchlight"
        };
        internal static readonly string[] Genres =
        {
            "Sky ferries & paper birds",
            "Market lights & jazz",
            "Orchestral adventures",
            "Songs of homecoming"
        };
        readonly Options options;
        internal static string StationFolder(int channel)
        {
            string main = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Radio");
            return Path.Combine(main, Channels[channel]);
        }

        public void Tune(int channel)
        {
            bool resume = Playing;
            Stop();
            lock (sync)
            {
                options.Station = channel;
                options.Folder = "";
                cursor = 0;
            }

            options.Save();
            if (resume)
                Start(0);
        }

        volatile bool playing;
        volatile string label = "Off";
        volatile int version = 0;
        volatile int level;
        readonly object sync = new object ();
        Thread worker;
        int cursor;
        public bool Playing
        {
            get
            {
                return playing;
            }
        }

        public string Label
        {
            get
            {
                return label;
            }
        }

        public string Folder
        {
            get
            {
                return string.IsNullOrEmpty(options.Folder) ? StationFolder(options.Station) : options.Folder;
            }
        }

        public Radio(Options opt)
        {
            options = opt;
            level = options.MusicLevel;
        }

        public void Volume(int v)
        {
            options.MusicLevel = v;
            level = v;
            options.Save();
        }

        public void Choose(string path)
        {
            Stop();
            options.Folder = path;
            options.Save();
            cursor = 0;
        }

        public void Stop()
        {
            lock (sync)
            {
                version++;
                playing = false;
                label = "Off";
            }
        }

        public void Toggle()
        {
            if (Playing)
                Stop();
            else
                Start(0);
        }

        public void Next()
        {
            Start(1);
        }

        public void Previous()
        {
            Start(-1);
        }

        void Start(int delta)
        {
            lock (sync)
            {
                version++;
                cursor += delta;
                playing = true;
                label = "Tuning…";
                if (worker == null || !worker.IsAlive)
                {
                    worker = new Thread(Play)
                    {
                        IsBackground = true,
                        Name = "Moonleaf radio"
                    };
                    worker.Start();
                }
            }
        }

        static string[] Tracks(string path)
        {
            List<string> paths = new List<string>();
            foreach (string name in Directory.EnumerateFiles(path))
            {
                var ext = Path.GetExtension(name).ToLowerInvariant();
                if (ext == ".mid" || ext == ".midi" || ext == ".wav")
                    paths.Add(name);
                if (paths.Count >= 4096)
                    break;
            }

            paths.Sort(StringComparer.OrdinalIgnoreCase);
            return paths.ToArray();
        }

        void Play()
        {
            while (true)
            {
                int token;
                string path;
                int start;
                lock (sync)
                {
                    if (!playing)
                    {
                        worker = null;
                        return;
                    }

                    token = version;
                    path = Folder;
                    start = cursor;
                }

                string error = "Cannot open folder";
                try
                {
                    var files = Tracks(path);
                    error = files.Length == 0 ? "No playable files" : "No playable tracks";
                    Func<bool> ok = () => playing && version == token;
                    var block = new short[Speaker.Block];
                    int bad = 0, at = files.Length == 0 ? 0 : ((start % files.Length) + files.Length) % files.Length;
                    if (files.Length != 0)
                    {
                        using (var device = new Speaker())
                        {
                            while (ok() && bad < files.Length)
                            {
                                string file = files[at];
                                Score song;
                                try
                                {
                                    song = new Score(file);
                                }
                                catch (Exception)
                                {
                                    bad++;
                                    at = (at + 1) % files.Length;
                                    continue;
                                }

                                bad = 0;
                                lock (sync)
                                {
                                    if (!ok())
                                        break;
                                    cursor = at;
                                    label = Path.GetFileNameWithoutExtension(file);
                                }

                                var synth = new Orchestra(song);
                                while (ok() && synth.Position < song.Frames)
                                {
                                    int n = synth.Render(block, level / 100f);
                                    if (n < block.Length / 2)
                                        Array.Clear(block, n * 2, block.Length - n * 2);
                                    device.Send(block, ok);
                                }

                                at = (at + 1) % files.Length;
                            }

                            if (ok())
                                device.Finish(ok);
                        }
                    }
                }
                catch (DirectoryNotFoundException)
                {
                }
                catch (UnauthorizedAccessException)
                {
                }
                catch (Exception)
                {
                    error = "Audio unavailable";
                }

                lock (sync)
                {
                    if (token == version)
                    {
                        label = error;
                        playing = false;
                    }
                }
            }
        }

        public void Dispose()
        {
            Stop();
            Thread w = worker;
            if (w != null)
                w.Join(450);
        }
    }
}
