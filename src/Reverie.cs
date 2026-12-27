using System;

namespace Moonleaf
{
    public partial class Library
    {
        static readonly string[] Extras = {
            "Firefly lantern",
            "Pop-up castle",
            "Conspiracy board",
            "Loading spiral",
            "Orbital meteor mail",
            "Paper plane",
            "Disco ball",
            "The dramatic wait",
            "Crowning moment",
            "Rain cloud",
            "Out cold",
            "Strawberry parfait",
            "Cat portrait",
            "Peekaboo",
            "Chalk rainbow"
        };

        public static int PoseCount(Mood m)
        {
            return BaseCount(m) + (m == Mood.Thinking ? 3 : m == Mood.Pet || m == Mood.Researching ? 2 : (int)m < Extras.Length ? 1 : 0);
        }

        internal static int BaseCount(Mood m)
        {
            return IsComputer(m) || m == Mood.Traveling || m == Mood.Incoming || m == Mood.Compressing ? 1 : m == Mood.Idle ? 10 :
                m == Mood.Resting ? 4 : m == Mood.Study || m == Mood.Delegating ? 2 : 3;
        }

        public static string PoseTitle(int m, int v)
        {
            if (m == (int)Mood.Thinking && v >= 4) return v == 4 ? "Puzzle click" : "Eureka kettle";
            if (m == (int)Mood.Researching && v == 4) return "Library Overload";
            if (m == (int)Mood.Pet && v == 4) return "Making biscuits";
            if (m < Extras.Length && v == BaseCount((Mood)m)) return Extras[m];
            if (m == (int)Mood.Resting && v == 3) return "Deep sleep";
            return v < 3 ? Titles[m, v] : v == 3 ? "Windowsill garden" : v == 4 ? "Bubble wand" : v == 5 ? "Memory index" : v == 6 ? "Calico scarf" : v == 7 ? "Moonboy" : v == 8 ? "Pancake Paws" : "Pearl Dive";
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

        void Moonboy(int x)
        {
            int k = t % 48;
            int step = k % 16;
            int cx = x + Wave(16, 2);
            int y = 92 + Wave(8, 1) - (k >= 39 ? 2 : 0);
            int tap = step < 3 ? 2 : 0;
            Sleeve(cx - 13, y + 15, x - 22, 105);
            Sleeve(cx + 13, y + 15 - tap, x + 22, 105);

            // Lilac handheld seen from behind, with a cartridge and a swinging charm.
            E(x, 119, 19, 2, deskWood);
            B(cx - 8, y - 1, 17, 8, 0x70608e);
            R(cx - 6, y, 13, 1, 0xc9b9e1);
            for (int i = 0; i <= 2; i++)
            {
                int tone = i == 0 ? ink : i == 1 ? 0x7761b4 : 0xc9acff;
                R(cx - 11, y + 1 + i, 23, 26 - 2 * i, tone);
                R(cx - 13 + i, y + 3, 27 - 2 * i, 22, tone);
            }
            R(cx - 10, y + 3, 21, 1, 0xf4ddff);
            R(cx - 11, y + 4, 1, 10, 0xf4ddff);
            B(cx - 8, y + 5, 17, 9, 0x564484, 0x8a6ec1);
            E(cx - 1, y + 9, 3, 3, 0xffdd63);
            E(cx, y + 8, 2, 2, 0x564484);
            Star(cx + 4, y + 8, 1, white);
            R(cx - 7, y + 16, 15, 1, 0x9574be);
            R(cx - 2, y + 17, 5, 1, 0x78639f);
            for (int j = 0; j <= 3; j++)
            {
                R(cx + j * 2, y + 21 - j / 2, 1, 3, 0x725796);
            }
            R(cx - 9, y + 6, 1, 2, step < 4 ? white : mint);
            int charm = cx + 21 + Wave(12, 2);
            L(cx + 13, y + 8, charm, y + 15, plum, 2);
            L(cx + 13, y + 8, charm, y + 15, gold);
            D(charm, y + 17, 4, 4, ink);
            Star(charm, y + 17, 3, gold);
            Paw(cx - 12, y + 16 + Wave(8, 1));
            Paw(cx + 12, y + 15 - tap);

            // A magnified LCD in a thought bubble. Each press sends the rabbit
            // over one gap, collecting the third star just as Hermes cheers.
            int dark = 0x234249;
            int green = 0x609664;
            int lcd = 0xd6f59c;
            O(120, 54, 2, 2, silk);
            O(125, 49, 3, 3, silk);
            for (int i = 0; i <= 2; i++)
            {
                int tone = i == 0 ? ink : i == 1 ? silk : dark;
                R(120 + i, 12 + i, 44 - 2 * i, 33 - 2 * i, tone);
                R(117 + i, 15 + i, 50 - 2 * i, 27 - 2 * i, tone);
                R(118 + i, 13 + i, 48 - 2 * i, 31 - 2 * i, tone);
            }
            R(121, 16, 42, 25, lcd);
            R(121, 16, 42, 1, 0xa2d879);
            if (Variant == 8) { PancakePaws(k, dark, green, lcd); return; }
            if (Variant == 9) { PearlDive(k, dark, green, lcd); return; }
            for (int j = 0; j <= 2; j++)
            {
                D(146 + j * 6, 20, 2, 2, k >= j * 16 + 7 ? dark : 0xa2d879);
            }
            for (int i = 0; i <= 41; i++)
            {
                int tile = (i + step * 2) % 32;
                if (tile < 22)
                {
                    R(121 + i, 37, 1, 4, green);
                    P(121 + i, 37, dark);
                    if (tile % 4 == 0)
                    {
                        P(121 + i, 39, lcd);
                    }
                }
            }
            int h = Math.Max(0, 8 - (step - 8) * (step - 8) / 4);
            int a = 133;
            int b = 33 - h;
            E(a, b, 4, 3, dark);
            E(a + 2, b - 2, 3, 3, dark);
            R(a, b - 7, 2, 5, dark);
            R(a + 3, b - 7, 2, 4, dark);
            R(a - 6, b - 1, 3, 3, green);
            P(a + 3, b - 3, lcd);
            R(a - 3, b + 3, 3, 1, dark);
            R(a + 2, b + 3, 3, 1, dark);
            if (step < 7)
            {
                Star(151 - step * 2, 27, 3, dark);
            }
            else
            {
                Star(141, 24 - (step - 7) / 2, 1, green);
                if (step >= 12)
                {
                    Star(183 - step * 2, 27, 3, dark);
                }
            }
            if (k >= 39)
            {
                Heart(49, 56 - k + 39, pink);
                Star(60, 44, 2, gold);
            }
        }

        void Stargazer(int x, int y, int sway)
        {
            // All three sections pivot on the near eye. The palm follows the barrel.
            int rise = 14 - sway;
            int grip = y - rise / 2 + 6;
            Hand(66, 108, 63, 106);
            Sleeve(x + 32, grip, x + 22, 104);
            O(x + 11, y, 6, 7, plum);
            E(x + 11, y - 1, 5, 5, lilac);
            E(x + 12, y, 5, 6, plum);
            L(x + 7, y, x + 9, y - 4, shine);
            for (int i = 0; i <= 42; i++)
            {
                int a = x + 12 + i;
                int c = y - (rise * i + 21) / 42;
                int r = i < 10 ? 4 : i < 23 ? 6 : 8;
                bool ring = i == 3 || i == 10 || i == 23 || i == 38;
                int top = c - r;
                R(a, top, 1, 2 * r + 1, ink);
                R(a, top + 1, 1, 2 * r - 1, i < 23 ? pine : wood);
                R(a, top + 2, 1, r, i < 23 ? leaf : oak);
                P(a, top + 2, i < 23 ? mint : honey);
                if (ring)
                {
                    O(a, c, 3, r + 1, honey, ink);
                    E(a, c - 1, 2, r - 1, gold);
                    R(a - 1, c - r + 2, 2, 2, light);
                }
            }
            int end = y - rise;
            O(x + 54, end, 7, 10, honey);
            E(x + 55, end - 1, 6, 9, gold);
            O(x + 56, end, 5, 8, pine);
            E(x + 57, end - 1, 3, 6, leaf);
            E(x + 57, end - 3, 2, 3, mint);
            Star(x + 57, end - 4, 2, white);
            Paw(x + 32, grip);
            Flare(128, 48, gold);
            Tome(72, 116, 28, 6, leaf);
        }

        void AtlasGlobe()
        {
            // Turn the map behind a stationary brass meridian.
            O(84, 116, 12, 3, oak);
            E(84, 115, 10, 2, honey);
            R(79, 114, 10, 1, gold);
            R(82, 109, 5, 6, oak);
            R(83, 110, 2, 5, honey);
            O(84, 98, 16, 16, gold, oak);
            O(84, 98, 14, 14, 0x3878a9);
            for (int j = -12; j <= 12; j++)
            {
                for (int i = -12; i <= 12; i++)
                {
                    int rr = i * i + j * j;
                    if (rr <= 152)
                    {
                        int a = (i - j / 3 + 68 - t % 48) % 48;
                        int b = j + i / 4;
                        bool west = (a - 9) * (a - 9) + (b + 5) * (b + 5) * 2 < 32 || (a - 11) * (a - 11) * 2 + (b - 1) * (b - 1) < 23;
                        bool east = (a - 26) * (a - 26) + (b + 5) * (b + 5) * 3 < 56 || (a - 25) * (a - 25) * 2 + b * b < 22;
                        bool islands = (a - 33) * (a - 33) + (b - 6) * (b - 6) * 2 < 11 || (a - 43) * (a - 43) + (b - 2) * (b - 2) < 18;
                        bool land = west || east || islands;
                        bool shadow = rr > 120 || i + j > 9;
                        int ocean = shadow ? 0x398db9 : j < -2 ? 0x79dbe2 : 0x53bfd9;
                        int coast = shadow ? 0x428b72 : b < -3 ? 0xbeea80 : 0x84cb69;
                        P(84 + i, 98 + j, land ? coast : ocean);
                    }
                }
            }
            L(75, 94, 79, 90, 0xc1ffea);
            P(76, 94, white);
            R(80, 90, 2, 1, white);
            O(77, 83, 2, 2, gold, oak);
            L(69, 102, 72, 108, honey);
            L(90, 112, 94, 109, light);
        }

        void StarPillow(int x)
        {
            // The original low lilac oval and three small embroidered stars.
            O(x, 112, 26, 7, lilac);
            E(x, 111, 25, 6, 0x9d84bd);
            E(x, 110, 23, 5, 0xcab2df);
            R(x - 10, 106, 21, 1, 0xe2cced);
            for (int s = -1; s <= 1; s += 2)
            {
                L(x + 22 * s, 109, x + 18 * s, 107, 0xf5ddff);
                L(x + 22 * s, 114, x + 17 * s, 115, 0xe6cbfa);
                R(x + 8 * s - 2, 116, 5, 1, 0xe6cbfa);
                P(x + 7 * s, 109, silk);
                P(x + 11 * s, 112, silk);
            }
            for (int j = -1; j <= 1; j++)
            {
                D(x + 15 * j, 111, 3, 3, 0xaa7399);
                Star(x + 15 * j, 110, 2, 0xffe480);
            }
        }

        void CountingSheep(int x)
        {
            StarPillow(x);
            // A tiny lamb vaults over a crescent, landing in a puff of stardust.
            int k = t % 32;
            // Leave the cutout transparent to the changing sky.
            for (int j = -10; j <= 10; j++)
            {
                for (int i = -10; i <= 10; i++)
                {
                    int radius = i * i + j * j;
                    int cutout = (i - 4) * (i - 4) + (j + 4) * (j + 4);
                    if (radius <= 105 && cutout > 76)
                    {
                        P(90 + i, 35 + j, radius > 78 ? gold : 0xffeb94);
                    }
                }
            }
            Star(96, 29, 2, white);
            int jump = Math.Min(k, 24);
            int a0 = 51 + jump * 3;
            int d = jump - 12;
            int b0 = 12 + d * d / 6;
            if (k < 25)
            {
                for (int s = -1; s <= 1; s += 2)
                {
                    R(a0 + s * 4, b0 + 4, 2, 4, dk);
                    E(a0 + 4 * s, b0, 5, 5, plum);
                    E(a0 + 4 * s, b0, 4, 4, silk);
                }
                E(a0, b0 - 1, 6, 7, plum);
                E(a0, b0 - 1, 5, 6, silk);
                E(a0, b0 + 3, 5, 2, lace);
                E(a0, b0 + 1, 5, 3, silk);
                O(a0 + 7, b0, 5, 4, plum);
                E(a0 + 6, b0 - 4, 4, 2, white);
                E(a0 + 3, b0 - 1, 2, 1, rose);
                P(a0 + 8, b0 - 1, white);
                P(a0 + 10, b0 + 1, pink);
                Star(a0 - 13, b0 + Wave(8, 2), 1, mint);
            }
            else
            {
                Heart(124, 35 - (k - 25) * 2, pink);
                Star(113, 32, 2, gold);
                Star(135, 30, 2, white);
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
                // Porcelain can with a loop handle, flared rose and rolled lip.
                O(113, y, 6, 6, mint);
                E(113, y, 4, 4, pine);
                E(113, y, 3, 3, peach);
                F(ink, 100, y, 91, y - 6, 89, y - 3, 99, y + 6);
                L(91, y - 4, 100, y + 2, leaf, 2);
                L(91, y - 5, 100, y + 1, mint);
                L(88, y - 3, 91, y - 7, dk, 3);
                L(89, y - 3, 92, y - 7, gold);
                O(105, y + 1, 8, 7, pine);
                E(104, y + 1, 6, 6, 0x33afa0);
                R(99, y - 4, 12, 3, 0x67ddbc);
                R(100, y, 1, 4, 0xa8ffe2);
                O(105, y - 5, 7, 2, mint);
                R(100, y - 6, 10, 1, pine);
                R(100, y - 4, 6, 1, silk);
                R(101, y + 6, 9, 1, gold);
                D(105, y + 2, 3, 3, pine);
                Star(105, y + 2, 1, light);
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
            int stem = 103 - h / 2;
            for (int s = -1; s <= 1; s += 2)
            {
                int u = 84 + 4 * s;
                int v = stem - s;
                E(u, v, 4, 2, pine);
                E(u, v - 1, 3, 1, 0x69c86c);
                L(u - s, v, u + 3 * s, v - 2, 0xb9ed75);
            }
            int bloom = 103 - h * 5 / 6;
            if (h > 7)
            {
                // Two layers of scalloped petals open around a honey center.
                for (int s = -1; s <= 1; s += 2)
                {
                    O(a + s * 3, bloom, 3, 3, 0xff8197, 0x953452);
                    O(a, bloom + s * 3, 3, 3, 0xff8197, 0x953452);
                }
                for (int s = -1; s <= 1; s += 2)
                {
                    E(a + s * 3, bloom, 2, 2, 0xff9fa5);
                    E(a, bloom + s * 3, 2, 2, 0xffb8bd);
                    R(a + s * 3 - 1, bloom - 1, 2, 1, silk);
                }
                O(a, bloom, 2, 2, gold, 0xc54859);
                P(a, bloom - 1, light);
            }
            else
            {
                O(a, bloom, 3, 3, 0xff8691, 0x9d3d54);
                L(a - 2, bloom, a, bloom + 2, 0xffc3bc);
                P(a - 1, bloom - 1, white);
            }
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
            L(a + 3, 102, a, y + 14, 0x7042ac, 2);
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
                P(a + (int)Math.Round(4 * Math.Cos(j * .2)), y + 10 + (int)Math.Round(4 * Math.Sin(j * .2)), 0x773dba);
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
