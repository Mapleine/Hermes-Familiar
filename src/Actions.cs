using System;

namespace Moonleaf
{
    public partial class Library
    {
        void Cat(bool pet, bool asleep, bool dj, int ambient, bool compact)
        {
            int x = compact ? 165 : 149;
            // The desk, paws and tail root stay put while the head bobs.
            bool kneading = pet && Variant == 4;
            int nod = kneading ? -3 + Wave(6, 1) : dj ? Wave(8, 2) : asleep ? 2 : pet ? -2 : 0;
            int y = 103 + nod;
            int baseY = 106;
            int dyT = asleep ? 0 : Wave(20, 3);
            E(x + (compact ? 3 : 5), baseY + 7, compact ? 14 : 17, 2, deskWood);
            E(x + 3, baseY + 6, compact ? 12 : 15, 1, dk);
            int tx0 = compact ? x + 9 : x + 12, tx1 = compact ? x + 15 : x + 21;
            int tx2 = compact ? x + 16 : x + 24, tx3 = compact ? x + 13 : x + 21;
            int ty1 = baseY - 5;
            int ty2 = baseY - (compact ? 12 : 13) + dyT;
            for (int k = 0; k <= 1; k++)
            {
                int c = k == 0 ? ink : tan;
                int stroke = 6 - k * 2;
                L(tx0 + k, baseY - 1 + k, tx1 + k, ty1 + k, c, stroke);
                L(tx1 + k, ty1 + k, tx2 + k, ty2 + k, c, stroke);
                L(tx2 + k, ty2 + k, tx3 + k, ty2 - 3 + k, c, stroke);
            }
            E(tx3 + 2, ty2 - 1, 2, 2, paper);
            int back = x + (compact ? 5 : 7);
            int width = compact ? 11 : 14;
            O(back, baseY, width, 7, tan);
            E(back, baseY, width - 3, 6, paper);
            E(back + 5, baseY - 2, 4, 3, honey);
            E(x, baseY + 2, 9, 4, paper);
            F(ink, x - 11, y, x - 11, y - 13, x - 4, y - 8, x + 4, y - 8, x + 11, y - 13, x + 11, y);
            F(tan, x - 10, y, x - 10, y - 11, x - 1, y - 5, x + 10, y - 11, x + 10, y);
            O(x, y, 12, 7, paper);
            E(x - 6, y - 5, 4, 4, honey);
            E(x + 6, y - 5, 4, 4, wood);
            E(x, y - 5, 2, 3, paper);
            for (int s = -1; s <= 1; s += 2)
            {
                int a = x + 5 * s;
                if (asleep || kneading || t % 29 < 3 || pet && Variant == 0 || dj && nod > 0)
                {
                    R(a - 2, y, 5, 1, ink);
                    P(a + 2 * s, y - 1, ink);
                }
                else
                {
                    R(a - 1, y - 1, 2, 4, ink);
                    P(a - 1, y - 1, light);
                }
                L(x + 10 * s, y + 2, x + 15 * s, y + 1, tan);
                L(x + 10 * s, y + 3, x + 14 * s, y + 4, tan);
                R(a - 2, y + 3, 3, 1, peach);
                P(x + 9 * s, y - 9, peach);
                if (!kneading)
                {
                    O(a, baseY + 6, 3, 2, paper);
                    P(a + s, baseY + 7, tan);
                }
            }
            P(x, y + 2, dk);
            P(x - 1, y + 3, dk);
            P(x + 1, y + 3, dk);
            if (pet)
            {
                Heart(x + 9, y - 19 + Wave(12, 2), pink);
            }
            if (dj)
            {
                CatDJ(ambient, x, y);
            }
        }

        void Cup(int x, int y)
        {
            O(x + 7, y - 4, 4, 4, white);
            E(x + 7, y - 4, 2, 2, wood);
            O(x, y, 10, 2, lace);
            R(x - 7, y - 1, 15, 2, white);
            O(x, y - 5, 7, 6, glazeLight);
            B(x - 7, y - 9, 15, 6, glaze);
            R(x - 6, y - 7, 12, 5, glaze);
            R(x - 5, y - 6, 1, 4, glazeLight);
            O(x, y - 9, 7, 2, wood, gold);
            R(x - 5, y - 10, 8, 1, honey);
            D(x, y - 4, 2, 2, light);
            // Stagger the wisps and let each curl dissolve at the top.
            for (int i = 0; i < 2; i++)
                for (int j = 0; j < 10; j++)
                {
                    int age = (t + i * 8 + j) % 16;
                    if (age >= 9) continue;
                    int drift = (int)Math.Round(1.5 * Math.Sin((t - j + i * 5) * .46));
                    P(x - 3 + i * 6 + drift, y - 13 - j, j < 6 ? paper : lace);
                }
        }

        void Book(int x, int y, bool turn)
        {
            for (int s = -1; s <= 1; s += 2)
            {
                F(ink, x, y - 15, x + 21 * s, y - 20, x + 25 * s, y - 19, x + 23 * s, y - 1, x + 2 * s, y + 4, x, y + 4);
                F(red, x + s, y - 14, x + 23 * s, y - 18, x + 22 * s, y - 2, x + s, y + 3);
                F(paper, x, y - 15, x + 8 * s, y - 20, x + 22 * s, y - 21, x + 21 * s, y - 17, x, y - 12);
                L(x + s * 2, y - 13, x + s * 20, y - 18, tan);
                L(x + s * 3, y - 10, x + s * 21, y - 14, gold);
                L(x + 3 * s, y, x + 20 * s, y - 4, honey);
                D(x + s * 12, y - 8, 3, 3, dk);
                D(x + s * 12, y - 8, 2, 2, gold);
                Paw(x + 22 * s, y - 8);
            }

            B(x - 2, y - 14, 5, 19, wood);
            R(x - 1, y - 12, 3, 2, gold);
            R(x - 1, y, 3, 2, gold);
            if (turn && t % 22 < 9)
            {
                int v = t % 22, dx = 20 - 5 * v, h = 19 + Math.Min(v, 8 - v) * 2;
                int crest = x + dx / 2 + (4 - v) / 2;
                F(tan, x, y-15, x+dx, y-h, crest, y-h-3, x, y-19);
                F(white, x, y-16, x+dx, y-h-1, crest, y-h-3, x, y-19);
                L(x, y-16, crest, y-h, lace);
                P(crest, y-h-3, light);
            }
        }

        void Sheet(int x, int y, bool music)
        {
            F(dk, x - 17, y - 9, x + 19, y - 9, x + 24, y + 3, x - 23, y + 3);
            F(paper, x - 16, y - 8, x + 18, y - 8, x + 22, y + 2, x - 21, y + 2);
            for (int i = 0; i < 4; i++)
            {
                R(x - 13, y - 6 + i * 2, music ? 28 : i <= t % 24 / 6 ? (i < t % 24 / 6 ? 25 : 4 + 4 * (t % 6)) : 0, 1, music ? tan : wood);
            }

            if (music)
                for (int i = 0; i < 4; i++)
                {
                    E(x - 10 + i * 6, y - 2 - i % 3, 1, 1, ink);
                    R(x - 9 + i * 6, y - 5 - i % 3, 1, 4, ink);
                }
        }

        void Feather(int x, int y)
        {
            L(x, y, x + 18, y - 27, ink, 2);
            L(x + 2, y - 3, x + 18, y - 27, honey);
            F(ink, x + 6, y - 11, x + 8, y - 22, x + 22, y - 32, x + 20, y - 21, x + 14, y - 13);
            F(mint, x + 7, y - 12, x + 9, y - 21, x + 21, y - 30, x + 19, y - 22, x + 14, y - 15);
            L(x + 7, y - 12, x + 19, y - 27, white);
            L(x + 13, y - 17, x + 18, y - 21, leaf);
            L(x + 11, y - 15, x + 15, y - 17, pine);
            R(x + 5, y - 11, 5, 3, gold);
        }

        void Note(int x, int y, int c)
        {
            E(x, y, 3, 2, dk);
            E(x, y, 2, 1, c);
            R(x + 1, y - 10, 2, 10, c);
            L(x + 2, y - 10, x + 7, y - 8, c, 2);
            R(x + 6, y - 7, 2, 3, c);
        }

        void Bubble(int x, int y, Mood m)
        {
            O(x, y, 13, 12, 0xffd198);
            E(x, y - 1, 12, 10, paper);
            D(x - 7, y + 9, 3, 5, ink);
            D(x - 7, y + 8, 2, 5, paper);
            if (m == Mood.Thinking)
            {
                for (int j = 0; j < 3; j++)
                    E(x - 6 + 6 * j, y + (t / 3 % 3 == j ? -2 : 1), 1, 1, wood);
            }
            else if (m == Mood.Approval)
            {
                E(x, y - 4, 5, 4, red);
                E(x, y - 4, 2, 2, paper);
                R(x - 5, y - 3, 6, 4, paper);
                L(x + 3, y - 2, x - 1, y + 1, red, 3);
                R(x - 1, y + 5, 3, 3, red);
            }
            else if (m == Mood.Error)
            {
                R(x - 2, y - 8, 5, 8, red);
                R(x - 1, y, 3, 2, red);
                E(x, y + 5, 2, 2, red);
            }
            else
            {
                R(x - 2, y - 7, 5, 9, leaf);
                F(leaf, x - 7, y - 1, x + 7, y - 1, x, y + 6);
                R(x - 6, y + 7, 13, 2, pine);
            }
        }

        void Keyboard()
        {
            B(60, 105, 58, 14, wood);
            for (int i = 0; i < 11; i++)
            {
                int x = 62 + 5 * i;
                R(x, 107, 4, 10, ((73 + Wave(11,6) - 62) / 5 == i && Wave(6,3) >= 0 || (101 + Wave(14,6) - 62) / 5 == i && Wave(8,3) >= 0) ? gold : white);
                if (i % 7 != 2 && i % 7 != 6)
                    R(x + 3, 107, 3, 6, ink);
            }
        }

        void InkSpillTap(int x, int y, int u)
        {
            // Lift out to the side, tap the hair above the pins, then hold the wink.
            int k = t % 32;
            int lift = Math.Max(0, Math.Min(5, Math.Min(k - 6, 30 - k)));
            int tap = k < 12 ? 0 : k == 12 ? 2 : k == 13 ? 10 : k == 14 ? 8 : k <= 24 ? 6 : k == 25 ? 3 : 0;
            int a = x - 24 - 2 * lift + tap;
            int b = y + 10 + u * (5 - lift) / 5 - 4 * lift;
            Sleeve(a, b, x - 20, 98, 4);
            Paw(a, b);
            if (k >= 13 && k < 19)
            {
                int age = k - 13;
                int fx = a - 1 - age;
                int fy = b - 7 - 2 * age;
                Star(fx, fy, 6 - age, 0xffd251);
                Star(fx - 7 - age, fy + 4, 2, 0xff869a);
                Star(fx + 7, fy - 4, 2, white);
            }
        }

        void SleepingLocks(int x, int y)
        {
            // The roots follow her breathing. The curled tips rest on the desk.
            for (int s = -1; s <= 1; s += 2)
            {
                int a = x + s * 26;
                int tip = a + s * (s < 0 ? 16 : 14);
                F(shade, a - 4 * s, y + 8, a + 5 * s, y, a + 7 * s, 105, a + 10 * s, 110, tip, 109, tip - 2 * s, 113, a + 7 * s, 115, a, 113, a - 5 * s, 108);
                F(hair, a - 2 * s, y + 6, a + 4 * s, y, a + 6 * s, 106, a + 10 * s, 111, tip - 2 * s, 110, a + 9 * s, 113, a + 3 * s, 112, a - 2 * s, 107);
                L(a + 3 * s, y + 4, a + 4 * s, 105, plum);
                L(a + 4 * s, 105, a + 8 * s, 111, plum);
                L(a + 6 * s, 108, a + 8 * s, 110, lilac);
                R(a + 10 * s - 1, 111, 3, 1, plum);
                // A finer lock spills across the cuff.
                L(a - 4 * s, 105, a - 5 * s, 111, shade, 2);
                L(a - 5 * s, 111, a - 2 * s, 114, shade);
                L(a - 3 * s, 104, a - 4 * s, 109, plum);
            }
        }

        public void Draw(Mood m, int frame, int ambient)
        {
            Animate(m, frame, ambient);
            if (m == Mood.Resting) Cup(47, 114);
            Tint();
        }

        private void Animate(Mood m, int frame, int ambient)
        {
            HandsDrawn = 0;
            t = frame + (m == Mood.Delegating && Variant == 1 ? 58 : 0);
            Array.Copy(room, px, px.Length);
            int f = ambient % 36;
            SkyScene(ambient);
            if (!LampOn) Array.Copy(px, skylight, px.Length);
            Star(22, 14, f % 18 < 6 ? 2 : 1, gold);
            Star(154, 14, f % 16 > 9 ? 3 : 1, gold);
            if (!LampOn)
                Shade();
            else if (f % 14 < 7)
                R(29, 86, 8, 1, light);
            bool rest = m == Mood.Resting, done = m == Mood.Complete, err = m == Mood.Error, pet = m == Mood.Pet, tea = m == Mood.Tea;
            int b = Wave(rest ? 18 : 24, 1), u = Wave(12, 2);
            int x = 88 + (err ? Wave(4, 2) : pet ? (Variant == 0 ? 13 : 7) : m == Mood.Thinking ? -4 : m == Mood.Researching ? Wave(24, 3) : m == Mood.Composing ? Wave(14, 3) : 0);
            int y = 76 + b + (rest ? 17 : done ? -Math.Max(0, Wave(14, 7)) : m == Mood.Reading ? 3 : m == Mood.Writing ? 2 : err ? 3 : m == Mood.Composing ? Wave(7, 2) : 0);
            if (err && Variant == 0)
            {
                int tick = t % 32;
                if (tick >= 7 && tick <= 28) x = 88;
                if (tick == 13 || tick == 14) { x += 2; y += tick == 13 ? 4 : 2; }
            }
            if (m == Mood.Hello && Variant == 2)
                y += Math.Max(0, Wave(20, 10));
            int gaze = pet ? 1 : m == Mood.Reading ? (t % 16 / 6) - 1 : m == Mood.Thinking ? -1 : m == Mood.Researching || m == Mood.Approval ? 1 : m == Mood.Idle && t % 40 > 29 ? -1 : 0;
            if (m == Mood.Thinking)
            {
                gaze = Variant == 2 ? Wave(24, 1) : 1;
                y += Wave(28, 2);
                x += Wave(32, 2);
            }

            if (IsComputer(m)) gaze = 1;
            if (m == Mood.Idle && Variant >= 2)
                gaze = 1;
            if (m == Mood.Idle && Variant >= 7)
            {
                x += Wave(24, 2);
                y += t % 48 >= 39 ? -2 : 1;
                gaze = 0;
            }
            if (m == Mood.Idle && Variant == 6)
            {
                gaze = t % 48 >= 36 ? 1 : 0;
                if (t % 48 >= 36)
                    x += 1;
            }
            if (m == Mood.Art)
            {
                gaze = Variant == 2 ? Wave(32, 1) : 1;
                x -= Variant == 2 ? 0 : 6;
                y += Wave(16, 1);
            }
            if (m == Mood.Study || (m == Mood.Idle && Variant == 5))
            {
                y += Variant == 0 ? 2 + Math.Max(0, Wave(48, 2)) : 1;
                gaze = Variant == 0 ? 0 : Variant == 1 ? Wave(32, 1) : 1;
            }
            if (m == Mood.Traveling) gaze = t % 48 < 16 ? -1 : 1;
            Mood expression = m;
            if (m == Mood.Incoming)
            {
                y -= AstraLift() / 4;
                expression = AstraResult == "failed" ? Mood.Error : AstraResult == "" && t < 7 ? Mood.Approval : Mood.Writing;
            }
            if (m == Mood.Delegating)
            {
                x -= 7;
                gaze = t < 18 ? 0 : 1;
                expression = t < 24 ? Mood.Thinking : (t - 22) % 36 < 25 ? Mood.Writing : Mood.Hello;
            }
            if (m == Mood.Compressing) y += Wave(4, 1);
            if (tea && Variant == 3) x -= 7;
            if (m == Mood.Researching && Variant == 4)
                OverloadPose(ref x, ref y, ref gaze, ref expression);
            if (m == Mood.Downloading && Variant < 3)
                DownloadPose(ref x, ref y, ref gaze, ref expression);
            bool extraPose = Variant >= BaseCount(m) && Variant < PoseCount(m);
            bool peek = extraPose && m == Mood.Hello;
            int phase = t%24;
            if (extraPose && rest)
            {
                // Both hands and the sleeper stay behind the desk.
                Paw(72,119);
                Paw(101,119);
                Array.Copy(room, W * (109 + Y), px, W * (109 + Y), W * (H - 109 - Y));
                RadioCabinet(ambient);
                Cat(false,true,false,ambient,false);
                Snores();
                return;
            }
            if (extraPose && m == Mood.Approval && phase < 8) { expression = Mood.Reading; }
            if (pet && Variant == 4 && phase < 15) { expression = Mood.Reading; }
            if (extraPose && m == Mood.Approval) { gaze = phase < 8 ? 1 : 0; }
            if (Variant == 3 && m == Mood.Thinking && phase >= 17) { expression = Mood.Complete; }
            if (Variant == 3 && m == Mood.Researching && phase >= 15 && phase <= 19)
            {
                y += 6-3*Math.Abs(phase-17);
                expression = Mood.Complete;
            }
            if (m == Mood.Thinking && Variant >= 4)
            {
                int j = t % 48;
                gaze = Variant == 5 ? 1 : j < 10 ? -1 : j < 18 ? 1 : 0;
                y -= Math.Max(0, 5 - Math.Abs(j-28)*2);
            }
            if (peek)
            {
                int edge = Math.Min(phase,23-phase);
                y = edge < 3 ? 153 : edge == 3 ? 128 : edge == 4 ? 95 : edge == 5 ? 70 : 76+b;
            }
            Body(x, 90 + (done || peek ? y - 76 : 0));
            Array.Copy(room, W * (109 + Y), px, W * (109 + Y), W * (H - 109 - Y));
            Reaction reaction = ReactionAt(m);
            if (reaction == Reaction.Happy) expression = Mood.Complete;
            Head(x, y, expression, ambient % 31 < 2 || ambient % 83 == 10, gaze, reaction);
            if (peek) Array.Copy(room, W * (109 + Y), px, W * (109 + Y), W * (H - 109 - Y));
            RadioCabinet(ambient);
            if (!rest && (!peek || y < 91))
            {
                Bow(x, y + 24, 1);
                Bow(x, y + 24, -1);
                D(x, y + 24, 4, 5, ink);
                D(x, y + 24, 3, 4, gold);
                D(x, y + 24, 2, 2, jewel);
            }

            Cat(pet, rest, Playing && !pet && !rest && ((ambient / 80) % 3 == 1 || m == Mood.Composing), ambient, IsComputer(m) || m == Mood.Compressing);
            if (!tea && !rest)
                Cup(47, 114);
            if (m == Mood.Delegating)
            {
                Summon(x);
                if (Variant == 1 || t >= 58) Couriers();
                return;
            }
            if (m == Mood.Compressing) { Overclock(x, y); return; }
            if (m == Mood.Researching && Variant == 4) { Overload(t % 48, x, y); return; }
            if (extraPose) { ExtraScene(m, x, y); return; }
            if (m == Mood.Incoming) { StarStrings(x); return; }
            if (m == Mood.Traveling)
            {
                BonVoyage();
                return;
            }
            if (rest && Variant == 3)
            {
                DeepSleep(x, y);
                return;
            }
            if (m == Mood.Composing)
                Headphones(x, y);
            if (m == Mood.Reading || m == Mood.Writing || (m == Mood.Researching && Variant != 2) || (m == Mood.Composing && Variant == 2) || (m == Mood.Thinking && Variant == 2) || (m == Mood.Approval && Variant == 0))
                Glasses(x, y);
            if (m == Mood.Art)
            {
                Studio(x, y);
                return;
            }
            if (m == Mood.Study || (m == Mood.Idle && Variant == 5))
            {
                Study(x, y);
                return;
            }
            if (IsComputer(m))
            {
                Computer(m);
                return;
            }
            if (m == Mood.Downloading)
            {
                Download();
                return;
            }
            if (Variant > 0 && Encore(m, x, y, b, u))
            {
                if (rest) SleepingLocks(x, y);
                return;
            }
            if (m == Mood.Reading)
            {
                Sleeve(65, 104, 63, 108);
                Sleeve(111, 104, 113, 108);
                Book(88, 111 + b, true);
            }
            else if (m == Mood.Writing)
            {
                Sheet(86, 114, false);
                Hand(68, 110, 63, 106);
                int dx = 76 + t % 6 * 4;
                Hand(dx + 7, 103 + t % 24 / 6 * 2, 111, 108);
                Feather(dx, 108 + t % 24 / 6 * 2);
                O(119, 113, 6, 5, pine);
                B(115, 106, 9, 4, ink);
                R(116, 107, 7, 1, mint);
                D(119, 113, 2, 2, gold);
            }
            else if (m == Mood.Researching)
            {
                Sheet(86, 113, false);
                Hand(67, 110, 63, 106);
                int ax = x + 11 + Wave(24, 3), ay = y + Wave(12, 2);
                Hand(ax + 13, ay + 17, 113, 106);
                Lens(ax, ay);
            }
            else if (m == Mood.Composing)
            {
                Keyboard();
                Hand(73 + Wave(11, 6), 104 + Wave(6, 3), 64, 105);
                Hand(101 + Wave(14, 6), 104 + Wave(8, 3), 112, 105);
                for (int i = 0; i < 3; i++)
                {
                    int j = (t + i * 8) % 24;
                    Note((i == 1 ? 44 : 123) + i * 3 + Wave(16, 3), 81 - j * 2, i == 0 ? pink : i == 1 ? gold : mint);
                }
            }
            else if (m == Mood.Thinking)
            {
                Hand(x + 4, y + 16 + u / 2, 107, 106);
                Sleeve(73, 110, 63, 106);
                StarChart();
                Tome(78, 116, 25, 6, red);
            }
            else if (m == Mood.Approval)
            {
                Sleeve(75, 105, 62, 106);
                Sleeve(101, 105, 114, 106);
                B(73, 95 + b, 30, 20, tan);
                B(75, 96 + b, 26, 17, paper, honey);
                L(75, 97 + b, 88, 106 + b, oak);
                L(100, 97 + b, 88, 106 + b, oak);
                O(88, 106 + b, 4, 4, red);
                D(88, 106 + b, 2, 2, gold);
                Paw(74, 108 + b);
                Paw(102, 108 + b);
                Bubble(132, 54 + u, m);
            }
            else if (done)
            {
                Hand(55 + u, y + 5, 64, 100);
                Hand(121 - u, y + 5, 112, 100);
                Tome(75, 116, 27, 6, leaf);
                for (int i = 0; i < 16; i++)
                {
                    int j = (t * 2 + i * 23) % 60;
                    int xx = 34 + (i * 47) % 109;
                    if (i % 4 == 0)
                        Star(xx, 29 + j, 3, light);
                    else
                        R(xx, 19 + j, 2, 3, i % 3 == 0 ? mint : i % 3 == 1 ? pink : gold);
                }

                Heart(88, 32 + u, pink);
                if (PlayingRibbon)
                {
                    int cy=44+Wave(14,2);
                    Bow(132,cy,1);
                    Bow(132,cy,-1);
                    O(132,cy,7,6,0xffd6d7);
                    R(129,cy-1,1,2,ink); R(135,cy-1,1,2,ink);
                    R(128,cy+1,2,1,pink); R(135,cy+1,2,1,pink);
                    P(132,cy+2,red);
                    Heart(142,cy-10,pink);
                }
            }
            else if (err)
            {
                InkSpillTap(x, y, u);
                Hand(x + 24, y + 10 - u, 114, 106);
                Bubble(134, 52 - u, m);
                Sheet(87, 114, false);
                E(96, 111, 9, 3, ink);
                E(88, 113, 4, 2, ink);
                O(107, 111, 5, 5, pine);
                B(101, 108, 5, 7, ink);
            }
            else if (rest)
            {
                // Center the book stack and folded arms under her chin.
                Tome(x - 22, 118, 45, 6, red);
                Tome(x - 20, 112, 41, 6, pine);
                R(x - 12, 111, 3, 9, pink);
                Hand(x - 9, 111, x - 20, 112);
                Hand(x + 9, 111, x + 20, 112);
                SleepingLocks(x, y);
                int age=t%22, r=2+age/3;
                int bx=x+4+r, by=y+11-r/2;
                if (age<17)
                {
                    O(bx,by,r,r,0xb4e0ee,0x6489ad);
                    E(bx-2,by-2,1,1,white);
                    P(bx+2,by+1,white);
                }
                else
                {
                    Heart(x+14,by-(age-17)*3,pink);
                    Star(x+5,by-4,1,white);
                    Star(x+23,by,2,light);
                }
            }
            else if (tea)
            {
                int yy = 98 + Math.Max(0, Wave(24, 9));
                Hand(77, yy - 3, 64, 108);
                Hand(98, yy - 3, 111, 108);
                Cup(87, yy);
            }
            else if (pet)
            {
                Hand(80, 110, 76, 106);
                // Bend the elbow and turn the cuff as she strokes the calico's ear.
                int patX = 143 + Wave(10, 2);
                int patY = 92 + Wave(10, 1);
                Sleeve(patX, patY, 124, 101, 5);
                L(patX - 7, patY - 1, patX, patY + 5, pine, 3);
                L(patX - 7, patY - 1, patX, patY + 5, mint);
                D(patX - 5, patY + 2, 1, 2, gold);
                Paw(patX, patY);
            }
            else if (m == Mood.Hello)
            {
                Hand(70, 110, 63, 106);
                Hand(119 + Wave(6, 5), 81 + u, 111, 105);
                Heart(131, 58 - t % 12, pink);
                Heart(49, 69 - t % 12, pink);
            }
            else
            {
                Hand(74, 109 + b, 64, 106);
                Hand(102, 109 + b, 111, 106);
                Tome(77, 116, 23, 6, red);
                R(94, 112, 2, 6, pink);
            }
        }
    }
}

