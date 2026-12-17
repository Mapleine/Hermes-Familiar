using System;

namespace Moonleaf
{
    public partial class Library
    {
        public bool Playing;
        public static bool HitsRadio(int x, int y)
        {
            return x >= -19 && x <= 20 && y >= 81 && y <= 115 || x >= -21 && x <= -10 && y >= 64 && y <= 83;
        }

        public static bool HitsDial(int x, int y)
        {
            return x >= 3 && x <= 16 && y >= 90 && y <= 108;
        }

        void Observatory()
        {
            // A high clerestory, two carved pilasters and gathered velvet.
            E(88, 44, 73, 64, ink);
            E(88, 44, 71, 62, wood);
            E(88, 44, 70, 61, honey);
            E(88, 44, 69, 60, oak);
            E(88, 44, 66, 57, dk);
            E(88, 44, 64, 55, gold);
            E(88, 44, 63, 54, ink);
            E(88, 44, 62, 53, glass);
            R(26, 44, 125, 58, glass);
            // Solid window sill and wood backing extend under the desk and both shelves.
            R(17, 96, 143, 17, ink);
            R(20, 97, 137, 4, wood);
            R(20, 97, 137, 1, honey);
            R(20, 102, 137, 5, dk);
            R(20, 103, 137, 1, wood);
            for (int s = -1; s <= 1; s += 2)
            {
                int c = 88 + 28 * s;
                R(c - 2, -3, 5, 83, ink);
                R(c - 1, -2, 3, 80, wood);
                R(c - 1, -1, 1, 80, honey);
                D(c, 12, 4, 6, dk);
                D(c, 12, 2, 4, gold);
                for (int i = 1; i <= 6; i++)
                {
                    double theta = i * .184;
                    int u = 88 + s * (int)Math.Round(68 * Math.Sin(theta)), v = 44 - (int)Math.Round(59 * Math.Cos(theta));
                    D(u, v, 2, 2, ink);
                    D(u, v, 1, 1, gold);
                }
            }

            R(28, 12, 121, 4, dk);
            R(30, 13, 117, 1, honey);
            R(26, 61, 125, 4, ink);
            R(26, 62, 125, 2, oak);
            for (int s = -1; s <= 1; s += 2)
            {
                int p = 88 + 28 * s;
                D(p, 14, 6, 6, ink);
                D(p, 14, 4, 4, honey);
                D(p, 14, 2, 2, leaf);
                P(p, 13, mint);
            }

            D(88, -17, 9, 10, ink);
            D(88, -17, 7, 9, oak);
            D(88, -17, 6, 8, gold);
            D(88, -17, 5, 6, dk);
            D(88, -17, 4, 5, leaf);
            D(88, -18, 2, 3, mint);
            P(87, -19, white);
            Case(-5, -1);
            Case(145, 1);
            for (int s = -1; s <= 1; s += 2)
            {
                int x = 88 + s * 53;
                // Velvet follows the arch past the transom, down to the tieback.
                F(ink, x - 21 * s, -3, x - 11 * s, 2, x + 10 * s, 24, x + 8 * s, 107, x - 7 * s, 107, x + s, 65, x - 16 * s, 21, x - 21 * s, 8);
                F(0x842b51, x - 19 * s, 0, x - 11 * s, 5, x + 8 * s, 24, x + 6 * s, 105, x - 5 * s, 105, x + 2 * s, 65, x - 14 * s, 21, x - 19 * s, 8);
                F(red, x - 18 * s, 1, x - 10 * s, 6, x + 4 * s, 26, x + 2 * s, 61, x - 9 * s, 33);
                F(0x842b51, x - 12 * s, 7, x - 5 * s, 16, x + s, 54);
                L(x - 19 * s, 2, x - 14 * s, 21, gold, 2);
                L(x - 14 * s, 21, x + s, 60, gold, 2);
                L(x - 16 * s, 6, x - 10 * s, 25, pink);
                L(x - 10 * s, 25, x + 2 * s, 55, pink);
                D(x - 18 * s, 3, 4, 5, ink);
                D(x - 18 * s, 3, 3, 4, gold);
                D(x - 18 * s, 3, 1, 2, leaf);
                L(x, 65, x - 3 * s, 102, honey, 2);
                L(x + 2 * s, 65, x + s, 103, red, 2);
                B(x - 5, 59, 13, 6, honey);
                R(x - 4, 60, 11, 1, gold);
                D(x + 1, 62, 4, 5, dk);
                D(x + 1, 62, 2, 3, gold);
                L(x + 1, 62, x - 3 * s, 71, gold);
                D(x - 3 * s, 72, 2, 4, light);
                int bx = s < 0 ? 9 : 149;
                Tome(bx, 31, 19, 5, s < 0 ? red : leaf);
                Tome(bx + 2, 26, 15, 5, s < 0 ? leaf : red);
                // A little constellation suspended from each corner
                L(x - 9 * s, 17, x - 9 * s, 28, honey);
                D(x - 9 * s, 29, 3, 5, ink);
                D(x - 9 * s, 29, 2, 4, gold);
                P(x - 9 * s, 28, light);
            }
        }

        void DeskGarden()
        {
            Tome(160, 114, 27, 6, leaf);
            Tome(163, 108, 24, 6, sky);
            Tome(162, 102, 24, 5, red);
            O(175, 90, 8, 7, pine);
            E(175, 89, 6, 5, leaf);
            R(170, 86, 2, 5, mint);
            B(169, 81, 13, 4, tan);
            for (int i = -2; i <= 2; i++)
            {
                int x = 175 + 6 * i, y = 68 + (i * i * 3);
                L(175, 82, x, y, pine, 2);
                E(x - 2, y + 4, 3, 1, 0x81a85b);
                Flower(x, y, i % 2 == 0 ? paper : pink);
            }

            Twig(184, 82, 1, 7);
            Star(175, 90, 2, gold);
            for (int j = 0; j < 2; j++)
            {
                int x = j == 0 ? 26 : 148;
                D(x, 132, 9, 4, tan);
                D(x, 132, 7, 3, wood);
                D(x, 132, 3, 3, gold);
                P(x, 131, light);
            }
        }

        void RadioCabinet(int a)
        {
            // Wooden radio with a warm dial, striped grille and brass tuning wheel
            E(0, 113, 19, 2, deskWood);
            L(-12, 86, -19, 66, ink, 2);
            L(-12, 86, -19, 66, tan);
            O(-19, 66, 2, 2, gold);
            B(-14, 110, 7, 5, deskWood);
            B(9, 110, 7, 5, deskWood);
            B(-17, 84, 35, 29, ink);
            B(-19, 86, 39, 25, ink);
            R(-17, 86, 35, 25, deskOak);
            R(-18, 88, 37, 21, deskWood);
            R(-15, 85, 31, 2, deskGrain);
            R(-17, 87, 35, 1, gold);
            B(-16, 89, 33, 20, deskGrain);
            R(-14, 91, 29, 16, tan);
            B(-14, 91, 17, 16, dk);
            for (int i = 0; i < 5; i++)
            {
                R(-13, 92 + 3 * i, 15, 1, deskOak);
                R(-12, 92 + 3 * i, 13, 1, i % 2 == 0 ? deskGrain : tan);
            }

            B(4, 91, 11, 6, Playing ? mint : pine);
            for (int i = 0; i < 5; i++)
                R(5 + i * 2, 92, 1, 2, Playing ? leaf : 0x627682);
            R(5 + 2 * Station, 92, 1, 4, Playing ? red : honey);
            for (int dot = 0; dot < 4; dot++)
                R(-10 + 4 * dot, 85, 2, 2, Station == dot ? (Playing ? mint : light) : wood);
            O(9, 102, 4, 4, oak);
            E(9, 101, 3, 3, gold);
            L(9, 101, Playing ? 11 : 7, 99, dk);
            R(-12, 109, 24, 1, oak);
            P(11, 86, light);
            E(-5, 99, 4, 4, ink);
            if (Playing)
            {
                R(-7, 97, 2, 5, mint);
                R(-4, 97, 2, 5, mint);
            }
            else
                for (int i = 0; i <= 4; i++)
                    R(-7 + i, 96 + (i + 1) / 2, 1, 7 - 2 * ((i + 1) / 2), mint);
            P(-7, 98, white);
            if (Playing)
            {
                for (int i = 0; i < 2; i++)
                {
                    int k = (a + 12 * i) % 25;
                    int x = -8 + 13 * i + (int)(Math.Sin(.3 * k) * 3), y = 80 - k;
                    E(x, y, 3, 2, ink);
                    E(x, y, 2, 1, i == 0 ? mint : light);
                    R(x + 1, y - 7, 2, 8, i == 0 ? mint : light);
                    L(x + 2, y - 7, x + 5, y - 5, pink, 2);
                }
            }
        }
    }
}
