using System;

namespace Moonleaf
{
    public partial class Library
    {
        internal int AstraCount;
        internal string AstraResult = "";

        // A double tug, a little gasp and then a much smaller typing rhythm.
        int AstraLift()
        {
            if (AstraResult != "") return 0;
            if (t < 6) return 0;
            if (t < 18) return new int[] { 3, 11, 20, 24, 21, 18, 20, 21, 16, 9, 4, 1 }[t - 6];
            return 0;
        }

        Reaction AstraReaction()
        {
            if (AstraResult == "done") return t < 9 ? Reaction.Hearts : Reaction.Happy;
            if (AstraResult != "") return Reaction.Standard;
            if (t >= 7 && t <= 14) return Reaction.Stars;
            return t >= 18 && (t - 18) % 40 >= 35 ? Reaction.Wink : Reaction.Standard;
        }

        void AstraStar(int x, int y)
        {
            // Wing tips beat faster than the star bobs.
            for (int s = -1; s <= 1; s += 2)
            {
                int a = x + 12 * s, b = y - 4 + Wave(6, 3);
                for (int j = 0; j < 3; j++)
                {
                    int tip = a + (9 - j * 2) * s;
                    L(a, y + j, tip, b + 4 * j, ink, 4);
                    L(a + 1, y + j + 1, tip + 1, b + 4 * j + 1, j == 2 ? 0xd6baff : silk, 2);
                }
            }
            for (int j = 0; j < 3; j++)
            {
                int r = 16 - 2 * j, d = 8 - j;
                F(j == 0 ? ink : j == 1 ? 0x9358d9 : 0xe4bbff,
                  x,y-r, x+d-2,y-5, x+r,y-3, x+d,y+4, x+r-5,y+r-2,
                  x,y+d+1, x-r+5,y+r-2, x-d,y+4, x-r,y-3, x-d+2,y-5);
            }
            D(x, y - 6, 2, 4, white);
            for (int s = -1; s <= 1; s += 2)
            {
                int a = x + 4 * s;
                E(a + s, y + 4, 2, 1, pink);
                if (t % 32 < 29) O(a, y + 1, 1, 2, ink);
                else L(a - 1, y + 1, a + 1, y + 1, ink);
                L(x, y + 4, x + s, y + 3, dk);
            }
        }

        void StarStrings(int x)
        {
            int lift = AstraLift();
            bool working = AstraResult == "";
            int fly = working ? Math.Max(0, 6 - t) : Math.Max(0, t - 9);
            int cy = 13 + Wave(18, 2) - Math.Min(21, fly * fly) - lift / 5;
            int tilt = working && t >= 18 ? Wave(8, 3) : 0;
            int reach = working ? Math.Min(6, t) : Math.Max(0, 6 - t);
            // Strings and key presses share a phase. The knots follow the paws.
            for (int s = -1; s <= 1; s += 2)
            {
                int a = x + s * (16 + lift / 2 + Wave(16, 2));
                int b = 108 - lift + tilt * s;
                Sleeve(a, b, x + s * 20, 104);
                int tip = x + s * 39, top = cy + 6 + tilt * s;
                if (fly >= 5) continue;
                L(x, cy + 6, tip, top, ink, 3);
                L(x, cy + 7, tip, top + 1, gold);
                D(tip, top, 3, 4, ink);
                D(tip, top, 2, 3, light);
                if (reach > 0)
                {
                    int end = top + (b - top) * reach / 6;
                    int bend = Math.Min(end, Math.Min(85, b - 10));
                    L(tip, top, tip, bend, light);
                    if (end > bend) L(tip, bend, a, end, light);
                    Star(tip, top + (bend - top) * (t % 12) / 12, 2, gold);
                }
            }
            if (fly < 5) AstraStar(x, cy);
            else if (fly <= 7) Star(x, cy + 3, 8 - fly, light);
            // A tiny violet keyboard. Each additional assignment adds a lit key.
            B(x - 26, 107, 53, 14, 0x8258bb);
            B(x - 25, 107, 51, 11, navy);
            for (int i = -5; i <= 5; i++)
            {
                int a = x + 4 * i;
                R(a - 1, 109, 3, 3, (t / 2) % 11 == i + 5 ? mint : 0xb9a2fa);
                R(a - 1, 113, 3, 2, silk);
            }
            int keys = Math.Min(9, Math.Max(1, AstraCount));
            for (int i = 0; i < keys; i++)
                D(x + (2 * i - keys + 1) * 2, 118, 1, 1, light);
            for (int s = -1; s <= 1; s += 2)
            {
                int a = x + s * (16 + lift / 2 + Wave(16, 2));
                int b = 108 - lift + tilt * s;
                Paw(a, b);
                if (reach == 6) Star(a - s * 4, b - 3, 2, gold);
            }
            if (AstraResult == "done") Heart(x + 33, 82 - t * 2, pink);
            if (AstraResult == "failed") D(x + 26, 58 + t % 8, 2, 4, 0x6fe7ff);
            if (AstraResult == "cancelled") Star(x + 32, 77 - t, 2, mint);
        }
    }
}
