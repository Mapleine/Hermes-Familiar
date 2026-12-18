using System;

namespace Moonleaf
{
    public partial class Library
    {
        void SpellOrb(int x, int y, int r)
        {
            // Glassy green rim, a warm ember and a moving point of reflected light.
            O(x, y, r, r, 0x53fa70, 0x1dad62);
            E(x, y, r - 2, r - 2, 0xc2ff91);
            E(x, y - 1, r - 3, r - 3, 0x89e596);
            int flicker = Wave(6, 1);
            E(x, y + 2, r / 2, r / 2, 0xf57935);
            D(x + flicker, y + 1, r / 2 - 1, r - 2, 0xff9732);
            D(x, y + 2, 2, 3, 0xffeb52);
            L(x - r + 2, y - 2, x - 2, y - r + 2, white, 2);
            P(x + r - 3, y + 2, white);
        }

        void Pip(int x, int y)
        {
            // Mint bob, twin coiled buns, porcelain ear pads and a signal sprout.
            int teal = 0x236078;
            int sea = 0x43b7aa;
            int foam = 0x90f3cb;
            int k = (t - 22) % 36;
            L(x, y - 14, x + 3, y - 20, ink, 2);
            Star(x + 4, y - 21, 3, 0xaaff6b);
            for (int s = -1; s <= 1; s += 2)
            {
                int a = x + 14 * s;
                O(a, y - 10, 7, 7, teal);
                E(a, y - 11, 5, 5, sea);
                E(a - 1, y - 12, 3, 3, foam);
                P(a - 2, y - 13, white);
                L(a - s, y - 7, a + 4 * s, y + 7, teal, 3);
                L(a, y - 7, a + 5 * s, y + 5, foam);
                D(a + 5 * s, y + 7, 2, 3, gold);
            }
            O(x, y - 2, 17, 15, teal);
            E(x, y - 4, 15, 12, sea);
            E(x - 1, y - 6, 13, 9, foam);
            O(x, y + 1, 13, 11, peach);
            E(x, y + 2, 12, 9, skin);
            for (int s = -1; s <= 1; s += 2)
            {
                int a = x + s * 6;
                E(x + s * 9, y + 5, 3, 1, 0xff9482);
                if (k >= 25 || k == 10)
                {
                    L(a - 2, y + 2, a, y, ink, 2);
                    L(a, y, a + 2, y + 2, ink, 2);
                }
                else
                {
                    E(a, y + 1, 3, 4, 0x392854);
                    R(a - 2, y - 3, 5, 1, ink);
                    P(a + 3 * s, y - 3, ink);
                    R(a - 1, y + 3, 3, 2, 0x9867d7);
                    R(a - 2, y - 2, 2, 2, white);
                    P(a + 1, y + 2, white);
                }
                F(teal, x, y - 12, x + 14 * s, y - 7, x + 12 * s, y + 1, x + 8 * s, y - 5, x + s, y - 4);
                F(foam, x, y - 12, x + 13 * s, y - 8, x + 12 * s, y - 2, x + 8 * s, y - 6, x, y - 5);
                L(x + 5 * s, y - 10, x + 9 * s, y - 11, white);
                O(x + 15 * s, y + 1, 3, 6, silk);
                R(x + 15 * s - 1, y - 1, 3, 4, 0x9466cc);
                L(x, y + 6, x + s, y + 7, dk);
                P(x + 2 * s, y + 6, dk);
            }
            D(x, y - 7, 3, 5, sea);
            D(x, y - 8, 2, 5, foam);
            Star(x + 11, y - 6, 2, 0xffec67);
            // Pip taps out the next spell on a miniature floating terminal.
            O(x, y + 15, 11, 5, 0x865fb2);
            D(x, y + 13, 3, 3, gold);
            B(x - 14, y + 16, 29, 9, teal, 0x99ffdf);
            R(x - 12, y + 23, 25, 1, sea);
            for (int i = 0; i <= 4; i++)
            {
                R(x - 10 + i * 4, y + 19, 3, 2, k / 2 % 5 == i ? light : mint);
            }
            for (int s = -1; s <= 1; s += 2)
            {
                int tap = k < 25 ? Wave(6, 1) * s : -2;
                O(x + 10 * s, y + 16 + tap, 3, 2, silk);
            }
            if (k >= 25)
            {
                int progress = k - 25;
                int a = x - 17 - progress * 4;
                int b = y + 16 + progress * 4 - progress * (10 - progress) / 2;
                B(a - 5, b - 3, 11, 7, paper, teal);
                L(a - 4, b - 2, a, b + 1, rose);
                L(a + 4, b - 2, a, b + 1, rose);
                Star(a + 7, b - 4, 1, mint);
            }
        }

        void Summon(int x)
        {
            int lift = Math.Min(15, Math.Min(t * 2, Math.Max(0, 24 - t) * 3));
            int hand = 106 - lift;
            int left = x - 18 - lift / 2;
            int right = x + 18 + lift / 2;
            int stroke = (t - 22) % 18;
            int nib = x + 3 + (stroke % 6) * 2;
            int rowY = 106 + stroke / 6 * 3;
            Sleeve(left, hand, x - 20, 106);
            Sleeve(t < 22 ? right : nib + 7, t < 22 ? hand : rowY, x + 20, 106);
            // The open grimoire remains on the desk throughout the hand-off.
            for (int s = -1; s <= 1; s += 2)
            {
                int edge = x + 20 * s;
                F(ink, x, 103, edge, 99, edge + 3 * s, 114, x, 118);
                F(0x704294, x, 104, edge, 101, edge + 2 * s, 113, x, 117);
                F(paper, x, 103, edge - 2 * s, 100, edge, 111, x, 115);
                for (int i = 0; i <= 2; i++)
                {
                    int row = 106 + i * 3;
                    L(x + 3 * s, row, x + 15 * s, row - 2, i == t / 3 % 3 ? leaf : tan);
                }
            }
            R(x - 1, 103, 3, 14, wood);
            D(x, 111, 3, 4, gold);
            D(x, 111, 2, 2, mint);
            Paw(left, hand);
            if (t < 22)
            {
                Paw(right, hand);
            }
            else
            {
                // Hermes copies each incoming note with a feather pen.
                Paw(nib + 7, rowY);
                L(nib, rowY, nib + 19, rowY - 18, ink, 2);
                L(nib, rowY, nib + 19, rowY - 18, gold);
                F(pine, nib + 9, rowY - 10, nib + 12, rowY - 19, nib + 23, rowY - 23, nib + 20, rowY - 13);
                F(mint, nib + 10, rowY - 11, nib + 13, rowY - 18, nib + 22, rowY - 22, nib + 18, rowY - 14);
                L(nib + 9, rowY - 10, nib + 19, rowY - 19, white);
                P(nib + 13, rowY - 16, leaf);
            }
            if (t < 20)
            {
                // Eight embers orbit her, then converge over the calico.
                int pull = Math.Max(0, t - 13);
                int cx = x + (147 - x) * pull / 7;
                int cy = 67 - 19 * pull / 7 - 2 * pull * (7 - pull);
                int rx = 60 - pull * 8;
                int ry = 42 - pull * 5;
                for (int i = 0; i <= 7; i++)
                {
                    double angle = (i * 4 + t) * Math.PI / 16;
                    int a = cx + (int)Math.Round(rx * Math.Cos(angle));
                    int b = cy + (int)Math.Round(ry * Math.Sin(angle));
                    int r = Math.Min(9, 4 + t - i / 2) - pull / 2;
                    if (r > 4)
                    {
                        SpellOrb(a, b, r);
                    }
                    else
                    {
                        Star(a, b, r, mint);
                    }
                }
            }
            else if (t < 22)
            {
                D(147, 48, 20, 24, mint);
                Star(147, 48, 17, white);
            }
            else
            {
                Pip(147, 49 + Wave(20, 2));
                if (t < 31)
                {
                    for (int s = -1; s <= 1; s += 2)
                    {
                        Star(147 + s * (t + 1), 49 - s * 11, 3 - (t - 22) / 3, mint);
                        Star(147 - s * 8, 49 + s * (t + 1), 3 - (t - 22) / 3, gold);
                    }
                }
            }
        }
    }
}
