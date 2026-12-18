using System;

namespace Moonleaf
{
    public partial class Library
    {
        static readonly int[] Fringe = { -8, -8, -8, -8, -8, -10, -10, -10, -11, -10, -10, -10, -10, -10, -10, -10, -9, -9, -7, -7, -7, -7, -7, -9, -8, -8, -8, -9, -9, -10, -10, -10, -10, -10, -11, -10, -10, -10, -10, -10, -8, -8, -8 };
        const int hair = 0x221d39, shade = 0x15142b, plum = 0x3e355c, lilac = 0x71608c, shine = 0xb5a4c7, skin = 0xffdfbd, peach = 0xf8ac8c, rose = 0xce696e, silk = 0xfff3dd, lace = 0xe1b4ae;
        int t;
        int Wave(double p, int a)
        {
            return (int)Math.Round(a * Math.Sin(2 * Math.PI * t / p));
        }

        void Eye(int x, int y, int s, Mood m, int gaze, bool blink)
        {
            if (m == Mood.Error)
            {
                L(x + 4 * s, y - 4, x - 3 * s, y, ink, 2);
                L(x - 3 * s, y, x + 4 * s, y + 4, ink, 2);
                R(x + s * 5, y + 4, 2, 4, 0x61bcd1);
                P(x + s * 5, y + 5, white);
                return;
            }

            if (m == Mood.Complete || m == Mood.Hello || m == Mood.Pet || m == Mood.Idle && Variant == 6 && t % 48 >= 40)
            {
                L(x - 4, y + 1, x - 1, y - 2, ink, 2);
                L(x, y - 2, x + 4, y + 1, ink, 2);
                P(x + 6 * s, y, ink);
                return;
            }

            if (blink || m == Mood.Resting)
            {
                L(x - 4, y + 1, x - 1, y + 2, ink);
                L(x, y + 2, x + 4, y + 1, ink);
                R(x - 3, y + 1, 7, 1, ink);
                L(x + 3 * s, y + 1, x + 6 * s, y, ink);
                return;
            }

            int v = m == Mood.Reading || m == Mood.Writing ? 2 : m == Mood.Thinking ? -1 : 0;
            E(x, y + 1, 5, 6, white);
            E(x + gaze, y + v, 4, 6, ink);
            E(x + gaze, y + 1 + v, 3, 5, 0x813c49);
            E(x + gaze, y + 3 + v, 3, 3, 0xda7145);
            E(x + gaze, y + 4 + v, 2, 1, gold);
            E(x + gaze, y + v, 2, 3, 0x41223c);
            R(x - 4, y - 5 + Math.Max(0, v), 9, 2, ink);
            R(x - 3, y - 6 + Math.Max(0, v), 7, 1, ink);
            L(x + 3 * s, y - 4 + Math.Max(0, v), x + 6 * s, y - 4 + Math.Max(0, v), shade, 2);
            L(x + 4 * s, y - 4 + Math.Max(0, v), x + 7 * s, y - 6 + Math.Max(0, v), shade);
            R(x - 2 + gaze, y - 3 + v, 3, 3, white);
            P(x - 1 + gaze, y + v, light);
            R(x + 2 + gaze, y + 2 + v, 2, 2, white);
        }

        void Bow(int x, int y, int s)
        {
            F(ink, x, y, x + 7 * s, y - 7, x + 10 * s, y - 6, x + 9 * s, y + 3, x + 5 * s, y + 4, x + 9 * s, y + 11, x + 4 * s, y + 10, x, y + 14, x - 1 * s, y + 3);
            F(ribbon, x, y, x + 7 * s, y - 5, x + 9 * s, y - 5, x + 8 * s, y + 2, x, y + 2, x + 7 * s, y + 9, x + 4 * s, y + 8, x + s, y + 11);
            L(x + 2 * s, y - 1, x + 7 * s, y - 4, ribbonLight);
            L(x + 2 * s, y, x + 6 * s, y, ribbonShade);
        }

        void Head(int x, int y, Mood m, bool blink, int gaze)
        {
            // y is the eye line
            O(x, y - 7, 32, 31, shade, ink);
            E(x, y - 9, 31, 28, hair);
            for (int s = -1; s <= 1; s += 2)
            {
                F(shade, x + s * 31, y - 11, x + s * 34, y + 12, x + s * 37, y + 15, x + s * 39, y + 11, x + s * 39, y + 18, x + s * 34, y + 24, x + s * 16, y + 24, x + s * 13, y - 6);
                E(x + s * 25, y + 12, 9, 12, hair);
                L(x + 32 * s, y + 4, x + 34 * s, y + 16, plum, 2);
                L(x + 34 * s, y + 17, x + 37 * s, y + 16, lilac);
            }

            E(x, y + 1, 25, 20, ink);
            E(x, y + 1, 24, 19, peach);
            E(x, y + 3, 23, 16, skin);
            for (int s = -1; s <= 1; s += 2)
            {
                O(x + s * 23, y + 5, 4, 5, peach);
                E(x + s * 22, y + 5, 3, 4, skin);
                E(x + s * 24, y + 6, 1, 2, rose);
                E(x + s * 16, y + 7, 5, 2, 0xffaf97);
                R(x + s * 16 - 3, y + 7, 7, 1, 0xff9589);
                for (int i = -2; i < 4; i += 3)
                    L(x + s * 16 + i, y + 6, x + s * 16 + i - 1, y + 8, 0xf47f7d);
                Eye(x + s * 11, y, s, m, gaze, blink);
            }

            if (m == Mood.Approval || m == Mood.Downloading || m == Mood.Resting || m == Mood.Idle && Variant == 4 && t % 24 < 9)
                O(x, y + 10, 2, 2, rose, 0x963c4b);
            else if (m == Mood.Error)
            {
                L(x - 3, y + 12, x, y + 10, 0x60283e);
                L(x, y + 10, x + 3, y + 12, 0x60283e);
            }
            else if (m == Mood.Hello || m == Mood.Complete || m == Mood.Composing && t % 10 < 5)
            {
                E(x, y + 10, 3, 3, 0x60283e);
                R(x - 2, y + 11, 5, 2, 0xff7d88);
                R(x - 3, y + 7, 7, 1, skin);
            }
            else
            {
                R(x - 1, y + 11, 3, 1, 0x9e4a4c);
                P(x - 2, y + 10, 0x60283e);
                P(x + 2, y + 10, 0x60283e);
            }

            // swept white hairband & glossy blunt fringe
            E(x, y - 22, 25, 14, plum);
            E(x, y - 20, 27, 13, hair);
            for (int j = -36; j <= -10; j++)
            {
                int a = (int)(26.7 * Math.Sqrt(Math.Max(0, 1 - Math.Pow((j + 9) / 27.3, 2))));
                R(x - a, y + j, 2 * a + 1, 1, hair);
            }

            for (int s = -1; s <= 1; s += 2)
            {
                F(shade, x + s * 20, y - 22, x + s * 30, y - 12, x + s * 27, y + 13, x + s * 25, y + 18, x + s * 16, y + 21, x + s * 21, y + 12, x + s * 20, y - 6);
                F(hair, x + s * 22, y - 23, x + s * 29, y - 12, x + s * 26, y + 12, x + s * 21, y + 17, x + s * 23, y + 9);
                L(x + s * 27, y - 6, x + s * 25, y + 9, plum);
                L(x + s * 25, y + 10, x + s * 23, y + 14, lilac);
            }

            // collar of bangs
            E(x - 1, y - 17, 25, 9, shade);
            for (int i = -22; i <= 20; i++)
            {
                int yy = Fringe[i + 22];
                R(x + i, y - 20, 1, 21 + yy, hair);
                P(x + i, y + yy + 1, shade);
            }

            for (int s = -1; s <= 1; s += 2)
            {
                L(x + s * 3, y - 35, x + s * 12, y - 32, plum, 2);
                L(x + s * 13, y - 31, x + s * 19, y - 25, plum);
                L(x + s * 20, y - 24, x + s * 24, y - 15, plum, 2);
                L(x + s * 7, y - 25, x + s * 10, y - 12, plum);
                L(x + s * 12, y - 19, x + s * 15, y - 9, plum);
            }

            for (int i = -23; i <= 22; i++)
            {
                int a = y - 16 + (i * i) / 150;
                int k = (i + 30) % 9;
                if (k != 4)
                {
                    R(x + i, a - 1, 1, 3 + (k % 2), plum);
                    if (k < 3 || k > 5)
                        R(x + i, a, 1, k == 1 ? 3 : 2, lilac);
                }
            }

            for (int i = -21; i < 21; i += 9)
            {
                L(x + i, y - 15 + i * i / 150, x + i + 2, y - 17 + i * i / 150, shine);
                P(x + i + 2, y - 17 + i * i / 150, white);
            }

            for (int j = -36; j < -9; j++)
            {
                int a = (int)(26 * Math.Sqrt(1 - Math.Pow((j + 9) / 27.1, 2)));
                int b = (int)(23 * Math.Sqrt(1 - Math.Pow((j + 9) / 27.1, 2)));
                R(x + a - 2, y + j, 5, 1, lace);
                R(x + a - 2, y + j, 3, 1, white);
                R(x - b - 4, y + j, 3, 1, lace);
                R(x - b - 3, y + j, 2, 1, white);
            }

            R(x - 4, y - 36, 10, 1, paper);
            R(x - 2, y - 37, 6, 1, white);
            // asymmetrical garnet bow with a dangling star
            Bow(x + 26, y - 10, 1);
            Bow(x + 26, y - 10, -1);
            D(x + 26, y - 10, 5, 6, ink);
            D(x + 26, y - 10, 4, 5, gold);
            D(x + 26, y - 10, 2, 3, jewel);
            P(x + 25, y - 11, white);
            L(x + 30, y - 7, x + 30, y + 2, tan);
            Star(x + 30, y + 3, 3, gold);
            L(x - 26, y - 7, x - 20, y - 10, gold, 2);
            L(x - 26, y - 3, x - 21, y - 6, tan);
        }

        void Body(int x, int y)
        {
            O(x, y + 17, 22, 18, jacket);
            O(x, y + 18, 18, 16, vest);
            for (int s = -1; s <= 1; s += 2)
            {
                F(ink, x, y + 6, x + 12 * s, y, x + 18 * s, y + 7, x + 8 * s, y + 15, x, y + 11);
                F(blouse, x + s, y + 7, x + 12 * s, y + 2, x + 16 * s, y + 7, x + 8 * s, y + 13, x + s, y + 10);
                Bow(x, y + 10, s);
            }

            D(x, y + 10, 4, 5, dk);
            D(x, y + 10, 3, 4, gold);
            D(x, y + 10, 1, 2, jewel);
        }

        void Hand(int x, int y, int bx, int by)
        {
            Sleeve(x, y, bx, by);
            Paw(x, y);
        }

        void Sleeve(int x, int y, int bx, int by)
        {
            // A single taper from the shoulder through a gently flexed elbow.
            // Paint each entire layer before the next, without a joint contour.
            int sign = bx < 88 ? -1 : 1;
            double ax = bx - 3 * sign, ay = by - 3;
            int steps = (int)Math.Max(8, Math.Abs(x - ax) + Math.Abs(y - ay));
            for (int layer = 0; layer < 3; layer++)
            {
                for (int i = 0; i <= steps; i++)
                {
                    double k = i / (double)steps, curve = 4 * k * (1 - k);
                    int u = (int)Math.Round(ax + (x - ax) * k + sign * curve * 2);
                    int v = (int)Math.Round(ay + (y - ay) * k + curve * 2);
                    int r = (k < .56 ? 6 : 5) - layer;
                    E(u, v - (layer == 2 ? 1 : 0), r, r, layer == 0 ? ink : layer == 1 ? hem : blouse);
                }
            }

            int cx = x + (int)Math.Round((ax - x) * .18), cy = y + (int)Math.Round((ay - y) * .18);
            E(cx, cy, 5, 4, jacket);
            R(cx - 3, cy + 3, 6, 1, gold);
        }

        internal int HandsDrawn;
        void Paw(int x, int y)
        {
            HandsDrawn++;
            O(x, y, 5, 4, peach);
            E(x, y - 1, 4, 2, skin);
            R(x - 2, y - 3, 4, 1, silk);
            P(x + 2, y + 1, rose);
            P(x - 1, y + 1, rose);
        }
    }
}
