using System;

namespace Moonleaf
{
    public partial class Library
    {
        public int Dream;
        public static int PoseCount(Mood m)
        {
            return m >= Mood.Pointer ? 1 : m == Mood.Idle ? 7 : m == Mood.Study ? 2 : 3;
        }

        public static string PoseTitle(int m, int v)
        {
            return v < 3 ? Titles[m, v] : v == 3 ? "Windowsill garden" : v == 4 ? "Bubble wand" : v == 5 ? "Memory index" : "Calico scarf";
        }

        void Medal(int x, int y)
        {
            for (int s = -1; s <= 1; s += 2)
            {
                L(x - 3, y - 10, x + s * 9 - 3, y - 18, ink, 7);
                L(x - 2, y - 10, x + s * 9 - 2, y - 18, 0xab2542, 5);
                L(x, y - 9, x + s * 9, y - 17, 0xff7778, 2);
            }

            B(x - 5, y - 11, 11, 5, 0xffce56);
            O(x, y, 11, 11, 0xa65923);
            O(x, y - 1, 10, 10, 0xffda59, 0xfff1a9);
            O(x, y - 1, 8, 8, 0xffbf35, 0xc17819);
            for (int i = -1; i <= 1; i++)
                for (int s = -1; s <= 1; s++)
                    D(x + s * 9, y + i * 3, 1, 1, 0xfffaaf);
            R(x - 1, y - 6, 3, 11, 0x8b401d);
            L(x - 4, y - 3, x - 1, y - 6, 0x8b401d, 2);
            R(x - 4, y + 3, 9, 2, 0x8b401d);
            R(x - 1, y - 6, 1, 9, white);
            Star(x + 6 + Wave(16, 2), y - 7, 2 + t % 3, white);
        }

        void DreamIcon(int x, int y)
        {
            switch ((Dream + t / 16) % 5)
            {
                case 0:
                    B(x - 11, y - 5, 23, 10, 0x339677);
                    for (int i = -9; i <= 6; i += 5)
                        B(x + i, y - 3, 4, 5, 0x242642);
                    for (int i = -9; i < 10; i += 2)
                        R(x + i, y + 3, 1, 3, 0xe69c35);
                    break;
                case 1:
                    B(x - 6, y - 8, 13, 17, white);
                    F(0x85bbde, x + 1, y - 8, x + 6, y - 3, x + 1, y - 3);
                    for (int j = 0; j < 3; j++)
                        R(x - 4, y - 2 + j * 3, 8 - j, 1, 0x52628b);
                    break;
                case 2:
                    O(x - 5, y - 3, 5, 5, 0xffc13d);
                    E(x - 5, y - 3, 2, 2, paper);
                    L(x - 2, y, x + 5, y + 7, ink, 3);
                    L(x - 2, y, x + 5, y + 7, 0xffac32, 2);
                    L(x + 5, y + 6, x + 8, y + 3, 0x9b5421, 2);
                    break;
                case 3:
                    B(x - 8, y - 8, 17, 17, 0x5467b5);
                    B(x - 5, y - 7, 10, 5, 0xbbdff9);
                    R(x + 1, y - 6, 2, 3, ink);
                    B(x - 5, y, 11, 8, white);
                    R(x - 3, y + 2, 7, 1, 0xd45c80);
                    R(x - 3, y + 4, 5, 1, 0x6489b4);
                    break;
                default:
                    B(x - 10, y - 7, 21, 14, 0x273053);
                    L(x - 7, y - 3, x - 4, y, 0x7af3c1, 2);
                    L(x - 4, y, x - 7, y + 3, 0x7af3c1, 2);
                    if (t % 6 < 4)
                        R(x, y + 3, 6, 1, white);
                    break;
            }
        }

        static readonly int[] cxStars =
        {
            116,
            126,
            137,
            148,
            141,
            126,
            116
        }, cyStars =
        {
            54,
            39,
            50,
            37,
            59,
            62,
            54
        };
        void StarChart()
        {
            int f = t % 36;
            for (int i = 0; i < 6; i++)
            {
                int x = cxStars[i], y = cyStars[i], p = Math.Max(0, Math.Min(4, f - i * 4));
                if (p > 0)
                {
                    int a = x + (cxStars[i + 1] - x) * p / 4, b = y + (cyStars[i + 1] - y) * p / 4;
                    L(x, y, a, b, 0x443768, 2);
                    L(x, y, a, b, 0x96fff4);
                    if (p < 4)
                        Star(a, b, 2, white);
                }
            }

            for (int i = 0; i < 6; i++)
            {
                int x = cxStars[i], y = cyStars[i], r = f >= i * 4 ? 3 : 1;
                D(x, y, r + 1, r + 1, navy);
                Star(x, y, r, f >= i * 4 ? 0xffda68 : lilac);
            }

            if (f >= 23)
                Star(133, 51, Math.Min(6, 36 - f), white);
            L(72, 110, 59 + Wave(14, 2), 91, ink, 3);
            L(73, 110, 60 + Wave(14, 2), 91, honey);
            Star(61 + Wave(14, 2), 91, 3, light);
            Paw(73, 110);
        }

        static readonly string[] digits =
        {
            "111101101101111",
            "010110010010111",
            "111001111100111",
            "111001111001111",
            "101101111001001",
            "111100111001111",
            "111100111101111",
            "111001010010010",
            "111101111101111",
            "111101111001111"
        };
        void Sums()
        {
            int f = t % 24, x = 118, y = 48 + Wave(24, 2), a = 1 + t / 24 % 4, b = 5 - a / 2;
            B(x - 3, y - 4, 36, 18, 0x253659, 0xffc96d);
            for (int j = 0; j < 3; j++)
            {
                if (j == 2 && f < 10)
                    continue;
                string d = digits[j == 0 ? a : j == 1 ? b : a + b];
                for (int i = 0; i < 15; i++)
                    if (d[i] == '1')
                        R(x + j * 12 + (i % 3) * 2, y + i / 3 * 2, 2, 2, j == 2 ? 0xffd771 : 0x87f3cf);
            }

            R(x + 7, y + 4, 4, 1, white);
            R(x + 8, y + 2, 1, 5, white);
            R(x + 19, y + 3, 4, 1, white);
            R(x + 19, y + 6, 4, 1, white);
            if (f >= 10)
                Star(x + 31, y - 3, 2 + f % 3, light);
        }

        void Garden()
        {
            int f = t % 36, h = Math.Max(0, Math.Min(12, Math.Min(f - 7, 35 - f) * 2));
            Sleeve(73, 109, 63, 106);
            if (f >= 17 && f < 30)
            {
                int ax = 99 + Wave(14, 2), ay = 76 + Wave(24, 1);
                Hand(ax + 13, ay + 17, 113, 106);
                Lens(ax, ay);
            }
            else
            {
                Hand(114, 99 + Wave(18, 2), 113, 107);
                int y = 96 + Wave(18, 2);
                O(112, y, 6, 6, 0x7edecb);
                E(112, y, 4, 4, pine);
                F(ink, 101, y, 91, y - 5, 90, y - 2, 100, y + 6);
                L(92, y - 3, 101, y + 3, 0x78d9c7, 2);
                B(98, y - 6, 13, 13, 0x31998c);
                R(99, y - 4, 11, 2, 0x85f6db);
                D(104, y + 2, 2, 2, light);
                if (f < 16)
                    for (int i = 0; i < 3; i++)
                    {
                        int p = (i * 4 + f * 2) % 12;
                        D(90 - p / 3, y - 2 + p, 1, 2, 0x6adcfb);
                        P(90 - p / 3, y - 3 + p, white);
                    }
            }

            int a = 84 + Wave(18, 1);
            L(84, 108, a, 104 - h, pine, 2);
            E(80, 104 - h / 2, 4, 2, leaf);
            E(88, 102 - h / 2, 4, 2, 0x76ce6c);
            if (h > 7)
                Flower(a, 103 - h, 0xff83a5);
            else
                D(a, 103 - h, 2, 3, 0xf69c9b);
            if (f > 15 && f < 28)
                Star(77, 89 + Wave(8, 2), 2, light);
            // A tapered terracotta pot with a glazed lip and a tiny painted heart.
            E(84, 116, 9, 1, deskWood);
            F(dk, 75, 106, 93, 106, 90, 116, 78, 116);
            F(0xa04748, 76, 107, 92, 107, 89, 115, 79, 115);
            F(0xe4764e, 77, 108, 90, 108, 88, 114, 79, 114);
            L(78, 109, 79, 112, 0xffae71);
            R(75, 104, 19, 4, dk);
            R(74, 105, 21, 2, dk);
            R(75, 105, 19, 2, 0xf99656);
            R(76, 105, 15, 1, 0xffce82);
            R(78, 105, 3, 1, silk);
            R(81, 110, 7, 2, silk);
            P(82, 109, silk);
            P(86, 109, silk);
            R(82, 112, 5, 1, silk);
            R(83, 113, 3, 1, silk);
            P(84, 114, silk);
            if (f >= 17 && f < 30)
            {
                int bug = 79 + (f - 17) / 2;
                O(bug, 85, 3, 2, 0xf43843);
                R(bug, 84, 1, 3, ink);
                P(bug - 2, 85, ink);
                P(bug + 2, 85, ink);
                E(bug + 3, 85, 1, 1, ink);
            }

            Paw(73, 109);
        }

        void Bubbles(int x, int y)
        {
            int f = t % 24, a = x + 7 + Math.Max(0, Math.Min(15, Math.Min(f - 6, 24 - f) * 3));
            Hand(71, 110, 63, 107);
            Hand(a + 3, 103, 112, 107);
            // Round glass, a meniscus, and a small bubble caught in the soap.
            O(77, 110, 7, 7, 0x5582b7);
            E(77, 109, 6, 5, 0xacedea);
            E(77, 112, 5, 3, 0x3277ae);
            E(77, 110, 5, 2, 0x63cef0);
            R(73, 110, 7, 1, 0xc1fbf4);
            R(73, 106, 2, 3, white);
            P(72, 108, white);
            O(78, 112, 2, 2, 0x499bd0, 0xc1fbf4);
            P(77, 111, white);
            P(81, 108, white);
            P(74, 113, mint);
            B(73, 101, 9, 4, pine);
            R(74, 102, 6, 2, mint);
            O(77, 101, 5, 2, mint);
            R(74, 100, 7, 1, white);
            R(74, 101, 7, 1, pine);
            L(a + 3, 102, a, y + 14, 0xffbf56, 2);
            for (int i = -1; i < 2; i++)
            {
                int p = f + i * 24;
                if (p < 0 || p >= 32)
                    continue;
                int r = 3 + (p / 5) % 5;
                int bx = x + 7 + p * 2 + (int)(4 * Math.Sin(p * .4)), by = y + 10 - 2 * p;
                if (p > 6 && p < 22)
                {
                    int q = p - 6;
                    O(x + 8 + q * 2, y + 10 - q * 2, 2, 2, 0xc9faff, 0x82e4ff);
                }

                if (p >= 29)
                {
                    Star(bx, by, 32 - p, white);
                    continue;
                }

                for (int j = 0; j < 48; j++)
                {
                    double q = j * Math.PI / 24;
                    P(bx + (int)Math.Round(r * Math.Cos(q)), by + (int)Math.Round(r * Math.Sin(q)), j < 12 ? 0xff91c1 : j < 24 ? 0x77fff1 : j < 38 ? white : 0x84ceff);
                }

                R(bx - r / 2, by - r / 2, 2, 2, white);
            }

            for (int j = 0; j < 32; j++)
                P(a + (int)Math.Round(4 * Math.Cos(j * .2)), y + 10 + (int)Math.Round(4 * Math.Sin(j * .2)), 0xffcb6c);
        }

        // Idle variant 6: Calico scarf. Knits a striped scarf for the calico:
        // four gentle stitches scroll the fabric down, then she glances at the
        // cat and sends up a little heart. 48-tick loop.
        void Scarf(int x, int y)
        {
            int k = t % 48;
            int s = (int)Math.Round(4 * Math.Sin(2 * Math.PI * (k % 8) / 8));
            int dip = Math.Max(0, s), lift = Math.Max(0, -s);

            // Paws: right dips while left lifts, pushing loops along the needles.
            int lx = 72, ly = 108 - lift;
            int rx = 103, ry = 104 + dip;
            Sleeve(lx, ly, 63, 106);
            Sleeve(rx, ry, 112, 106);

            // Yarn ball on the desk front, rocked by each tug. Three meridians
            // wound around a tilted ball give it the classic wrapped-thread look.
            int bx = 70 + Wave(24, 1), by = 112;
            O(bx, by, 7, 7, mint, ink);
            double[] phis = { -0.95, 0.0, 0.95 };
            foreach (double phi in phis)
                for (int i = 0; i <= 24; i++)
                {
                    double lat = -Math.PI / 2 + Math.PI * i / 24;
                    P(bx + (int)Math.Round(5.4 * Math.Sin(phi) * Math.Cos(lat)), by + (int)Math.Round(5.4 * Math.Sin(lat)), leaf);
                }
            P(bx - 2, by - 4, white);
            P(bx - 3, by - 3, white);
            // The loose tail curls on the desk beside the ball.
            L(bx - 6, by + 4, bx - 9, by + 5, leaf);
            L(bx - 9, by + 5, bx - 11, by + 4, mint);
            P(bx - 11, by + 3, mint);

            // Loose strand climbing from the ball to the working row.
            L(bx + 5, by - 5, 79, 104 - dip / 2, mint);
            L(79, 104 - dip / 2, 81, 102, mint);

            // Scarf: 3-row stripes scroll down one pixel every four ticks.
            int fl = 80, fr = 96, ft = 100, fb = 115;
            R(fl, ft, fr - fl + 1, fb - ft + 1, ink);
            for (int j = 1; j < fb - ft; j++)
            {
                int yy = ft + j;
                bool lightBand = ((j - k / 4) % 6 + 6) % 6 < 3;
                R(fl + 1, yy, fr - fl - 1, 1, lightBand ? paper : mint);
                for (int i = 2; i < fr - fl - 1; i += 3)
                    P(fl + i, yy, lightBand ? tan : leaf);
                P(fr - 1, yy, lightBand ? lace : leaf);
            }
            // Fringe: five strands sway under the cast-off edge.
            bool bottomLight = ((fb - ft - 1 - k / 4) % 6 + 6) % 6 < 3;
            int[] fringe = { 82, 85, 88, 91, 94 };
            for (int i = 0; i < fringe.Length; i++)
            {
                int sway = (int)Math.Round(Math.Sin((k + i * 5) * Math.PI / 12));
                R(fringe[i] + sway, fb + 1, 1, 2, bottomLight ? paper : mint);
                P(fringe[i] + sway, fb + 3, bottomLight ? paper : mint);
            }

            // Needles: two pale pins crossing over the top of the work, with a
            // pointed tip and a round gold knob at each far end.
            int a0x = 64, a0y = 114 - lift, a1x = 94, a1y = 99 + lift;
            int b0x = 111, b0y = 110 + dip, b1x = 83, b1y = 101 - dip;
            L(a0x, a0y, a1x, a1y, ink, 2);
            L(a0x, a0y, a1x, a1y, light, 1);
            P(a1x + 1, a1y - 1, light);
            L(b0x, b0y, b1x, b1y, ink, 2);
            L(b0x, b0y, b1x, b1y, light, 1);
            P(b1x - 1, b1y, light);
            O(61, 115 - lift, 2, 2, gold);
            O(114, 111 + dip, 2, 2, gold);

            Paw(lx, ly);
            Paw(rx, ry);

            // A sparkle as the needles click at the bottom of each stroke.
            if (Math.Abs(s) >= 4)
                Star(90, 101, 1, white);

            // Glance at the calico: a heart drifts up over her ears.
            if (k >= 38)
                Heart(141, 78 - (k - 38), pink);
        }
    }
}
