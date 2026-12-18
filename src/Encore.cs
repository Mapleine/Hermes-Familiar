using System;

namespace Moonleaf
{
    public partial class Library
    {
        public static readonly string[, ] Titles =
        {
            {
                "Shelf watch",
                "Paper crane",
                "Butterfly"
            },
            {
                "Page turn",
                "Ancient scroll",
                "Starlight grimoire"
            },
            {
                "Magnifying glass",
                "World atlas",
                "Stargazer"
            },
            {
                "Star chart",
                "A bright idea",
                "Magic abacus"
            },
            {
                "Library Overload",
                "Tea Transfer",
                "Starfall Hatchling"
            },
            {
                "Quill",
                "Typewriter",
                "Wax seal"
            },
            {
                "Piano",
                "Mixing desk",
                "Conductor"
            },
            {
                "Sealed letter",
                "Hourglass",
                "Library hotline"
            },
            {
                "Confetti",
                "Gold medal",
                "Bouquet"
            },
            {
                "Ink spill",
                "Paper avalanche",
                "Tangled yarn"
            },
            {
                "Desk nap",
                "Star pillow",
                "Counting sheep"
            },
            {
                "Tea",
                "Cookie break",
                "Strawberry cake"
            },
            {
                "Cat pats",
                "Ribbon chase",
                "Fish treat"
            },
            {
                "Wave",
                "Flying kiss",
                "Welcome bow"
            },
            {
                "Sunset easel",
                "Pixel sprout",
                "Crystal lathe"
            },
            {
                "Deep reflection",
                "Skill sparks",
                null
            },
            {"Chasing the cursor",null,null},
            {"Moonlight keys",null,null},
            {"Counting stars",null,null},
            {"Sealed with a star",null,null},
            {"Summon Pip",null,null}
        };
        void Headphones(int x, int y)
        {
            for (int s = -1; s <= 1; s += 2)
            {
                for (int layer = 0; layer < 3; layer++)
                {
                    int last = x;
                    for (int j = 0; j <= 41; j++)
                    {
                        int k = (int)Math.Round(32 * Math.Sqrt(1 - Math.Pow((41 - j) / 41.0, 2)));
                        int xx = x + s * k, yy = y - 41 + j;
                        int r = 2 - layer;
                        L(last - r, yy - 1 - r, xx - r, yy - r, layer == 0 ? ink : layer == 1 ? pine : j < 24 ? mint : gold, 2 * r + 1);
                        last = xx;
                    }
                }

                int a = x + 31 * s;
                O(a, y + 3, 8, 12, shade);
                O(a + s, y + 3, 7, 10, plum);
                O(a + 2 * s, y + 3, 5, 8, leaf, gold);
                D(a + s * 2, y + 3, 3, 5, pine);
                Star(a + s * 2, y + 3, 2, light);
                R(a - 2, y + 12, 4, 2, mint);
            }

            L(x + 32, y + 14, x + 33, y + 23, ink, 2);
            L(x + 33, y + 23, 116, 111, ink, 2);
        }

        void Glasses(int x, int y)
        {
            for (int s = -1; s <= 1; s += 2)
            {
                int a = x + 11 * s;
                for (int i = 0; i < 70; i++)
                {
                    double angle = i * Math.PI / 35;
                    P(a + (int)Math.Round(Math.Cos(angle) * 9), y + (int)Math.Round(Math.Sin(angle) * 9), i < 35 ? oak : dk);
                }

                R(a - 6, y + 7, 5, 1, gold);
                L(a - 7, y - 4, a - 4, y - 7, white);
                R(a + s * 9 - 1, y - 2, 3, 2, gold);
            }

            R(x - 2, y - 2, 5, 2, wood);
        }

        void Flare(int x, int y, int c)
        {
            for (int i = 0; i < 5; i++)
            {
                int j = (t + 5 * i) % 25;
                Star(x + (i * 13) % 31 - 15, y - j, 1 + j % 3, c);
            }
        }

        void Lens(int ax, int ay)
        {
            L(ax + 7, ay + 9, ax + 13, ay + 17, ink, 4);
            L(ax + 8, ay + 9, ax + 14, ay + 17, honey, 2);
            E(ax, ay, 13, 13, ink);
            E(ax, ay, 12, 12, gold);
            E(ax, ay, 10, 10, pine);
            E(ax, ay, 9, 9, 0xc8f6e7);
            E(ax - 1, ay, 6, 8, dk);
            E(ax - 1, ay + 2, 5, 5, 0xc56241);
            E(ax - 1, ay, 4, 5, dk);
            E(ax - 1, ay + 5, 3, 1, gold);
            E(ax - 3, ay - 4, 2, 2, white);
            L(ax + 5, ay - 5, ax + 7, ay - 2, white, 2);
            Star(ax + 9, ay - 9, 2, white);
        }

        void FallingPages()
        {
            for (int i = 0; i < 6; i++)
            {
                int k = (t + 5 * i) % 30, xx = 40 + (i * 37) % 104 + Wave(13, 5), yy = 27 + 2 * k;
                if (xx > 59 && xx < 114 && yy > 54)
                    continue;
                int a = (k % 8) - 4;
                F(tan, xx - 6, yy - a, xx + 5, yy + a, xx + 4, yy + a + 8, xx - 7, yy - a + 8);
                for (int j = 1; j < 8; j++)
                    L(xx - 5, yy - a + j, xx + 4, yy + a + j, paper);
                L(xx - 3, yy - a + 3, xx + 2, yy + a + 3, honey);
            }
        }

        void Cake(int x, int y)
        {
            O(x, y + 1, 14, 3, lace);
            E(x, y, 12, 2, silk);
            B(x - 10, y - 9, 21, 11, 0xfaa35e, 0x80394a);
            R(x - 9, y - 6, 19, 4, silk);
            R(x - 9, y - 5, 19, 2, 0xe95470);
            R(x - 9, y, 19, 1, 0xffdc90);
            for (int i = -2; i <= 2; i++)
            {
                int a = x + 4 * i;
                E(a, y - 8, 2, 2, 0xf493a0);
                E(a, y - 9, 2, 2, white);
                P(a - 1, y - 4, 0xffac8f);
            }
            // Heart-shaped berry with a leafy cap and three seed glints.
            E(x, y - 14, 5, 4, 0x922742);
            D(x, y - 13, 5, 5, 0x922742);
            E(x, y - 14, 4, 3, 0xd92e50);
            D(x, y - 13, 4, 4, 0xd92e50);
            E(x - 2, y - 15, 2, 1, 0xff667c);
            L(x - 3, y - 18, x + 2, y - 16, 0x44844d, 2);
            L(x + 3, y - 18, x - 1, y - 16, 0x91c95e, 2);
            P(x - 2, y - 14, silk);
            P(x + 2, y - 14, light);
            P(x, y - 11, light);
        }
        void Fish(int x, int y)
        {
            F(ink, x + 1, y, x + 9, y - 5, x + 9, y + 5);
            F(honey, x + 3, y, x + 8, y - 3, x + 8, y + 3);
            O(x - 1, y, 6, 4, honey);
            P(x - 4, y - 1, ink);
            R(x - 2, y, 4, 1, light);
        }

        void Hourglass(int x, int y, int beat)
        {
            // Turned brass posts frame two curved glass bulbs.
            for (int s = -1; s <= 1; s += 2)
            {
                int post = x + s * 10;
                R(post - 1, y - 10, 3, 20, dk);
                R(post, y - 9, 1, 19, gold);
                O(post, y - 7, 2, 2, honey);
                O(post, y + 7, 2, 2, honey);
                P(post, y - 8, light);
                P(post, y + 6, light);
            }
            // A flat layer drains into a peaked heap, which rises faster at first.
            int level = beat / 3;
            int height = level == 0 ? 0 : Math.Min(7, level + 2);
            for (int i = 0; i <= 9; i++)
            {
                int r = Math.Min(8, 2 + i);
                for (int s = -1; s <= 1; s += 2)
                {
                    int row = y + s * i;
                    R(x - r, row, 2 * r + 1, 1, pine);
                    R(x - r + 1, row, 2 * r - 1, 1, 0x99c4cf);
                    R(x - r + 2, row, 2 * r - 3, 1, 0xd5f3e7);
                    if (i >= 4 && i <= 7)
                    {
                        P(x - r + 1, row, white);
                    }
                }
                if (i > 0 && i <= 8 - level)
                {
                    R(x - r + 2, y - i, 2 * r - 3, 1, i == 8 - level ? gold : honey);
                }
                if (i >= 9 - height)
                {
                    int pile = Math.Min(r - 2, 2 * (i + height - 9));
                    R(x - pile, y + i, 2 * pile + 1, 1, gold);
                    if (pile > 1)
                    {
                        R(x - pile + 1, y + i, 2 * pile - 2, 1, honey);
                    }
                }
            }
            R(x, y, 1, 9 - height, honey);
            P(x, y + beat % (9 - height), light);
            for (int s = -1; s <= 1; s += 2)
            {
                int rim = y + 11 * s;
                B(x - 12, rim - 2, 25, 5, wood);
                R(x - 10, rim - 1, 21, 1, gold);
                R(x - 8, rim - 1, 5, 1, light);
                R(x - 10, rim + 1, 21, 1, oak);
                D(x, rim, 2, 2, gold);
                P(x, rim, white);
            }
        }

        void TangledYarn(int x, int tug)
        {
            // Slack loops follow the wrists and gather at the ball on the desk.
            for (int s = -1; s <= 1; s += 2)
            {
                int wrist = 88 + 26 * s;
                int h = 95 - s * tug;
                L(wrist - 4, h, wrist + 5, h - s * 2, ribbonShade, 2);
                L(wrist - 4, h, wrist + 5, h - s * 2, ribbonLight);
                L(wrist - 4, h + 3, wrist + 4, h + 3 - s, ribbon);
                L(wrist, h + 3, x, 110, ribbon, 2);
                L(wrist, h + 3, x, 110, ribbonLight);
                L(wrist, h, 88, 106 + s, ribbon);
            }
            L(x + 5, 112, 117, 114, ribbonShade, 2);
            L(117, 114, 126, 111, ribbonShade, 2);
            L(126, 111, 140, 112, ribbon, 2);
            E(x, 115, 11, 1, deskWood);
            O(x, 107, 10, 10, ribbonShade);
            E(x - 1, 106, 8, 8, ribbon);
            for (int j = 0; j <= 2; j++)
            {
                L(x - 5 + 3 * j, 101, x + 3 + 2 * j, 106 - j, ribbonLight);
                L(x - 7 + 3 * j, 109 + j, x - 3 + 3 * j, 115, ribbonShade);
            }
            L(x - 7, 108, x + 5, 102, ribbonShade, 3);
            L(x - 7, 108, x + 5, 102, ribbonLight);
            L(x - 6, 110, x + 6, 104, ribbon);
            L(x - 5, 112, x + 7, 106, ribbonLight);
            R(x - 5, 103, 2, 1, silk);
        }

        bool Encore(Mood m, int x, int y, int b, int u)
        {
            bool alt = Variant == 2;
            int v = Wave(16, 5), w = Wave(10, 3), k = t % 24;
            switch (m)
            {
                case Mood.Reading:
                    if (!alt)
                    {
                        Sleeve(65, 105, 62, 107);
                        Sleeve(111, 105, 114, 107);
                        int d = 21 + u;
                        B(88 - d, 96, 2 * d, 20, tan);
                        R(89 - d, 97, 2 * d - 2, 17, paper);
                        for (int i = 0; i < 4; i++)
                            R(74, 98 + (3 * i + t / 3) % 14, 17 + (i * 11) % 12, 1, oak);
                        D(98, 106, 4, 5, red);
                        D(98, 106, 2, 3, gold);
                        for (int s = -1; s <= 1; s += 2)
                        {
                            int a = 88 + s * d;
                            B(a - 3, 92, 7, 27, honey);
                            R(a - 2, 94, 3, 23, light);
                            R(a - 2, 96, 5, 2, red);
                            Paw(a, 108);
                        }
                    }
                    else
                    {
                        Sleeve(65, 110, 62, 106);
                        Sleeve(111, 110, 114, 106);
                        Book(88, 111 + b, true);
                        Flare(62, 94, light);
                        Flare(112, 85, mint);
                        D(88, 101 + u, 7, 8, ink);
                        D(88, 101 + u, 6, 7, pine);
                        Star(88, 101 + u, 4, gold);
                    }

                    break;
                case Mood.Researching:
                    if (!alt)
                    {
                        Hand(66, 109, 63, 105);
                        Sleeve(103 + u, 96, 110, 105);
                        B(73, 113, 23, 5, wood);
                        O(84, 111, 9, 3, gold);
                        R(82, 102, 5, 10, oak);
                        O(84, 99, 15, 15, honey);
                        O(84, 99, 13, 13, 0x419ab8);
                        E(84, 99, 11, 11, 0x60ccdb);
                        for (int i = 0; i < 5; i++)
                        {
                            int a = (i * 9 + t) % 25 - 12, c = (i * 7) % 14 - 7;
                            if (a * a + c * c < 80)
                            {
                                E(84 + a, 99 + c, 4, 2, leaf);
                                E(85 + a, 100 + c, 2, 3, 0x86bf67);
                            }
                        }

                        L(70, 109, 98, 89, gold, 2);
                        Paw(99 + u, 96);
                    }
                    else
                    {
                        int ey = y - 9 + u;
                        Hand(66, 108, 63, 106);
                        Hand(116, ey + 15, 110, 105);
                        for (int i = 0; i < 3; i++)
                        {
                            int a = x + 10 + 12 * i, c = y - 4 * i;
                            L(a - 4, c - 5, a + 11, c - 10 + u, ink, 12);
                            L(a - 3, c - 4, a + 12, c - 9 + u, i % 2 == 0 ? oak : pine, 10);
                            L(a - 2, c - 3, a + 13, c - 8 + u, gold, 2);
                        }

                        O(x + 50, ey - 3, 7, 10, gold);
                        O(x + 51, ey - 3, 5, 8, pine);
                        E(x + 52, ey - 5, 3, 4, leaf);
                        Star(x + 53, ey - 6, 2, white);
                        Flare(128, 54, gold);
                        Tome(72, 116, 28, 6, leaf);
                    }

                    break;
                case Mood.Thinking:
                    if (!alt)
                    {
                        Hand(74, 109, 63, 106);
                        Hand(113, 91 + u, 111, 106);
                        int a = 132, c = 57 + w;
                        O(a, c, 10, 10, 0xffb541);
                        E(a, c - 1, 8, 7, t % 24 < 9 ? 0xf3c893 : 0xfff9b4);
                        E(a - 4, c - 4, 2, 2, white);
                        if (t % 24 >= 9)
                            Star(a, c - 2, 3, white);
                        L(a - 3, c, a, c + 5, honey);
                        L(a + 3, c, a, c + 5, honey);
                        B(a - 4, c + 7, 9, 6, plum);
                        R(a - 3, c + 9, 7, 1, white);
                        if (t % 24 >= 9)
                            for (int i = -2; i <= 2; i++)
                            {
                                double theta = i * .8;
                                L(a + (int)(13 * Math.Sin(theta)), c - (int)(13 * Math.Cos(theta)), a + (int)(17 * Math.Sin(theta)), c - (int)(17 * Math.Cos(theta)), gold, 2);
                            }
                    }
                    else
                    {
                        Hand(67, 109, 63, 106);
                        Sums();
                        B(68, 93, 40, 24, wood);
                        B(71, 95, 34, 19, dk);
                        for (int i = 0; i < 3; i++)
                        {
                            int c = 99 + i * 6;
                            R(71, c, 34, 1, honey);
                            for (int j = 0; j < 4; j++)
                                O(74 + j * 5 + ((t / 3 + i * 7) % 8 > j + 3 ? 0 : 11), c, 2, 2, i == 1 ? mint : gold, oak);
                        }

                        Hand(95 + v, 98 + (t / 4 % 3) * 6, 113, 107);
                    }

                    break;
                case Mood.Writing:
                    if (!alt)
                    {
                        Typewriter();
                    }
                    else
                    {
                        Sheet(86, 113, false);
                        Hand(69, 110, 63, 107);
                        int press = 96 + Math.Abs(v) * 2;
                        Hand(100, press - 7, 113, 105);
                        B(92, press - 11, 7, 13, wood);
                        O(95, press - 12, 5, 4, red);
                        B(87, press, 17, 6, honey);
                        R(88, press + 4, 15, 1, red);
                        if (Math.Abs(v) < 4)
                        {
                            E(95, 111, 5, 3, red);
                            D(95, 111, 2, 2, gold);
                            Star(108, 93 - w, 2, light);
                        }
                    }

                    break;
                case Mood.Composing:
                    if (!alt)
                    {
                        B(59, 101, 59, 18, plum);
                        R(61, 103, 55, 14, shade);
                        for (int i = 0; i < 7; i++)
                        {
                            int h = 2 + (t * 3 + 5 * i) % 11;
                            R(78 + i * 3, 116 - h, 2, h, i % 2 == 0 ? mint : pink);
                        }

                        for (int s = -1; s <= 1; s += 2)
                        {
                            int a = 88 + s * 20;
                            O(a, 110, 8, 7, plum, lilac);
                            E(a, 110, 4, 4, s < 0 ? leaf : red);
                            P(a + u, 108, white);
                            Hand(a + v, 103 + s * u, 88 + s * 25, 105);
                        }
                    }
                    else
                    {
                        Sheet(88, 114, true);
                        Hand(65, 90 + w, 64, 106);
                        Hand(110 + v, 92 - w, 111, 106);
                        L(110 + v, 92 - w, 126 + 2 * v, 65 - 2 * w, dk, 3);
                        L(111 + v, 92 - w, 127 + 2 * v, 65 - 2 * w, paper);
                        Star(127 + 2 * v, 65 - 2 * w, 3, light);
                    }

                    Note(43 + u, 63 - w, pink);
                    Note(128 + v, 46 + w, mint);
                    break;
                case Mood.Approval:
                    if (!alt)
                    {
                        Hand(73, 107, 63, 106);
                        Hand(104, 107, 112, 106);
                        Hourglass(88, 104, k);
                    }
                    else
                    {
                        Telephone(x, y);
                    }

                    Bubble(133, 53 + u, m);
                    break;
                case Mood.Complete:
                    if (!alt)
                    {
                        Hand(72, 103, 63, 106);
                        Hand(104, 103, 113, 106);
                        Medal(88, 104 + u);
                        Flare(60, 80, gold);
                        Flare(113, 78, light);
                    }
                    else
                    {
                        Bouquet(u);
                        Heart(50, 56 + v, pink);
                        Heart(129, 53 - v, pink);
                    }

                    break;
                case Mood.Error:
                    Hand(62, 91 + w, 63, 106);
                    Hand(114, 91 - w, 111, 106);
                    if (!alt)
                    {
                        FallingPages();
                        Sheet(85, 113, false);
                        Tome(95, 115, 24, 5, red);
                    }
                    else
                    {
                        TangledYarn(90 + v, w);
                    }

                    Bubble(132, 55 + u, m);
                    break;
                case Mood.Resting:
                    Hand(x - 9, 112, x - 20, 112);
                    Hand(x + 9, 112, x + 20, 112);
                    if (!alt)
                    {
                        Constellation(x);
                        StarPillow(x);
                    }
                    else
                    {
                        CountingSheep(x);
                    }
                    for (int j = 0; j < 2; j++)
                    {
                        int p = (t + j * 9) % 18;
                        int a = 54 - p / 2, c = 83 - p;
                        R(a, c, 6, 2, paper);
                        L(a + 5, c, a, c + 6, paper);
                        R(a, c + 6, 6, 2, paper);
                    }

                    break;
                case Mood.Tea:
                    Cup(46, 114);
                    Hand(70, 109, 63, 106);
                    Hand(100, 96 + v, 112, 107);
                    if (!alt)
                    {
                        O(94, 92 + v, 8, 8, 0xeab276, 0x753c27);
                        E(94, 91 + v, 6, 5, 0xffcf8a);
                        for (int i = 0; i < 5; i++)
                            E(90 + i * 2, 90 + v + i % 2 * 5, 1, 1, 0x653326);
                    }
                    else
                    {
                        Cake(82, 114);
                        L(98, 97 + v, 88, 91 + v, paper, 2);
                        E(88, 91 + v, 3, 2, 0xfb7992);
                    }

                    break;
                case Mood.Pet:
                    Hand(72, 110, 64, 106);
                    Hand(118, 89 + u, 110, 106);
                    if (!alt)
                    {
                        L(118, 90 + u, 132 + v, 58 + w, gold, 2);
                        L(132 + v, 58 + w, 139 + v, 76 + w, pink);
                        Bow(139 + v, 74 + w, 1);
                        Bow(139 + v, 74 + w, -1);
                    }
                    else
                        Fish(124 + u, 91 + b);
                    break;
                case Mood.Hello:
                    if (!alt)
                    {
                        Hand(70, 107, 63, 106);
                        Hand(92 + k, 90, 112, 105);
                        Heart(98 + k, 83 - k, pink);
                        Heart(106 + k, 90 - k / 2, red);
                    }
                    else
                    {
                        Hand(77, 107 + b, 63, 106);
                        Hand(97, 107 + b, 113, 106);
                        Star(52, 62 + u, 3, gold);
                        Star(124, 62 - u, 3, gold);
                    }

                    break;
                case Mood.Idle:
                    if (Variant == 3)
                    {
                        Garden();
                        break;
                    }

                    if (Variant == 4)
                    {
                        Bubbles(x, y);
                        break;
                    }

                    if (Variant == 6)
                    {
                        Scarf(x, y);
                        break;
                    }

                    Hand(72, 110, 63, 106);
                    Hand(105, 103 + u, 112, 106);
                    int px0 = 110 + v, py0 = 95 + w;
                    if (alt)
                    {
                        Butterfly();
                    }
                    else
                    {
                        F(0xa3dee6, px0 - 15, py0 - 3, px0 + 9, py0 + 6, px0 + 8, py0 - 9, px0 + 15, py0 - 6, px0 + 8, py0 - 5, px0 + 3, py0 + 8);
                        F(tan, px0 - 5, py0, px0 - 10, py0 - 12 + v, px0 + 5, py0 + 5);
                        F(paper, px0 - 3, py0 + 6, px0 - 9, py0 - 7 + v, px0 + 4, py0 + 2);
                    }

                    break;
            }

            return true;
        }
    }
}
