using System;

namespace Moonleaf
{
    public partial class Library
    {
        // A cat slides a plate underneath three falling pancakes.
        void PancakePaws(int k, int dark, int green, int lcd)
        {
            int beat = k % 16;
            int round = k / 16;
            int goal = round == 0 ? 141 : round == 1 ? 153 : 142;
            int from = round == 0 ? 129 : round == 1 ? 141 : 153;
            int a = from + (goal - from) * Math.Min(9, beat) / 9;
            int landed = round + (beat >= 10 ? 1 : 0);
            R(121, 39, 42, 2, green);
            for (int i = 0; i < 3; i++)
            {
                D(125 + i * 4, 18, 1, 1, i < landed ? dark : green);
            }
            int y = beat == 10 ? 35 : 34;
            E(a, y, 5, 4, dark);
            R(a - 4, y - 5, 2, 4, dark);
            R(a + 3, y - 5, 2, 4, dark);
            E(a, y + 1, 4, 2, lcd);
            R(a - 2, y, 1, 2, dark);
            R(a + 2, y, 1, 2, dark);
            P(a, y + 2, dark);
            L(a + 4, 37, a + 7, 34 + Wave(8, 1), dark, 2);
            R(a - 7, y - 6, 15, 1, dark);
            for (int j = 0; j < landed; j++)
            {
                B(a - 5, y - 9 - j * 3, 11, 3, green, dark);
            }
            if (beat < 10)
            {
                int h = 17 + (8 - round * 3) * beat * beat / 100;
                B(goal - 5, h, 11, 3, green, dark);
            }
            else
            {
                Star(a + 8, y - 9 - round * 3, 2, dark);
                Star(a - 8, y - 11, 1, dark);
            }
            if (k >= 42)
            {
                R(a - 1, 17, 3, 2, dark);
                Heart(48, 55 - k + 42, pink);
            }
        }

        // Tidepool. A seal follows an arc to nose pearls out of the current.
        void PearlDive(int k, int dark, int green, int lcd)
        {
            int beat = k % 16;
            int height = k / 16 == 1 ? 32 : 26;
            int depth = Math.Max(0, 8 - Math.Abs(8 - beat));
            int y = 30 + (height - 30) * depth / 8;
            int a = 136;
            for (int i = 0; i < 42; i++)
            {
                int w = (i + k) % 8;
                R(121 + i, 16, 1, w < 4 ? 2 : 1, green);
                R(121 + i, 38 + w / 3, 1, 3 - w / 3, green);
            }
            for (int j = 0; j < 3; j++)
            {
                O(124 + j * 5, 20, 2, 2, k >= j * 16 + 8 ? dark : lcd, green);
                int h = (k + j * 5) % 16;
                P(158 - h / 3, 36 - h, green);
            }
            int fin = Wave(8, 2);
            L(a - 5, y + 1, a - 10, y + fin, dark, 2);
            R(a - 10, y + fin - 2, 2, 5, dark);
            E(a - 1, y + 1, 6, 3, dark);
            O(a + 3, y, 5, 4, lcd, dark);
            P(a + 4, y - 1, dark);
            R(a + 7, y, 2, 1, dark);
            R(a + 5, y + 2, 4, 1, dark);
            P(a + 7, y + 3, dark);
            P(a + 1, y - 1, dark);
            L(a - 1, y + 2, a - 3, y + 4, dark, 2);
            if (beat < 8)
            {
                O(160 - beat * 2, height, 2, 2, lcd, dark);
            }
            else
            {
                Star(146, height - (beat - 8) / 2, 2, dark);
                P(149, height + 1, green);
            }
            if (k >= 40)
            {
                Star(48, 57 - k + 40, 3, light);
                Star(55, 43, 2, mint);
            }
        }

        // Two winged post chicks carry separate dispatches while Pip types.
        void Couriers()
        {
            for (int i = 0; i < 2; i++)
            {
                int beat = (t + 12 * i) % 32;
                int flight = Math.Min(beat, 32 - beat);
                int x = 23 + flight * 2;
                int y = 30 + i * 27 - flight * (16 - flight) / 8;
                int flap = Wave(6, 3);
                int c = i == 0 ? gold : pink;
                Star(x - 13, y + flap, 2, mint);
                O(x, y + 9, 7, 4, silk);
                L(x - 5, y + 7, x, y + 10, rose);
                L(x + 5, y + 7, x, y + 10, rose);
                D(x, y + 10, 1, 1, red);
                O(x, y, 8, 7, c);
                E(x, y + 2, 6, 4, light);
                L(x - 2, y - 6, x, y - 9, c, 2);
                L(x, y - 6, x + 3, y - 8, c, 2);
                O(x - 7, y + flap, 4, 2, white);
                O(x + 7, y + flap, 4, 2, white);
                R(x - 3, y - 2, 1, 3, ink);
                R(x + 3, y - 2, 1, 3, ink);
                D(x, y + 1, 2, 1, oak);
                if (flight >= 13)
                {
                    Star(x + 10, y - 9, 2, white);
                }
            }
        }

        // Fold a scarf into a leather case. The lid folds forward and latches.
        void BonVoyage()
        {
            int k = t % 48;
            int travel = Math.Min(12, Math.Max(0, k - 4));
            int closed = Math.Min(8, Math.Max(0, Math.Min(k - 19, 47 - k)));
            int x = 56 + travel * 2;
            int y = 100 - travel * (12 - travel) / 3 + travel / 2;
            int lid = 96 + closed;
            E(93, 121, 32, 2, deskWood);
            Sleeve(x, y, 65, 107);
            Sleeve(117, lid + 4, 109, 105);
            B(67, lid, 52, 17, wood);
            B(69, lid + 2, 48, 14, 0x8a4e56, tan);
            R(73, lid + 5, 40, 2, rose);
            if (closed == 0)
            {
                B(85, 92, 15, 5, wood);
                R(88, 94, 9, 2, tan);
            }
            B(67, 106, 52, 14, oak);
            R(68, 107, 50, 3, dk);
            B(95, 101, 17, 8, 0x85e9bd, pine);
            R(97, 103, 13, 1, silk);
            B(x - 1, y - 3, 16, 7, pink, wood);
            R(x + 8, y - 2, 2, 5, light);
            R(x + 11, y - 2, 1, 5, light);
            int top = 111 - closed;
            if (closed >= 6)
            {
                R(68, 100, 49, 5, wood);
                B(85, 97, 15, 5, wood);
                R(88, 99, 9, 2, tan);
            }
            B(67, top, 52, 10 + closed, 0xb86140);
            R(68, top + 1, 50, 2, honey);
            R(68, 118, 50, 2, wood);
            for (int i = 0; i < 2; i++)
            {
                int a = 75 + i * 32;
                R(a, top, 5, 121 - top, wood);
                R(a + 1, top, 2, 120 - top, tan);
                B(a - 1, top + 3, 7, 5, gold);
                R(a + 1, top + 5, 3, 1, wood);
            }
            B(85, top + 3, 16, 5, wood);
            R(87, top + 5, 12, 2, tan);
            if (closed >= 5)
            {
                Star(86, 116, 3, light);
                B(96, 113, 8, 6, paper, pine);
                D(100, 115, 2, 2, leaf);
            }
            Paw(x - closed, y + closed / 2);
            Paw(118, lid + 4);
            // A little aeroplane curves over a trail of map dots.
            int distance = k * 56 / 48;
            for (int j = 0; j < 14; j++)
            {
                int d = j * 4;
                if (d < distance - 4)
                {
                    E(119 + d, 41 - d * (56 - d) / 50, 1, 1, gold);
                }
            }
            int a1 = 119 + distance;
            int b1 = 41 - distance * (56 - distance) / 50;
            L(a1 - 7, b1 - 1, a1 + 6, b1 - 1, ink, 4);
            L(a1 - 6, b1, a1 + 7, b1, silk, 2);
            L(a1 - 3, b1 - 6, a1 + 2, b1, paper, 2);
            L(a1 - 3, b1 + 6, a1 + 2, b1, silk, 2);
            R(a1 - 7, b1 - 4, 3, 4, pink);
            R(a1 + 4, b1, 2, 1, pine);
        }

        void DeepSleep(int x, int y)
        {
            int b = Wave(18, 1);
            int top = 107 + b;
            O(x, 115, 35, 9, navy);
            E(x, 113, 33, 8, 0x7962af);
            for (int i = 0; i < 7; i++)
            {
                int a = x - 27 + 9 * i;
                D(a, 115 + b, 5, 5, 0x554684);
                Star(a, 115 + b, 2, i % 2 == 0 ? gold : lilac);
            }
            O(x, top, 30, 4, silk, plum);
            R(x - 25, top + 2, 51, 1, lace);
            Hand(x - 16, top - 1, x - 25, 111);
            Hand(x + 16, top - 1, x + 25, 111);
            SleepingLocks(x, y);
            // Dream of a sleeping calico on a crescent.
            int cy = 42 + Wave(24, 2);
            O(122, 69 + b, 2, 2, silk);
            O(129, 63 + b, 3, 3, silk);
            O(146, cy, 23, 19, navy, silk);
            E(143, cy, 14, 14, 0xffcf71);
            E(148, cy - 5, 14, 14, navy);
            E(146, cy + 4, 10, 5, paper);
            E(152, cy + 4, 3, 4, 0xe48753);
            R(137, cy - 5, 3, 6, honey);
            R(145, cy - 5, 3, 6, wood);
            E(142, cy + 1, 6, 4, paper);
            E(138, cy - 1, 2, 2, honey);
            R(139, cy + 1, 2, 1, ink);
            R(144, cy + 1, 2, 1, ink);
            P(142, cy + 2, rose);
            Star(158, cy - 6, 2 + b, light);
            Star(144, cy - 11, 1, white);
            int z = t % 16;
            R(47 - z / 2, 78 - z, 6, 2, silk);
            L(52 - z / 2, 79 - z, 47 - z / 2, 84 - z, silk);
            R(47 - z / 2, 84 - z, 6, 2, silk);
        }
    }
}
