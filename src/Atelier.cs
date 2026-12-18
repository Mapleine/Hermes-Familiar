using System;
using System.Collections.Generic;

namespace Moonleaf
{
    public partial class Library
    {
        public int Station, Theme;
        public bool LampOn = true, PlayingRibbon;

        void Shade()
        {
            F(0x874256, 27,74,39,74,47,88,19,88);
            F(0xab5962, 29,75,37,75,43,87,22,87);
            R(20,88,27,1,wood);
            // Cool frosted glass and a dark filament beneath the shade.
            R(28, 91, 11, 1, 0x92859e);
            R(29, 92, 9, 1, 0xcec6db);
            R(30, 93, 7, 1, 0xe1dcea);
            R(31, 94, 5, 1, 0x92859e);
            P(30, 92, white);
            P(32, 91, plum);
            P(34, 91, plum);
            P(33, 92, plum);
            D(33,82,2,3,honey);
            P(33,81,light);
        }

        readonly int[] skylight=new int[W*H];
        static int Dim(int c)
        {
            int r=((c>>16)&255)*82/100+4;
            int g=((c>>8)&255)*77/100+4;
            int b=(c&255)*85/100+13;
            return C((r<<16)|(g<<8)|b);
        }
        public const int Automatic = 8;
        public static readonly string[] Themes =
        {
            "Moonleaf", "Rosewood", "Periwinkle", "Antique", "Seabreeze",
            "Honeydew", "Starlight", "Patisserie", "Follow the sky"
        };

        // Pre-1.3 settings stored a single numeric index. Keep the original room
        // and the automatic option, and choose the nearest family for retired colors.
        static readonly int[] LegacyThemes = { 0,5,2,1,3,5,Automatic,4,2,4,6 };
        public static int LoadTheme(int saved, bool legacy)
        {
            if (legacy) return saved >= 0 && saved < LegacyThemes.Length ? LegacyThemes[saved] : 0;
            return saved >= 0 && saved < Themes.Length ? saved : 0;
        }

        // Outline / shadow / three wood tones / metal / light / two velvet tones /
        // three enamel tones / folds / desk / seven bindings / pages / plaque / lamp.
        static readonly int[][] Colors =
        {
            new[] { ink,dk,wood,oak,honey,gold,light,red,pink,pine,leaf,mint,0x842b51,0xcb6950,
                0x964357,0x278087,0xe38753,0x73508a,0xbc5052,0x456c89,0x6a944f,
                tan,0xffdc98,0x24616b,0xc45443,0xff984c,0xffd362 },
            // Rosewood
            new[] { 0x301d31,0x502d39,0x79373b,0xa9574c,0xd88b68,0xffda9f,0xfff4dd,
                0xbf7886,0xf3b8b6,0x3b4953,0x608781,0xf4eacd,0x8e485e,0xbd6a55,
                0x89455a,0x4e847c,0xbf8059,0x866280,0xbb6064,0x586e8a,0x8b995c,
                0xc58b67,0xf9e4c2,0x6d3947,0xb9625e,0xf3a374,0xffdda2 },
            // Periwinkle
            new[] { 0x282540,0x494061,0x997463,0xd5ab7d,0xffdfa9,0xf3cd8e,0xfff1d3,
                0x9986cf,0xe5ccff,0x3e547e,0x70a9ce,0xbdecff,0x645385,0xe6bc92,
                0x8a6593,0x49898d,0xd8996c,0x7563ab,0xcd7680,0x4c7eab,0x778e62,
                0xd4ab8d,0xffefd1,0x515384,0xc57a69,0xf8ba80,0xffe7b2 },
            // Antique
            new[] { 0x211723,0x39202a,0x512628,0x793c31,0xaa6140,0xd4a354,0xffdc91,
                0x8c2841,0xd16b63,0x243638,0x427567,0xabcca2,0x581d33,0x89432e,
                0x752c42,0x386157,0xa5653b,0x644565,0x993e3a,0x445973,0x747743,
                0xb78149,0xecd299,0x49302a,0x9a4127,0xe48637,0xffcf68 },
            // Seabreeze
            new[] { 0x1d3041,0x304953,0x82938c,0xc4cec2,0xfff2d6,0xf4ae81,0xffedd1,
                0x298988,0x71d0bd,0x25485b,0x4ca4a1,0xaff2dc,0x195564,0xdde3cc,
                0xb86966,0x408e87,0xca9361,0x816787,0xd87566,0x537fa2,0x7c9e70,
                0xd1ab89,0xffebcc,0x246172,0xc5695a,0xf7a379,0xffdfa6 },
            // Honeydew
            new[] { 0x2c2530,0x4a3731,0x875333,0xc58a45,0xf4c474,0xffd47b,0xfff1ca,
                0x80985f,0xcbdc8c,0x435346,0x829c76,0xfff0c6,0x4c654c,0xd9a155,
                0x974e4c,0x50897b,0xc17f44,0x756081,0xc56855,0x577695,0x739352,
                0xc9955f,0xffe9b6,0x48654f,0xbe672c,0xffb849,0xffea96 },
            // Starlight
            new[] { 0x151932,0x232748,0x243960,0x3e5986,0x708abb,0xc7dcf2,0xffdaa0,
                0x364f83,0x85a4d7,0x273654,0x5186a7,0x96dfe0,0x232e55,0x4e6894,
                0x8c536b,0x396e79,0xbd7950,0x645b92,0xb85961,0x436498,0x607e74,
                0xb28867,0xffd998,0x293659,0xc25b2e,0xff982e,0xffd560 },
            // Patisserie
            new[] { 0x321f2a,0x51302c,0xa58166,0xefd5a8,0xfff3cf,0xf6bf7a,0xffedce,
                0xd5627a,0xffb4b5,0x553231,0x905540,0xffe2bc,0x923d5a,0xf7dfb7,
                0x88414f,0x53877e,0xcd885b,0x955e80,0xda6876,0x587a99,0x809e6e,
                0xcb9072,0xffe9cd,0x6b3934,0xd87769,0xffb188,0xffdc92 }
        };
        public static int ThemeAt(int choice, int time)
        {
            return choice == Automatic ? (time == 1 ? 2 : time == 2 ? 5 : time == 3 ? 1 : 6) : LoadTheme(choice,false);
        }

        public static int Tone(int option, int slot)
        {
            return Colors[ThemeAt(option, LightAt(DateTime.Now))][slot];
        }

        // Reserved sprite swatches keep the wardrobe independent of the wood and drapery.
        const int ribbon = 0x010101, ribbonLight = 0x010102, ribbonShade = 0x010103, jacket = 0x010104, vest = 0x010105, jewel = 0x010106, blouse = 0x010107, hem = 0x010108;
        static readonly int[] Linings = { 0xe18391, 0xd99b9b, 0xbba7ec, 0xca7881, 0xf6ada1, 0xb8ca89, 0x92badf, 0xf69da6 };
        static readonly int[][] Wardrobes =
        {
            new[] { 0xc03955,0xff7580,0x802745,0x235261,0x38918a,0x7ce1bb,0xfff3dd,0xe1b4ae },
            new[] { 0xb66478,0xf6a9a6,0x73384d,0x49415d,0x966071,0xffdfad,0xfff6df,0xe4b9ac },
            new[] { 0x8974ce,0xe2baff,0x493f84,0x344674,0x7086be,0x8feaff,0xfff1ef,0xcabbd6 },
            new[] { 0x962946,0xe57b70,0x5b1732,0x462535,0x883544,0xd9ac52,0xffe8cd,0xcfa182 },
            new[] { 0xdb756c,0xffb48f,0x8c4053,0x1d4455,0x318985,0xffdc99,0xfff9e9,0xb7cfcf },
            new[] { 0x718b43,0xc1da7d,0x40573f,0x435442,0x869c67,0xffbe62,0xfff3d6,0xe2bb87 },
            new[] { 0x4271b1,0x99c3ed,0x243668,0x26345e,0x46588e,0xffbd54,0xfff3e2,0xb5bdd8 },
            new[] { 0xe04769,0xff9b9f,0x9b3454,0x563334,0xa86259,0xa9efcb,0xfff4dc,0xecafa1 }
        };
        const int lining = 0x01010b;
        const int glaze = 0x010109, glazeLight = 0x01010a;
        // Joinery has its own timber ramp. A blue curtain or teal glaze
        // should not turn the writing surface or radio cabinet blue.
        const int deskWood=0x010110, deskOak=0x010111, deskGrain=0x010112, deskTop=0x010113;
        static readonly int[][] Timber =
        {
            new[] { wood,oak,honey,0xcb6950 },                 // Moonleaf
            new[] { 0x744338,0xb37253,0xe7ae7b,0xc78a61 },    // cherry
            new[] { 0x997463,0xd5ab7d,0xffdfa9,0xe6bc92 },    // pale oak
            new[] { 0x583127,0x895438,0xc88c57,0xa26945 },    // mahogany
            new[] { 0x99795e,0xd1b392,0xffebc7,0xe6caa8 },    // washed oak
            new[] { 0x885733,0xc78e54,0xf3ce8a,0xd9a86a },    // honey oak
            new[] { 0x644338,0x94654c,0xd6a578,0xb8825b },    // walnut
            new[] { 0x94634b,0xd4a77a,0xffdfac,0xe7ba8d }     // maple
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
                for (int i = 0; i < 4; i++)
                    inks[C(deskWood+i)] = C(Timber[selected][i]);
                inks[C(lining)] = C(Linings[selected]);
                inks[C(glaze)] = C(selected == 5 ? 0xffe6b4 : Colors[selected][10]);
                inks[C(glazeLight)] = C(selected == 5 ? white : Colors[selected][11]);
                lastTheme = selected;
            }

            for (int j = 0; j < px.Length; j++)
            {
                int v, raw=px[j];
                if (raw==0) continue;
                if (inks.TryGetValue(raw,out v)) px[j]=v;
                // A character in front of a window should still receive indoor lighting.
                if (!LampOn && (!IsGlass(j) || raw!=skylight[j])) px[j]=Dim(px[j]);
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

        void CatDJ(int a, int x, int y)
        {
            for (int s = -1; s <= 1; s += 2)
            {
                // Arched brass rail and padded teal cups echo her studio headset.
                for (int i = 0; i <= 13; i++)
                {
                    int height = i * i / 24;
                    int u = x + i * s;
                    R(u, y - 17 + height, 1, 4, ink);
                    R(u, y - 16 + height, 1, 2, i < 6 ? pine : gold);
                    P(u, y - 16 + height, i < 5 ? mint : light);
                }
                int cup = x + 13 * s;
                R(cup - 1, y - 10, 3, 7, ink);
                R(cup, y - 10, 1, 5, gold);
                O(cup - 2 * s, y, 4, 6, plum);
                O(cup + s, y, 4, 6, gold);
                E(cup + s, y, 3, 5, pine);
                E(cup + 2 * s, y - 1, 2, 3, leaf);
                D(cup + 2 * s, y, 1, 2, light);
                P(cup + s, y - 3, white);
            }
            int nx = x + 18 + Wave(12, 2);
            int ny = 83 - a % 10;
            E(nx, ny, 2, 1, light);
            R(nx + 1, ny - 5, 1, 6, light);
            R(nx + 1, ny - 5, 4, 2, gold);
        }
    }
}
