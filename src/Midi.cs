using System;
using System.IO;
using System.Collections.Generic;

namespace Moonleaf
{
    // Standard MIDI file reader and a small, self-contained stereo wavetable instrument.
    // Only note, tempo, program and controller data are interpreted.
    internal class Score
    {
        internal const int Rate = 24000;
        internal class Msg
        {
            internal int time, order, op, key, value;
        }

        internal List<Msg> events = new List<Msg>();
        internal int Frames;
        int pos, end;
        internal short[] Recording;
        internal readonly float Trim = 1f;
        byte[] bytes;
        int B()
        {
            if (pos >= end)
                throw new InvalidDataException();
            return bytes[pos++];
        }

        int Word()
        {
            return B() * 256 + B();
        }

        int Long()
        {
            return checked(Word() * 65536 + Word());
        }

        int Var()
        {
            int val = 0;
            for (int i = 0; i < 4; i++)
            {
                int b = B();
                val = (val << 7) + (b & 127);
                if (b < 128)
                    return val;
            }

            throw new InvalidDataException();
        }

        void Skip(int n)
        {
            if (n < 0 || n > end - pos)
                throw new InvalidDataException();
            pos += n;
        }

        internal Score(string path)
        {
            // Match the outlying arrangements to the rest of the set without
            // rewriting velocities, expression curves or the original MIDI.
            if (Path.GetFileName(Path.GetDirectoryName(path)) == "Endless Fantasy")
            {
                switch (Path.GetFileName(path))
                {
                    case "02 - Azure Meridian.mid": Trim = .54f; break;
                    case "04 - Crimson Vanguard.mid": Trim = .40f; break;
                    case "06 - A Light Left On.mid": Trim = 1.30f; break;
                }
            }
            using (var f = File.OpenRead(path))
            {
                if (f.Length > 8 * 1024 * 1024)
                    throw new InvalidDataException();
                using (var r = new BinaryReader(f))
                    bytes = r.ReadBytes((int)f.Length);
            }

            end = bytes.Length;
            // The one recorded cut uses canonical stereo PCM, no metadata chunks.
            if (Path.GetExtension(path).Equals(".wav", StringComparison.OrdinalIgnoreCase))
            {
                using (var r = new BinaryReader(new MemoryStream(bytes)))
                {
                    if (end <= 44 || (end - 44) % 4 != 0 || r.ReadInt32() != 0x46464952 ||
                        r.ReadInt32() != end - 8 || r.ReadInt32() != 0x45564157 ||
                        r.ReadInt32() != 0x20746d66 || r.ReadInt32() != 16 ||
                        r.ReadInt16() != 1 || r.ReadInt16() != 2 || r.ReadInt32() != Rate ||
                        r.ReadInt32() != Rate * 4 || r.ReadInt16() != 4 || r.ReadInt16() != 16 ||
                        r.ReadInt32() != 0x61746164 || r.ReadInt32() != end - 44)
                        throw new InvalidDataException();
                }
                Frames = (end - 44) / 4;
                Recording = new short[Frames * 2];
                Buffer.BlockCopy(bytes, 44, Recording, 0, end - 44);
                bytes = null;
                return;
            }
            if (Long() != 0x4d546864)
                throw new InvalidDataException();
            int header = Long(), kind = Word(), tracks = Word(), division = Word();
            if (kind > 1 || tracks < 1 || tracks > 256 || division == 0 || division > 32767)
                throw new InvalidDataException();
            Skip(header - 6);
            int finish = 0;
            bool music = false;
            for (int track = 0; track < tracks; track++)
            {
                end = bytes.Length;
                if (Long() != 0x4d54726b)
                    throw new InvalidDataException();
                int size = Long();
                if (size > end - pos)
                    throw new InvalidDataException();
                end = pos + size;
                int tick = 0, status = 0;
                while (pos < end)
                {
                    tick = checked(tick + Var());
                    int first = B();
                    if (first == 255)
                    {
                        int type = B(), len = Var();
                        if (type == 81 && len == 3)
                        {
                            int tempo = (B() << 16) + Word();
                            if (tempo > 0)
                                Add(tick, 255, 0, tempo);
                        }
                        else
                            Skip(len);
                        if (type == 47)
                        {
                            pos = end;
                            break;
                        }

                        continue;
                    }

                    if (first == 240 || first == 247)
                    {
                        Skip(Var());
                        status = 0;
                        continue;
                    }

                    if (first >= 128)
                    {
                        status = first;
                        first = B();
                    }

                    if (status < 128 || status >= 240 || first >= 128)
                        throw new InvalidDataException();
                    int k = status & 240, b = (k == 192 || k == 208) ? 0 : B();
                    if (b >= 128)
                        throw new InvalidDataException();
                    Add(tick, status, first, b);
                    if (k == 144 && b > 0)
                        music = true;
                }

                finish = Math.Max(finish, tick);
            }

            if (!music)
                throw new InvalidDataException();
            bytes = null;
            events.Sort(delegate (Msg x, Msg y)
            {
                return x.time != y.time ? x.time.CompareTo(y.time) : x.order.CompareTo(y.order);
            });
            double at = 0, tickSize = Rate * .5 / division;
            int last = 0;
            foreach (var e in events)
            {
                at += (e.time - last) * tickSize;
                last = e.time;
                if (at > Rate * 3600.0)
                    throw new InvalidDataException();
                e.time = (int)at;
                if (e.op == 255)
                    tickSize = Rate * (double)e.value / 1000000.0 / division;
            }

            at += (finish - last) * tickSize;
            if (at > Rate * 3600.0)
                throw new InvalidDataException();
            Frames = (int)at + Rate;
        }

        void Add(int time, int op, int key, int value)
        {
            if (events.Count >= 300000)
                throw new InvalidDataException();
            events.Add(new Msg { time = time, order = events.Count, op = op, key = key, value = value });
        }
    }

    internal class Orchestra
    {
        const int rate = Score.Rate;
        const double pi = Math.PI;
        static float[][] tables = MakeTables();
        static float[][] MakeTables()
        {
            var all = new float[11][];
            for (int j = 0; j < all.Length; j++)
            {
                var ar = all[j] = new float[2048];
                for (int i = 0; i < ar.Length; i++)
                {
                    double p = i * 2 * pi / ar.Length, v = Math.Sin(p);
                    switch (j)
                    {
                        case 0:
                            v += .4 * Math.Sin(2 * p) + .18 * Math.Sin(3 * p) + .07 * Math.Sin(4 * p);
                            break;
                        case 1:
                            v += .24 * Math.Sin(2 * p) + .15 * Math.Sin(4 * p) + .06 * Math.Sin(7 * p);
                            break;
                        case 2:
                            v += .16 * Math.Sin(2 * p) - .08 * Math.Sin(3 * p);
                            break;
                        case 3:
                            v += .28 * Math.Sin(3 * p) + .12 * Math.Sin(5 * p) + .04 * Math.Sin(7 * p);
                            break;
                        case 4:
                            v += .34 * Math.Sin(2 * p) + .21 * Math.Sin(3 * p) + .17 * Math.Sin(4 * p) + .11 * Math.Sin(5 * p) + .065 * Math.Sin(6 * p);
                            break;
                        case 5:
                            v += .24 * Math.Sin(2 * p) + .38 * Math.Sin(3 * p) + .09 * Math.Sin(5 * p);
                            break;
                        case 6:
                            v += .46 * Math.Sin(2 * p) + .16 * Math.Sin(3 * p);
                            break;
                        case 7:
                            v += .13 * Math.Sin(2 * p) + .065 * Math.Sin(3 * p);
                            break;
                        case 8:
                            v += .06 * Math.Sin(2 * p);
                            break;
                        case 9:
                            v += .29 * Math.Sin(3 * p) - .1 * Math.Sin(5 * p);
                            break;
                        case 10:
                            v += .085 * Math.Sin(3 * p);
                            break;
                    }

                    ar[i] = (float)v;
                }
            }

            return all;
        }

        class Channel
        {
            internal int patch;
            internal float level = .8f, expression = 1, pan = .5f, bend = 1;
            internal bool hold;
        }

        class Voice
        {
            internal int ch, key, group, patch;
            internal float[] wave;
            internal float left, right, phase, step, attack, weight, env, loss, release, drift;
            internal bool held, released;
        }

        readonly List<Voice> voices = new List<Voice>();
        readonly Channel[] channels = new Channel[16];
        readonly float[] echoL = new float[4753], echoR = new float[6449];
        int writeL, writeR;
        Score song;
        int pos, index;
        uint seed = 329;
        internal int Position
        {
            get
            {
                return pos;
            }
        }

        internal Orchestra(Score score)
        {
            song = score;
            for (int j = 0; j < 16; j++)
                channels[j] = new Channel();
        }

        void Handle(Score.Msg m)
        {
            if (m.op == 255)
                return;
            int ch = m.op & 15, k = m.op & 240, n = m.key, v = m.value;
            var c = channels[ch];
            if (k == 192)
            {
                c.patch = n;
                return;
            }

            if (k == 224)
            {
                c.bend = (float)Math.Pow(2, (v * 128 + n - 8192) / 49152.0);
                return;
            }

            if (k == 176)
            {
                if (n == 7)
                    c.level = v / 127f;
                if (n == 10)
                    c.pan = v / 127f;
                if (n == 11)
                    c.expression = v / 127f;
                if (n == 64)
                    c.hold = v >= 64;
                foreach (var q in voices)
                    if (q.ch == ch && (n == 120 || n == 123 || n == 64 && !c.hold && q.held))
                        q.released = true;
                return;
            }

            if (k == 128 || k == 144 && v == 0)
            {
                if (ch == 9)
                    return;
                foreach (var q in voices)
                    if (q.ch == ch && q.key == n && !q.released && !q.held)
                    {
                        if (c.hold)
                            q.held = true;
                        else
                            q.released = true;
                        break;
                    }

                return;
            }

            if (k != 144)
                return;
            int p = c.patch, g = p < 8 ? 0 : p < 16 ? 1 : p < 24 ? 3 : p < 32 ? 5 : p < 40 ? 2 : p == 45 || p == 46 ? 6 : p < 48 ? 4 : p < 56 ? 4 : p < 64 ? 5 : p < 72 ? 3 : p < 80 ? 7 : p < 88 ? 9 : 7;
            if (ch == 9)
                g = (n == 35 || n == 36) ? 8 : n == 81 ? 10 : 9;
            if (voices.Count >= 48)
                voices.RemoveAt(0);
            float pitch = (float)(440 * Math.Pow(2, (n - 69) / 12.0));
            if (g == 8)
                pitch = 133;
            if (ch == 9 && g == 10)
                pitch = 1800;
            if (pitch > 3300 && ch != 9)
                g = 10;
            float speed = 2048 * pitch / rate;
            float gain = .158f * (float)Math.Pow(v / 100f, 1.30) * (ch == 9 ? .68f : g == 4 ? .52f : g == 1 ? .89f : g == 2 ? 1.04f : .89f);
            float on = g == 4 ? .09f : g == 7 || g == 3 ? .023f : g == 8 ? .005f : .009f;
            float decay = ch == 9 ? (g == 8 ? .089f : g == 10 ? .14f : .039f) : g == 4 || g == 3 || g == 7 || g == 9 ? 4.1f : g == 1 ? .37f : g == 6 ? .18f : g == 5 ? .44f : g == 2 ? .55f : .58f;
            var voice = new Voice
            {
                ch = ch,
                key = n,
                group = g,
                patch = c.patch,
                step = speed,
                wave = tables[g],
                attack = 1 / (on * rate),
                weight = 1,
                left = gain * (float)Math.Sqrt(1 - c.pan),
                right = gain * (float)Math.Sqrt(c.pan),
                loss = (float)Math.Exp(-1 / (decay * rate)),
                release = (float)Math.Exp(-1 / ((g == 4 ? .125 : g == 1 ? .097 : g == 2 ? .027 : .052) * rate))
            };
            voices.Add(voice);
        }

        internal int Render(short[] pcm, float volume)
        {
            int frames = Math.Min(pcm.Length / 2, song.Frames - pos);
            int offset = 0;
            while (offset < frames)
            {
                while (index < song.events.Count && song.events[index].time <= pos)
                    Handle(song.events[index++]);
                int n = Math.Min(128, frames - offset);
                if (index < song.events.Count)
                    n = Math.Min(n, song.events[index].time - pos);
                Array.Clear(left, 0, n);
                Array.Clear(right, 0, n);
                // Feed the recording into the same cross-delay, fade and limiter.
                if (song.Recording != null)
                {
                    const float trim = .29f / 32768;
                    for (int i = 0; i < n; i++)
                    {
                        left[i] = song.Recording[2 * (pos + i)] * trim;
                        right[i] = song.Recording[2 * (pos + i) + 1] * trim;
                    }
                }
                for (int j = voices.Count - 1; j >= 0; j--)
                {
                    var q = voices[j];
                    var c = channels[q.ch];
                    float gain = c.level * c.expression, step = q.step * c.bend;
                    if (q.group == 4 || q.group == 7 || q.group == 3)
                        step *= 1 + .0028f * (float)Math.Sin(.00126 * pos + q.key);
                    float mul = q.released ? q.release : q.loss;
                    for (int i = 0; i < n; i++)
                    {
                        if (q.env < 1)
                            q.env = Math.Min(1, q.env + q.attack);
                        float w = q.wave[(int)q.phase & 2047];
                        q.phase += step;
                        q.weight *= mul;
                        if (q.group == 8)
                        {
                            step = Math.Max(4.4f, step * .9991f);
                            q.step = step;
                        }

                        if (q.ch == 9 && q.group == 9)
                        {
                            seed = unchecked(seed * 1664525 + 1013904223);
                            float noise = seed / 2147483648f - 1;
                            q.drift += .43f * (noise - q.drift);
                            w = q.key == 37 || q.key == 38 ? q.drift * 1.15f + .18f * w : (noise - q.drift) * .46f;
                        }

                        if (q.ch != 9)
                        {
                            // Extra colors for the travel and dance stations. Keeping the
                            // partials on note phase gives them a gentle, repeatable attack.
                            // Fast-decaying phase modulation for slap bass, glass keys and brass.
                            if (q.patch == 39 || q.patch == 4 || q.patch == 62 || q.patch == 82)
                            {
                                float ratio = q.patch == 4 ? 3 : q.patch == 62 ? 1 : 2;
                                float depth = q.patch == 39 ? 640 : q.patch == 4 ? 365 : 295;
                                q.drift += (1-q.drift) * (q.patch == 39 ? .00088f : .00039f);
                                float phase = q.phase + (.14f + 1-q.drift) * depth * tables[10][(int)(q.phase*ratio)&2047];
                                w = .35f*w + .72f*tables[10][(int)phase&2047];
                            }
                            if (q.patch == 81)
                                w = .72f * w + .38f * tables[4][(int)(q.phase * 1.005f) & 2047] + .18f * tables[10][(int)(q.phase * 2.004f) & 2047];
                            if (q.patch == 80)
                                w = .74f * w + .31f * tables[3][(int)(q.phase * .997f) & 2047];
                            if (q.patch == 38)
                                w = .94f * w + .35f * q.weight * tables[5][(int)(q.phase * 2.001f) & 2047];
                            if (q.patch == 30)
                                w = .78f * w + .37f * tables[4][(int)(q.phase * 1.003f) & 2047];
                            if (q.patch == 5)
                                w += .41f * q.weight * tables[10][(int)(q.phase * 3.013f) & 2047];
                            if (q.patch == 60)
                                w = .76f * w + .38f * tables[4][(int)(q.phase * .997f) & 2047];
                        }

                        if (q.group == 1)
                            w += .34f * q.weight * tables[10][(int)(q.phase * 2.012f) & 2047] + .19f * q.weight * tables[10][(int)(q.phase * 4.13f) & 2047];
                        if (q.group == 5)
                            w += .23f * q.weight * tables[10][(int)(q.phase * 2.003f) & 2047];
                        if (q.group == 4)
                            w = .65f * w + .35f * q.wave[(int)(q.phase * 1.0037f) & 2047];
                        w *= gain * q.env * q.weight;
                        left[i] += w * q.left;
                        right[i] += w * q.right;
                    }

                    if (q.weight < .0006f)
                        voices.RemoveAt(j);
                }

                for (int i = 0; i < n; i++)
                {
                    float dl = echoL[writeL], dr = echoR[writeR];
                    echoL[writeL] = right[i] + .27f * dr;
                    echoR[writeR] = left[i] + .31f * dl;
                    if (++writeL == echoL.Length)
                        writeL = 0;
                    if (++writeR == echoR.Length)
                        writeR = 0;
                    float amp = volume * song.Trim * Math.Min(1f, (song.Frames - pos - i) / (rate * .55f));
                    pcm[2 * (offset + i)] = Limit((left[i] + .19f * dl + .08f * dr) * amp);
                    pcm[2 * (offset + i) + 1] = Limit((right[i] + .19f * dr + .08f * dl) * amp);
                }

                offset += n;
                pos += n;
            }

            return frames;
        }

        readonly float[] left = new float[128], right = new float[128];
        static short Limit(float sample)
        {
            return (short)(30000 * sample / (1 + .8f * Math.Abs(sample)));
        }
    }
}
