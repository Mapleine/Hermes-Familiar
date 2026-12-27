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

        enum Reaction { Standard, Hearts, Stars, Dizzy, Wink, Happy, Wide, Squeeze }

        // Choose the accent from the actual scene before a pose borrows another mood.
        Reaction ReactionAt(Mood scene)
        {
            if (scene == Mood.Incoming) return AstraReaction();
            int k = t % 32;
            if (scene == Mood.Thinking && Variant == 3 && t%24 >= 0 && t%24 < 17) return Reaction.Wide;
            if (scene == Mood.Researching && Variant == 3 && t%24 >= 0 && t%24 < 15) return Reaction.Squeeze;
            if (scene == Mood.Thinking && Variant == 4 && t%48 >= 16 && t%48 < 23) return Reaction.Squeeze;
            if (scene == Mood.Thinking && Variant == 4 && t%48 >= 27 && t%48 < 37) return Reaction.Stars;
            if (scene == Mood.Thinking && Variant == 5 && t%48 >= 18 && t%48 < 27) return Reaction.Wide;
            if (scene == Mood.Thinking && Variant == 5 && t%48 >= 27 && t%48 < 38) return Reaction.Happy;
            if (scene == Mood.Thinking && Variant == 2 && t%48 >= 29 && t%48 < 36) return Reaction.Wide;
            if (scene == Mood.Researching && Variant == 4 && t%48 >= 12 && t%48 < 20) return Reaction.Wide;
            if (scene == Mood.Writing && Variant == 1 && t%48 >= 32 && t%48 < 39) return Reaction.Squeeze;
            if (scene == Mood.Reading && Variant == 2 && t%48 >= 30 && t%48 < 39) return Reaction.Stars;
            if (scene == Mood.Pet && Variant == 2 && t%48 >= 26 && t%48 < 35) return Reaction.Hearts;
            if (scene == Mood.Tea && Variant == 1 && t%48 >= 14 && t%48 < 21) return Reaction.Happy;
            if (scene == Mood.Composing && Variant == 2 && t%48 >= 17 && t%48 < 23) return Reaction.Squeeze;
            if (scene == Mood.Error)
            {
                if (Variant == 0 && k >= 15 && k < 26) return Reaction.Wink;
                if (Variant == 1 && k >= 7 && k < 23) return Reaction.Dizzy;
            }
            if (scene == Mood.Hello && Variant == 1 && t % 24 >= 8 && t % 24 < 17) return Reaction.Wink;
            if (scene == Mood.Pet && Variant == 0 && k >= 8 && k < 19) return Reaction.Hearts;
            if (scene == Mood.Tea && Variant == 2 && k >= 2 && k < 10) return Reaction.Hearts;
            if (scene == Mood.Complete && k >= 5 && k < 15)
            {
                if (Variant == 1) return Reaction.Stars;
                if (Variant == 2) return Reaction.Hearts;
            }
            if (scene == Mood.Thinking && Variant == 1 && t % 24 >= 9 && t % 24 < 18) return Reaction.Stars;
            if (scene == Mood.Downloading && Variant == 0 && t%48 >= 32 && t%48 < 43) return Reaction.Hearts;
            if (scene == Mood.Downloading && Variant == 2 && t % 48 >= 32 && t % 48 < 40) return Reaction.Stars;
            if (scene == Mood.Delegating && t >= 19 && t < 25) return Reaction.Stars;
            if (scene == Mood.Idle && Variant == 7)
            {
                if (t % 48 >= 39) return Reaction.Happy;
                if (t % 48 >= 23 && t % 48 < 29) return Reaction.Stars;
            }
            if (scene == Mood.Idle && Variant == 8 && t % 48 >= 42) return Reaction.Hearts;
            if (scene == Mood.Idle && Variant == 9 && t % 48 >= 40) return Reaction.Wink;
            if (scene == Mood.Traveling && t % 48 >= 28 && t % 48 < 38) return Reaction.Happy;
            if (scene == Mood.Delegating && t >= 58 && (t - 22) % 36 >= 29) return Reaction.Wink;
            return Reaction.Standard;
        }

        void HeartEye(int x, int y, int s)
        {
            // Two rounded lobes, a cherry-red edge and a soft pink tip.
            for (int i = 0; i <= 5; i++)
            {
                R(x - 5 + i, y + i, 11 - 2 * i, 1, 0x842944);
            }
            E(x - 3, y - 1, 3, 3, 0x842944);
            E(x + 3, y - 1, 3, 3, 0x842944);
            E(x - 3, y - 1, 2, 2, 0xf43367);
            E(x + 3, y - 1, 2, 2, 0xf43367);
            R(x - 3, y - 1, 7, 3, 0xf43367);
            R(x - 4, y + 1, 9, 1, 0xff597a);
            R(x - 2, y + 2, 5, 1, 0xff8292);
            R(x - 1, y + 3, 3, 1, 0xffa495);
            P(x, y + 4, 0xffcfa6);
            R(x - 4, y - 2, 2, 2, white);
            P(x + 3, y - 2, 0xffced3);
            if (t % 8 < 5)
            {
                Star(x + 7 * s, y - 4, t % 8 < 2 ? 1 : 2, gold);
            }
        }

        void SwirlEye(int x, int y, int s)
        {
            // Two counter-rotating coils. Leave skin showing between turns.
            for (int i = 0; i <= 60; i++)
            {
                double angle = i * Math.PI / 20 + (t % 16) * Math.PI / 8;
                double radius = 0.5 + i * 0.094;
                int a = (int)Math.Round(radius * Math.Cos(angle));
                int b = (int)Math.Round(radius * Math.Sin(angle));
                if (i < 26)
                {
                    P(x + a * s, y + b, ink);
                }
                else
                {
                    R(x + a * s, y + b, 2, 2, ink);
                }
            }
            if (s > 0)
            {
                int drop = y + 2 + t % 8 / 2;
                D(x + 9, drop - 1, 2, 4, 0x4492b0);
                E(x + 9, drop, 2, 2, 0x7cdef1);
                P(x + 8, drop, white);
            }
        }

        // The regular eye, lash and blink shapes come from v1.3.0.
        void Eye(int x, int y, int s, Mood m, int gaze, bool blink, Reaction reaction)
        {
            if (reaction == Reaction.Hearts)
            {
                HeartEye(x, y, s);
                return;
            }
            if (reaction == Reaction.Dizzy)
            {
                SwirlEye(x, y, s);
                return;
            }
            if (reaction == Reaction.Wink && s < 0)
            {
                L(x - 5, y - 3, x + 3, y, ink, 2);
                L(x + 3, y, x - 5, y + 3, ink, 2);
                return;
            }
            if (reaction == Reaction.Standard || reaction == Reaction.Happy)
            {
                if (m == Mood.Error)
                {
                    L(x + 4 * s, y - 4, x - 3 * s, y, ink, 2);
                    L(x - 3 * s, y, x + 4 * s, y + 4, ink, 2);
                    R(x + s * 5, y + 4, 2, 4, 0x61bcd1);
                    P(x + s * 5, y + 5, white);
                    return;
                }

                if (m == Mood.Complete || m == Mood.Hello || m == Mood.Pet)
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
            if (reaction == Reaction.Stars)
            {
                // A single four-point glint replaces both ordinary reflections.
                int r = t % 6 < 3 ? 3 : 2;
                int a = x + gaze;
                int b = y + v;
                D(a, b, 2, 2, 0xffc64f);
                R(a - r, b, r * 2 + 1, 1, 0xffed84);
                R(a, b - r - 1, 1, r * 2 + 3, 0xffed84);
                D(a, b, 1, 1, white);
                P(a + 2, b + 3, white);
                return;
            }
            R(x - 2 + gaze, y - 3 + v, 3, 3, white);
            P(x - 1 + gaze, y + v, light);
            R(x + 2 + gaze, y + 2 + v, 2, 2, white);
        }

        void Bow(int x, int y, int s)
        {
            F(ribbonShade, x, y, x + 7 * s, y - 6, x + 10 * s, y - 5, x + 9 * s, y + 3, x + 5 * s, y + 4, x + 9 * s, y + 11, x + 4 * s, y + 10, x, y + 13, x, y + 3);
            F(ribbon, x, y, x + 7 * s, y - 5, x + 9 * s, y - 4, x + 8 * s, y + 2, x, y + 2, x + 7 * s, y + 9, x + 4 * s, y + 8, x + s, y + 11);
            L(x + 3 * s, y + 5, x + 5 * s, y + 7, ribbonLight);
            L(x + 2 * s, y - 1, x + 7 * s, y - 4, ribbonLight);
            L(x + 2 * s, y, x + 6 * s, y, ribbonShade);
        }

        void Head(int x, int y, Mood m, bool blink, int gaze, Reaction reaction)
        {
            // y is the eye line
            O(x, y - 7, 32, 31, shade, ink);
            E(x, y - 9, 31, 28, hair);
            for (int s = -1; s <= 1; s += 2)
            {
                if (m == Mood.Resting)
                {
                    continue;
                }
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
                if (reaction == Reaction.Wide)
                {
                    O(x+s*11,y,5,6,white,navy);
                }
                else if (reaction == Reaction.Squeeze)
                {
                    L(x+s*16,y-3,x+s*8,y,ink,2);
                    L(x+s*16,y+3,x+s*8,y,ink,2);
                }
                else { Eye(x + s * 11, y, s, m, gaze, blink, reaction); }
            }

            if (reaction == Reaction.Dizzy)
            {
                O(x, y + 11, 2, 2, rose, 0x963c4b);
            }
            else if (m == Mood.Approval || m == Mood.Downloading && reaction != Reaction.Stars || m == Mood.Resting || m == Mood.Idle && Variant == 4 && t % 24 < 9)
            {
                O(x, y + 10, 2, 2, rose, 0x963c4b);
            }
            else if (m == Mood.Error && reaction == Reaction.Standard)
            {
                L(x - 3, y + 12, x, y + 10, 0x60283e);
                L(x, y + 10, x + 3, y + 12, 0x60283e);
            }
            else if (reaction == Reaction.Hearts || reaction == Reaction.Stars || m == Mood.Hello || m == Mood.Complete || m == Mood.Composing && t % 10 < 5)
            {
                O(x, y + 10, 3, 3, 0xf58291, 0x963c4b);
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

            // Nested arcs keep the crown as wide as the sides.
            for (int j = 1; j <= 28; j++)
            {
                int outer = (int)Math.Sqrt(798 - j * j);
                int inner = (int)Math.Sqrt(Math.Max(0, 587 - j * j));
                for (int s = -1; s <= 1; s += 2)
                {
                    // A pearl rim, a warm core and a reflected stripe from the lamp.
                    for (int i = inner; i <= outer; i++)
                    {
                        int radius2 = i * i + j * j;
                        int stripe = s * i - j / 3;
                        bool glint = (stripe >= -24 && stripe <= -23) || stripe == -20;
                        int baseTone = j < 8 ? 0xe3d5da : j < 15 ? 0xf5e6da : silk;
                        int tone = radius2 < 596 ? 0xb59eb2 : radius2 < 644 ? 0xe2cfc6 : baseTone;
                        if (radius2 > 760) tone = 0xe5d8de;
                        if (glint && radius2 >= 596) tone = 0xffffff;
                        P(x + s * i, y - 9 - j, tone);
                    }
                }
            }
            // On the left the band bends down and tucks behind the gold barrette.
            for (int k = 0; k <= 5; k++)
            {
                int jj = -k;
                int xl = k == 0 ? -28 : k == 1 ? -27 : k == 2 ? -26 : k == 3 ? -24 : k == 4 ? -23 : -22;
                int ww = k < 2 ? 5 : k < 4 ? 4 : k < 5 ? 3 : 2;
                for (int q = 0; q < ww; q++)
                {
                    int i = -(xl + q);
                    int radius2 = i * i + jj * jj;
                    int stripe = -i - jj / 3;
                    bool glint = (stripe >= -24 && stripe <= -23) || stripe == -20;
                    int tone = radius2 < 596 ? 0xb59eb2 : radius2 < 644 ? 0xe2cfc6 : 0xe3d5da;
                    if (radius2 > 760) tone = 0xe5d8de;
                    if (glint && radius2 >= 596) tone = 0xffffff;
                    P(x + xl + q, y - 9 + k, tone);
                }
            }
            // asymmetrical garnet bow with a dangling star
            Bow(x + 26, y - 10, 1);
            Bow(x + 26, y - 10, -1);
            D(x + 26, y - 10, 5, 6, ink);
            D(x + 26, y - 10, 4, 5, gold);
            D(x + 26, y - 10, 2, 3, jewel);
            P(x + 25, y - 11, white);
            L(x + 30, y - 7, x + 30, y + 2, tan);
            Star(x + 30, y + 3, 3, gold);
            // Twin enamel pins over the band, with a dark edge against the ivory.
            for (int i = 0; i <= 1; i++)
            {
                int a = x - 28 + i;
                int b = y - 7 + 5 * i;
                L(a - 1, b - 1, a + 6, b - 4, shade, 4);
                L(a, b, a + 7, b - 3, 0xe18c36, 2);
                L(a, b, a + 7, b - 3, 0xffe45e);
                R(a + 1, b - 1, 2, 1, 0xfffaac);
            }
        }

        void Body(int x, int y)
        {
            O(x, y + 17, 22, 18, jacket);
            O(x, y + 18, 18, 16, vest);
            for (int s = -1; s <= 1; s += 2)
            {
                F(ink, x, y + 6, x + 12 * s, y, x + 18 * s, y + 7, x + 8 * s, y + 15, x, y + 11);
                F(blouse, x + s, y + 7, x + 12 * s, y + 2, x + 16 * s, y + 7, x + 8 * s, y + 13, x + s, y + 10);
            }
        }

        void Hand(int x, int y, int bx, int by)
        {
            Sleeve(x, y, bx, by);
            Paw(x, y);
        }

        void Sleeve(int x, int y, int bx, int by, int bend = 2)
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
                    int v = (int)Math.Round(ay + (y - ay) * k + curve * bend);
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
