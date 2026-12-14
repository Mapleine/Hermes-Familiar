using System;

namespace Moonleaf
{
    public partial class Library
    {
        void Telephone(int x, int y)
        {
            const int cherry = 0xd33149, gloss = 0xff8880, dark = 0x85203d;
            int h = y + Wave(16, 1);
            Hand(70, 109, 63, 106);
            Sleeve(x + 30, h + 8, 113, 106);
            // Curled cord from the earpiece to the back of the dial.
            for (int i = 0; i <= 33; i++)
            {
                int a = 121 - i * i / 40, b = h + 14 + i * 4 / 5 + (i % 4 < 2 ? 1 : -1);
                E(a, b, 1, 1, ink);
                P(a, b, 0x98637e);
            }

            B(72, 110, 34, 9, dark);
            B(74, 101, 30, 15, cherry);
            for (int s = -1; s <= 1; s += 2)
                B(86 + s * 11, 97, 5, 7, cherry);
            R(76, 102, 26, 2, gloss);
            O(89, 109, 9, 7, paper, dark);
            for (int j = 0; j < 10; j++)
            {
                double q = j * Math.PI / 5;
                E(89 + (int)Math.Round(7 * Math.Cos(q)), 109 + (int)Math.Round(5 * Math.Sin(q)), 1, 1, ink);
            }

            E(89, 109, 3, 2, cherry);
            // The handset curves from her ear to her cheek.
            L(x + 27, h - 7, x + 29, h + 6, ink, 7);
            L(x + 29, h + 6, x + 18, h + 14, ink, 7);
            L(x + 28, h - 6, x + 30, h + 7, cherry, 5);
            L(x + 30, h + 7, x + 19, h + 15, cherry, 5);
            L(x + 31, h - 4, x + 32, h + 6, gloss);
            O(x + 26, h - 4, 6, 8, cherry);
            E(x + 24, h - 5, 3, 6, dark);
            R(x + 26, h - 10, 4, 2, gloss);
            O(x + 18, h + 14, 7, 5, cherry);
            E(x + 16, h + 13, 4, 3, dark);
            R(x + 19, h + 11, 4, 1, gloss);
            Paw(x + 32, h + 8);
            if (t % 16 < 9)
            {
                L(x + 35, h - 8, x + 39, h - 11, light, 2);
                L(x + 36, h - 4, x + 42, h - 4, light, 2);
            }
        }

        void Blossom(int x, int y, int c, int hi)
        {
            for (int pass = 0; pass < 2; pass++)
                for (int j = 0; j < 6; j++)
                {
                    double q = j * Math.PI / 3;
                    int a = x + (int)Math.Round(4 * Math.Cos(q)), b = y + (int)Math.Round(4 * Math.Sin(q));
                    E(a, b, 4 - pass, 4 - pass, pass == 0 ? ink : c);
                    if (pass == 1)
                        E(a - 1, b - 1, 1, 1, hi);
                }

            O(x, y, 3, 3, 0xffb336, 0x9e482d);
            E(x - 1, y - 1, 1, 1, 0xfffa9a);
        }

        void Bouquet(int u)
        {
            Sleeve(75, 109, 62, 106);
            Sleeve(101, 109, 112, 106);
            int a = 88 + u;
            F(ink, 61, 95, 115, 95, 95, 118, 81, 118);
            F(paper, 64, 96, 112, 96, 94, 116, 82, 116);
            for (int s = -1; s <= 1; s += 2)
            {
                F(0x235943, 88, 108, a + 31 * s, 88, a + 24 * s, 102);
                L(88, 108, a + 28 * s, 92, 0x8ade78, 2);
                Blossom(a + s * 21, 96, 0xe64974, 0xffb8b9);
                Blossom(a + s * 10, 91, 0xffb45e, white);
            }

            Blossom(a, 99, 0xfd7296, white);
            Bow(88, 109, -1);
            Bow(88, 109, 1);
            D(88, 109, 3, 3, gold);
            Paw(74, 109);
            Paw(102, 109);
        }

        void Sleigh(DateTime local)
        {
            // A twelve-second crossing every seven minutes, independent of frame rate.
            double p = local.TimeOfDay.TotalSeconds % 420;
            if (p >= 12)
                return;
            int x = 10 + (int)(p * 14), y = 32 + (int)(2 * Math.Sin(p)), k = (int)(p * 6);
            const int fur = 0x914437, coat = 0xe12542, trim = 0xffdc66;
            for (int j = 0; j < 4; j++)
                Star(x - 16 - j * 6, y - 3 + (j * 5 + k / 3) % 7, 1 + (k + j) % 2, white);
            int d = x + 27, h = y - 3 + (k % 4 < 2 ? 1 : -1);
            L(x + 9, y, d, h, trim);
            O(d, h, 6, 3, fur);
            L(d + 3, h, d + 6, h - 6, fur, 3);
            O(d + 7, h - 5, 4, 3, fur);
            P(d + 8, h - 6, white);
            E(d + 11, h - 5, 1, 1, coat);
            L(d + 5, h - 7, d + 2, h - 11, 0x653427, 2);
            R(d + 5, h - 12, 1, 5, 0x653427);
            for (int s = -1; s <= 1; s += 2)
                L(d + s * 3, h + 2, d + s * (k % 4 < 2 ? 7 : 2), h + 5, ink, 2);
            R(d + 3, h - 3, 3, 2, trim);
            O(x - 6, y - 4, 6, 6, 0x97503a);
            O(x + 2, y - 5, 5, 6, coat);
            E(x + 3, y - 10, 4, 4, white);
            R(x + 2, y - 12, 5, 3, 0xffbd92);
            P(x + 5, y - 11, ink);
            F(coat, x - 4, y - 14, x - 3, y - 17, x + 2, y - 18, x + 6, y - 13, x, y - 13);
            R(x - 1, y - 14, 8, 2, white);
            E(x - 5, y - 14, 1, 1, white);
            F(ink, x - 13, y - 5, x + 11, y - 2, x + 7, y + 5, x - 9, y + 5);
            F(coat, x - 11, y - 4, x + 9, y - 1, x + 6, y + 4, x - 8, y + 4);
            L(x - 12, y - 5, x + 10, y - 2, trim);
            R(x - 10, y + 6, 20, 1, trim);
            L(x + 9, y + 6, x + 12, y + 3, trim);
            D(x, y, 2, 2, trim);
        }
    }
}
