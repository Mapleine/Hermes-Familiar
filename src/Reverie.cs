using System;

namespace Moonleaf
{
    public partial class Library
    {
        public int Dream;
        public static int PoseCount(Mood m)
        {
            return m >= Mood.Pointer ? 1 : m == Mood.Idle ? 6 : m == Mood.Study ? 2 : 3;
        }

        public static string PoseTitle(int m, int v)
        {
            return v < 3 ? Titles[m, v] : v == 3 ? "Windowsill garden" : v == 4 ? "Bubble wand" : "Memory index";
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
            B(77, 106, 15, 11, 0xcd6849);
            B(75, 104, 19, 5, 0xffab65);
            Heart(84, 112, white);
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
            B(71, 102, 12, 15, 0x488bbd);
            B(72, 100, 10, 5, mint);
            D(76, 110, 3, 3, white);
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
    }
}
