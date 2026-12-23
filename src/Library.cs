using System;
using System.Drawing;
using System.Drawing.Imaging;
using System.Runtime.InteropServices;

namespace Moonleaf
{
    public enum Mood
    {
        Idle,
        Reading,
        Researching,
        Thinking,
        Downloading,
        Writing,
        Composing,
        Approval,
        Complete,
        Error,
        Resting,
        Tea,
        Pet,
        Hello,
        Art,
        Study, Pointer, Typing, Processing, Permission, Delegating, Traveling, Incoming, Compressing
    }

    public partial class Library
    {
        public static bool IsComputer(Mood m)
        {
            return m >= Mood.Pointer && m <= Mood.Permission;
        }

        public const int W = 224, H = 180, X = 24, Y = 28;
        int shift;
        public int[] px = new int[W * H];
        int[] room;
        const int ink = 0x281932, dk = 0x42233c, wood = 0x753747, oak = 0xaf5450, honey = 0xe78a58, gold = 0xffbd60, light = 0xffedac, paper = 0xfff2d6, tan = 0xe3a36d, red = 0xc03955, pink = 0xff7580, mint = 0x7ce1bb, leaf = 0x38918a, pine = 0x235261, white = 0xfffdf1, sky = 0x62528f, navy = 0x302657;
        static int C(int c)
        {
            return c | unchecked((int)0xff000000);
        }

        void P(int x, int y, int c)
        {
            x += X + shift;
            y += Y;
            if (x >= 0 && x < W && y >= 0 && y < H)
                px[y * W + x] = C(c);
        }

        void R(int x, int y, int w, int h, int c)
        {
            x += X + shift;
            y += Y;
            for (int j = Math.Max(0, y); j < Math.Min(y + h, H); j++)
                for (int i = Math.Max(0, x); i < Math.Min(x + w, W); i++)
                    px[j * W + i] = C(c);
        }

        void L(int x, int y, int u, int v, int c, int size = 1)
        {
            int a = Math.Abs(u - x), b = -Math.Abs(v - y), sx = x < u ? 1 : -1, sy = y < v ? 1 : -1, e = a + b;
            for (;;)
            {
                R(x, y, size, size, c);
                if (x == u && y == v)
                    break;
                int f = 2 * e;
                if (f >= b)
                {
                    e += b;
                    x += sx;
                }

                if (f <= a)
                {
                    e += a;
                    y += sy;
                }
            }
        }

        void E(int x, int y, int a, int b, int c)
        {
            for (int j = -b; j <= b; j++)
            {
                int w = (int)(a * Math.Sqrt(1 - j * j / ((b + .28) * (b + .28))) + .36);
                R(x - w, y + j, 2 * w + 1, 1, c);
            }
        }

        void O(int x, int y, int a, int b, int color, int line = ink)
        {
            E(x, y, a, b, line);
            E(x, y, a - 1, b - 1, color);
        }

        void B(int x, int y, int w, int h, int c, int line = ink)
        {
            R(x, y, w, h, line);
            R(x + 1, y + 1, w - 2, h - 2, c);
        }

        void D(int x, int y, int w, int h, int c)
        {
            for (int j = -h; j <= h; j++)
            {
                int k = w * (h - Math.Abs(j)) / h;
                R(x - k, y + j, k * 2 + 1, 1, c);
            }
        }

        void F(int c, params int[] q)
        {
            int min = H, max = -Y, n = q.Length;
            for (int i = 1; i < n; i += 2)
            {
                min = Math.Min(q[i], min);
                max = Math.Max(q[i], max);
            }

            int[] z = new int[n / 2];
            for (int y = min; y <= max; y++)
            {
                int m = 0;
                for (int i = 0; i < n; i += 2)
                {
                    int j = (i + 2) % n, a = q[i + 1], b = q[j + 1];
                    if ((a <= y && y < b) || (b <= y && y < a))
                        z[m++] = q[i] + (y - a) * (q[j] - q[i]) / (b - a);
                }

                Array.Sort(z, 0, m);
                for (int i = 0; i + 1 < m; i += 2)
                    R(z[i], y, z[i + 1] - z[i] + 1, 1, c);
            }

            for (int i = 0; i < n; i += 2)
                L(q[i], q[i + 1], q[(i + 2) % n], q[(i + 3) % n], c);
        }

        void Star(int x, int y, int s, int c)
        {
            D(x, y, s / 2 + 1, s / 2 + 1, c);
            R(x - s, y, 2 * s + 1, 1, c);
            R(x, y - s - 1, 1, 2 * s + 3, c);
            P(x, y, white);
        }

        void Heart(int x, int y, int c)
        {
            // Two round lobes with a two-step notch and a tapered point.
            for (int s = -1; s <= 1; s += 2)
            {
                R(x + 2 * s - 1, y - 4, 3, 1, ink);
                R(x + 2 * s - 2, y - 3, 5, 4, ink);
                R(x + 5 * s, y - 2, 1, 2, ink);
            }
            for (int i = 0; i <= 4; i++)
            {
                R(x - 4 + i, y + i, 9 - 2 * i, 1, ink);
            }
            for (int s = -1; s <= 1; s += 2)
            {
                R(x + 2 * s - 1, y - 3, 3, 3, c);
                R(x + 4 * s, y - 2, 1, 2, c);
            }
            P(x, y - 1, c);
            for (int i = 0; i <= 3; i++)
            {
                R(x - 3 + i, y + i, 7 - 2 * i, 1, c);
            }
            P(x - 2, y - 2, white);
        }

        void Twig(int x, int y, int dir, int count)
        {
            for (int i = 0; i < count; i++)
            {
                int s = (i % 2 == 0 ? 1 : -1) * dir;
                L(x, y, x + s, y + 5, dk, 2);
                E(x + 3 * s, y + 2, 3, 2, ink);
                E(x + 3 * s, y + 2, 2, 1, i % 3 == 1 ? leaf : 0x649c65);
                L(x + s, y + 2, x + 4 * s, y + 1, i % 3 == 1 ? mint : 0xc1d66d);
                P(x + 5 * s, y, 0xb3ce77);
                x += s;
                y += 4;
            }
        }

        void Flower(int x, int y, int c)
        {
            E(x, y, 4, 3, dk);
            E(x, y, 3, 4, dk);
            for (int s = -1; s < 2; s += 2)
            {
                E(x + s * 2, y, 1, 1, c);
                E(x, y + s * 2, 1, 1, c);
            }

            E(x, y, 1, 1, gold);
            P(x, y, light);
        }

        void Tome(int x, int y, int w, int h, int c)
        {
            B(x, y - h, w, h, c);
            R(x + 1, y - h + 1, w - 2, 1, honey);
            R(x + 2, y - h + 2, w - 5, h - 3, tan);
            R(x + 3, y - h + 2, w - 6, h - 4, paper);
            R(x + w - 4, y - h + 2, 3, h - 3, c);
        }

        void Rail(int x, int y, int w, int timber=wood, int trim=oak, int grain=honey)
        {
            B(x, y, w, 7, timber);
            R(x + 1, y + 1, w - 2, 2, trim);
            R(x + 2, y + 1, w - 5, 1, grain);
            R(x + 3, y + 4, w - 6, 1, dk);
        }

        void Case(int x, int side)
        {
            B(x - 2, 38, 40, 85, wood);
            B(x, 40, 36, 77, dk);
            int[] colors =
            {
                0x964357,
                0x278087,
                0xe38753,
                0x73508a,
                0xbc5052,
                0x456c89,
                0x6a944f
            };
            Random rnd = new Random(x + 18);
            for (int j = 0; j < 3; j++)
            {
                int y = 61 + 24 * j;
                int t = x + 2;
                while (t < x + 32)
                {
                    int w = Math.Min(x + 35 - t, rnd.Next(4, 8)), h = rnd.Next(11, 19);
                    int c = colors[rnd.Next(colors.Length)];
                    B(t, y - h, w, h + 1, c);
                    R(t + 1, y - h + 2, 1, h - 3, 0xffbc81);
                    R(t + 1, y - 3, w - 2, 1, gold);
                    if (w > 4)
                    {
                        R(t + 1, y - h + 3, w - 2, 1, tan);
                        R(t + 2, y - h + 5, w - 4, 3, dk);
                        P(t + 2, y - h + 6, gold);
                    }

                    t += w;
                }

                Rail(x - 2, y, 40);
            }

            for (int i = 0; i < 2; i++)
            {
                int t = x - 2 + i * 36;
                B(t, 38, 6, 76, wood);
                R(t + 1, 39, 1, 71, oak);
                R(t + 3, 42, 1, 65, dk);
                for (int j = 0; j < 3; j++)
                {
                    B(t - 1, 40 + 24 * j, 8, 5, oak);
                    R(t, 41 + 24 * j, 6, 1, gold);
                }
            }

            Rail(x - 5, 34, 46);
            Rail(x - 3, 31, 42);
            int edge = side < 0 ? x : x + 35;
            O(edge, 29, 3, 4, oak);
            D(edge, 27, 2, 4, gold);
            P(edge, 25, light);
            for (int i = 0; i < 5; i++)
            {
                E(edge - i * side * 5, 34, 5, 3, pine);
                E(edge - i * side * 5, 32, 3, 2, 0x699c60);
                R(edge - i * side * 5, 31, 3, 1, 0xb9d779);
            }

            Twig(edge + side * 3, 34, side, 7);
            Twig(edge - side * 7, 35, -side, 3);
            Flower(edge - side * 2, 33, pink);
            Flower(edge - side * 13, 32, paper);
        }

        void Room()
        {
            Observatory();
            Random rnd = new Random(54);
            // An oversized leather-bound book forms the floor
            B(-12, 121, 200, 25, dk);
            B(-14, 138, 204, 7, deskWood);
            R(-11, 144, 198, 2, ink);
            R(-12, 140, 200, 2, red);
            R(-10, 140, 196, 1, deskGrain);
            B(-10, 125, 196, 14, tan);
            R(-7, 126, 190, 10, 0xffdc98);
            for (int i = 0; i < 75; i++)
                R(rnd.Next(-7, 160), rnd.Next(127, 137), rnd.Next(3, 23), 1, i % 3 == 0 ? paper : tan);
            for (int s = -1; s <= 1; s += 2)
            {
                int x = s == 1 ? 171 : -4;
                B(x, 123, 10, 18, deskWood);
                R(x + 1, 125, 8, 12, deskOak);
                R(x + 2, 125, 1, 13, deskGrain);
                D(x + 5, 132, 3, 5, dk);
                D(x + 5, 132, 2, 3, gold);
            }

            // Messenger bookmark, opposite the usage ledger.
            F(ink, 42,125, 54,125, 54,151, 48,147, 42,151);
            F(leaf, 43,126, 53,126, 53,149, 48,145, 43,149);
            R(44,130,1,16,mint);
            B(44,136,9,7,paper,pine);
            L(45,137,48,140,oak);
            L(51,137,48,140,oak);
            P(48,140,red);
            F(ink, 122, 125, 134, 125, 134, 151, 128, 147, 122, 151);
            F(red, 123, 126, 133, 126, 133, 149, 128, 145, 123, 149);
            R(124, 130, 1, 16, pink);
            D(128, 140, 2, 3, gold);
            Rail(-17, 119, 210, deskWood, deskOak, deskGrain);
            B(-19, 116, 214, 6, deskWood);
            R(-17, 117, 210, 1, deskGrain);
            R(-15, 119, 206, 1, deskOak);
            F(ink, -19, 116, -10, 107, 186, 107, 194, 116);
            F(deskOak, -16, 115, -9, 108, 185, 108, 191, 115);
            R(-11, 111, 197, 4, deskTop);
            for (int i = 0; i < 13; i++)
                R(rnd.Next(-10, 164), rnd.Next(110, 116), rnd.Next(3, 18), 1, deskGrain);
            B(65, 124, 46, 16, dk);
            B(67, 125, 42, 14, pine, gold);
            R(69, 127, 38, 10, 0x24616b);
            for (int s = -1; s <= 1; s += 2)
            {
                L(88 + s * 7, 132, 88 + s * 16, 132, honey);
                D(88 + s * 16, 132, 2, 2, gold);
                P(88 + s * 10, 130, light);
                P(88 + s * 10, 134, light);
            }

            D(88, 132, 8, 9, ink);
            D(88, 132, 7, 8, gold);
            D(88, 132, 6, 7, dk);
            Star(88, 132, 4, light);
            for (int i = 0; i < 2; i++)
            {
                int x = i == 0 ? -12 : 186;
                Twig(x, 118, i == 0 ? -1 : 1, 4);
                Flower(x, 119, i == 0 ? pink : light);
            }

            // brass reading lamp
            shift = 4;
            E(29, 111, 12, 2, wood);
            O(29, 109, 10, 2, honey);
            O(29, 107, 6, 2, gold);
            B(27, 85, 5, 23, honey);
            R(28, 89, 1, 16, light);
            O(29, 100, 4, 4, oak);
            D(29, 99, 2, 3, gold);
            O(29, 88, 6, 6, light);
            L(40, 87, 40, 97, dk);
            D(40, 97, 1, 2, gold);
            D(29, 72, 3, 5, ink);
            D(29, 72, 2, 4, gold);
            F(ink, 22, 73, 36, 73, 45, 88, 45, 90, 13, 90, 13, 88);
            F(0xc45443, 23, 74, 35, 74, 43, 88, 15, 88);
            F(0xff984c, 24, 75, 34, 75, 39, 87, 18, 87);
            F(0xffd362, 27, 75, 31, 75, 34, 87, 23, 87);
            R(16, 88, 27, 1, light);
            R(23, 74, 13, 1, gold);
            Star(28, 82, 2, white);
            shift = 0;
            DeskGarden();
            room = (int[])px.Clone();
        }

        public Library()
        {
            Room();
        }

        public Bitmap Bitmap(int scale)
        {
            Bitmap bmp = new Bitmap(W * scale, H * scale, PixelFormat.Format32bppArgb);
            var data = bmp.LockBits(new Rectangle(0, 0, bmp.Width, bmp.Height), ImageLockMode.WriteOnly, bmp.PixelFormat);
            int[] row = new int[bmp.Width];
            for (int j = 0; j < H; j++)
            {
                for (int i = 0; i < row.Length; i++)
                    row[i] = px[j * W + i / scale];
                for (int k = 0; k < scale; k++)
                    Marshal.Copy(row, 0, IntPtr.Add(data.Scan0, (j * scale + k) * data.Stride), row.Length);
            }

            bmp.UnlockBits(data);
            return bmp;
        }
    }
}
