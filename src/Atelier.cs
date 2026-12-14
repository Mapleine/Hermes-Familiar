using System;
using System.Collections.Generic;

namespace Moonleaf
{
    public partial class Library
    {
        public int Station, Theme;
        public static readonly string[] Themes =
        {
            "Rosewood",
            "Matcha grove",
            "Blue porcelain",
            "Sakura milk",
            "Blackberry ink",
            "Harvest gold",
            "Follow the sky",
            "Peacock tea",
            "Lilac lemonade",
            "Sea glass",
            "Midnight festival"
        };
        static readonly int[][] Colors =
        {
            new[]
            {
                ink,
                dk,
                wood,
                oak,
                honey,
                gold,
                light,
                red,
                pink,
                pine,
                leaf,
                mint,
                0x8f304f,
                0x842b51,
                0xcb6950,
                0x964357,
                0x278087,
                0xe38753,
                0x73508a,
                0xbc5052,
                0x456c89,
                0x6a944f
            },
            new[]
            {
                0x1b2833,
                0x263c3d,
                0x3d5b4c,
                0x66845a,
                0xacc77c,
                0xffcc71,
                0xffedb0,
                0xaf4256,
                0xf78d7b,
                0x224148,
                0x39847c,
                0x8ddeb6,
                0x6c3242,
                0x722e4b,
                0x879962,
                0xa45a4b,
                0x459181,
                0xdaac60,
                0x726784,
                0xa94751,
                0x4f7486,
                0x9db468
            },
            new[]
            {
                0x191c38,
                0x243260,
                0x37578b,
                0x5a83b1,
                0x8fc3df,
                0xffca73,
                0xffefc7,
                0x35619a,
                0x84b8e9,
                0x30375e,
                0x4392a5,
                0x94f9e6,
                0x213f73,
                0x253b74,
                0x7192bc,
                0x9e5e80,
                0x53a6b9,
                0xe7ac65,
                0x6d73ae,
                0xb75d78,
                0x3b619f,
                0x68a495
            },
            new[]
            {
                0x361f3d,
                0x602f52,
                0xa65072,
                0xde7e95,
                0xffb9ad,
                0xffcf87,
                0xfff3cb,
                0xcc3867,
                0xff93b6,
                0x385969,
                0x539992,
                0xafe9c9,
                0xa9446e,
                0x9e4066,
                0xe999a1,
                0xa04c6c,
                0x62a8a0,
                0xf69a76,
                0x946698,
                0xe56689,
                0x8285b1,
                0x99bd7b
            },
            new[]
            {
                0x14152b,
                0x282345,
                0x483360,
                0x76508e,
                0xb082c2,
                0xf1b575,
                0xffebac,
                0x893e89,
                0xeb81b6,
                0x2c3856,
                0x397093,
                0x8bdbcb,
                0x663773,
                0x4b285a,
                0x875a9e,
                0x824b7c,
                0x36758b,
                0xc78a61,
                0x655899,
                0xaa557c,
                0x476297,
                0x57847a
            },
            new[]
            {
                0x301f2c,
                0x492938,
                0x86422e,
                0xc06334,
                0xec9c4d,
                0xffcb5a,
                0xffefa7,
                0xbd3237,
                0xf97556,
                0x334949,
                0x54885f,
                0xbed375,
                0x892e2b,
                0x812e31,
                0xca723c,
                0x9c3735,
                0x448878,
                0xe68b33,
                0x754874,
                0xcb5836,
                0x495989,
                0x95ac4c
            },
            null, // 6 is the saved automatic option
            new[]
            {
                0x1d1935,
                0x363051,
                0x67465c,
                0xa2574e,
                0xe99762,
                0xffd077,
                0xfff1c1,
                0x146167,
                0x42c4ad,
                0x18344e,
                0x227185,
                0x93efd7,
                0x184461,
                0x164854,
                0xbf7752,
                0x336870,
                0x1a8791,
                0xf4a356,
                0x835c99,
                0xe36c69,
                0x4474ab,
                0x57955d
            },
            new[]
            {
                0x302040,
                0x473059,
                0x6f5084,
                0x9772ab,
                0xd4a0c9,
                0xffd369,
                0xfff1ae,
                0xe98a44,
                0xffc974,
                0x314661,
                0x417f8a,
                0xa2e6ce,
                0x935578,
                0x86537a,
                0xd98c85,
                0x8d679f,
                0x459d9c,
                0xe9ab68,
                0xa376bf,
                0xe77a87,
                0x607aa0,
                0x95b471
            },
            new[]
            {
                0x182b42,
                0x26425a,
                0x376481,
                0x508ea4,
                0x89c8c3,
                0xffc68b,
                0xfff3cc,
                0xdb5a59,
                0xff9581,
                0x234362,
                0x327889,
                0x84eed2,
                0x9b3c5c,
                0x9f4256,
                0xe48269,
                0x526792,
                0x277b78,
                0xf5a16c,
                0x8a76b3,
                0xdc6374,
                0x4672ac,
                0x72ab77
            },
            new[]
            {
                0x160f31,
                0x29204d,
                0x393468,
                0x53468b,
                0x8674bc,
                0xffa952,
                0xffe3a5,
                0xb32462,
                0xff6390,
                0x193e59,
                0x1d958a,
                0x5deac0,
                0x742358,
                0x822455,
                0xd75969,
                0x613968,
                0x1a8595,
                0xee754f,
                0x8155b3,
                0xcf4e77,
                0x4463b7,
                0x6c974e
            }
        };
        public static int ThemeAt(int choice, int time)
        {
            return choice == 6 ? (time == 1 ? 3 : time == 2 ? 1 : time == 3 ? 5 : 4) : Math.Max(0, Math.Min(Themes.Length - 1, choice));
        }

        public static int Tone(int option, int slot)
        {
            return Colors[ThemeAt(option, LightAt(DateTime.Now))][slot];
        }

        // Reserved sprite swatches keep the wardrobe independent of the wood and drapery.
        const int ribbon = 0x010101, ribbonLight = 0x010102, ribbonShade = 0x010103, jacket = 0x010104, vest = 0x010105, jewel = 0x010106, blouse = 0x010107, hem = 0x010108;
        static readonly int[][] Wardrobes =
        {
            new[]
            {
                0xc03955,
                0xff7580,
                0x802745,
                0x235261,
                0x38918a,
                0x7ce1bb,
                0xfff3dd,
                0xe1b4ae
            },
            new[]
            {
                0xba3757,
                0xff8990,
                0x75234b,
                0x293f59,
                0x41767c,
                0x93f1d9,
                0xfff4de,
                0xe5b69f
            },
            new[]
            {
                0xb72f51,
                0xff8083,
                0x731e45,
                0x343055,
                0x725396,
                0xffd589,
                0xffeae3,
                0xd9adc0
            },
            new[]
            {
                0x156970,
                0x51d9be,
                0x1b3959,
                0x452e54,
                0x875078,
                0xffb555,
                0xfff7db,
                0xe5bc9e
            },
            new[]
            {
                0xd3712d,
                0xffc672,
                0x923749,
                0x213858,
                0x298d8d,
                0x7beccc,
                0xf4ebff,
                0xbda9d9
            },
            new[]
            {
                0x236888,
                0x6fd4da,
                0x223767,
                0x40334d,
                0x96506b,
                0x97ede6,
                0xfff6dc,
                0xe1b5a0
            },
            null,
            new[]
            {
                0xc34168,
                0xff9295,
                0x72244c,
                0x343454,
                0x786194,
                0x89f0dc,
                0xfff1d2,
                0xe1af9f
            },
            new[]
            {
                0x196a77,
                0x52dcc4,
                0x1f3967,
                0x53314f,
                0x9c4874,
                0xffcb63,
                0xfff0db,
                0xe3b298
            },
            new[]
            {
                0x973558,
                0xfa7b89,
                0x602450,
                0x223b59,
                0x345d91,
                0xffcb6b,
                0xfff3dd,
                0xd8b59e
            },
            new[]
            {
                0xdf6631,
                0xffd36a,
                0x9a2852,
                0x16415a,
                0x288e96,
                0x6dfde0,
                0xfde8ff,
                0xc191bc
            }
        };
        int lastTheme = -1;
        readonly Dictionary<int, int> inks = new Dictionary<int, int>();
        void Tint()
        {
            int selected = ThemeAt(Theme, Daylight);
            if (lastTheme != selected)
            {
                inks.Clear();
                for (int j = 0; selected != 0 && j < Colors[0].Length; j++)
                    inks[C(Colors[0][j])] = C(Colors[selected][j]);
                for (int i = 0; i < 8; i++)
                    inks[C(ribbon + i)] = C(Wardrobes[selected][i]);
                lastTheme = selected;
            }

            for (int j = 0; j < px.Length; j++)
            {
                int v;
                if (px[j] != 0 && inks.TryGetValue(px[j], out v))
                    px[j] = v;
            }
        }

        void Typewriter()
        {
            // The keyboard faces her, the carriage and enamel rear plate face us.
            int k = t % 20, dx = k < 16 ? k - 7 : 8 - (k - 16) * 4;
            B(63, 95, 51, 16, dk);
            R(65, 96, 47, 9, pine);
            for (int r = 0; r < 2; r++)
                for (int j = 0; j < 10; j++)
                    E(68 + 4 * j + r, 97 + r * 3, 1, 1, k % 10 == j ? gold : silk);
            Hand(69 + Wave(12, 4), 96 + Wave(6, 2), 60, 107);
            Hand(107 + Wave(10, 3), 96 - Wave(6, 2), 115, 107);
            B(62, 104, 53, 15, pine);
            R(64, 105, 49, 3, leaf);
            R(64, 115, 49, 2, dk);
            int x = 88 + dx;
            B(x - 24, 101, 49, 6, plum);
            R(x - 21, 102, 43, 1, lilac);
            for (int s = -1; s <= 1; s += 2)
            {
                B(x + s * 24 - 2, 100, 5, 8, dk);
                R(x + s * 24 - 1, 102, 3, 2, oak);
            }

            L(x + 18, 101, x + 24, 94, ink, 2);
            R(x + 23, 94, 6, 2, gold);
            B(x - 13, 94 - (t / 20) % 4, 27, 12 + (t / 20) % 4, tan);
            R(x - 12, 95 - (t / 20) % 4, 25, 9 + (t / 20) % 4, paper);
            R(x - 12, 101, 25, 3, 0xffdc98);
            L(x + 8, 95 - (t / 20) % 4, x + 12, 99 - (t / 20) % 4, tan);
            B(x - 21, 104, 43, 4, oak);
            R(x - 20, 105, 41, 1, honey);
            for (int i = 0; i < 3; i++)
            {
                R(66, 110 + i * 2, 9, 1, leaf);
                R(102, 110 + i * 2, 9, 1, leaf);
            }

            B(79, 109, 19, 7, dk, gold);
            R(82, 112, 13, 1, honey);
            D(88, 112, 4, 3, dk);
            Star(88, 112, 2, light);
            if (k >= 16)
                Star(x + 26, 89, 2, gold);
        }

        void Butterfly()
        {
            // A four-lobed swallowtail, with the thorax stationary through each wingbeat.
            int f = t % 40;
            int x = 110 + (int)Math.Round(22 * Math.Pow(Math.Sin(f * Math.PI / 40), 2));
            int y = 94 - (int)Math.Round(34 * Math.Pow(Math.Sin(f * Math.PI / 40), 2)) + Wave(10, 2);
            int a = new[]
            {
                12,
                9,
                5,
                3,
                6,
                11,
                13,
                12
            }[t % 8];
            for (int s = -1; s <= 1; s += 2)
            {
                int u = s * a;
                F(ink, x, y - 1, x + u / 2, y - 9, x + u, y - 12, x + u, y - 5, x + u * 3 / 4, y, x + u / 3, y + 2, x, y + 1);
                F(0x5684d4, x + s, y - 1, x + u / 2, y - 7, x + u - s, y - 10, x + u - s, y - 5, x + u * 2 / 3, y - 1, x + 2 * s, y);
                F(0x6ce5ed, x + 2 * s, y - 2, x + u - s * 2, y - 8, x + u - s * 2, y - 5, x + u / 2, y - 2);
                E(x + u * 2 / 3, y + 4, Math.Max(1, a / 3), 5, ink);
                E(x + u * 2 / 3, y + 4, Math.Max(1, a / 3 - 1), 4, 0xa88be3);
                L(x + u * 2 / 3, y + 7, x + u * 3 / 4, y + 10, ink);
                P(x + u * 3 / 4, y + 10, light);
                L(x + s, y, x + u * 2 / 3, y + 2, dk);
                if (a > 6)
                {
                    D(x + u * 2 / 3, y + 4, 1, 2, gold);
                    R(x + u - 2 * s, y - 8, 2, 2, white);
                    P(x + u - s, y - 4, light);
                }

                L(x, y - 3, x + 3 * s, y - 7, ink);
                P(x + 3 * s, y - 7, gold);
            }

            E(x, y + 1, 1, 5, ink);
            E(x, y - 3, 1, 1, dk);
            R(x, y, 1, 4, honey);
            if (t % 10 < 5)
                Star(x + 16, y - 6, 1, white);
        }

        void CatDJ(int a)
        {
            for (int s = -1; s <= 1; s += 2)
            {
                L(141, 83, 141 + 7 * s, 85, ink, 2);
                L(141 + 7 * s, 85, 141 + 10 * s, 91, ink, 2);
                L(141, 84, 141 + 6 * s, 85, gold);
                O(141 + 10 * s, 94, 3, 5, pine);
                R(141 + 10 * s - 1, 92, 3, 4, mint);
            }

            int x = 151 + Wave(12, 2), y = 81 - a % 10;
            E(x, y, 2, 1, light);
            R(x + 1, y - 5, 1, 6, light);
            R(x + 1, y - 5, 4, 2, gold);
        }
    }
}
