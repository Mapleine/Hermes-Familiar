using System;

namespace Moonleaf
{
    public partial class Library
    {
        const int glass = 0x012345;
        public int TimeMode = 0, WeatherMode = 0, Variant;
        public DateTime? PreviewClock;
        public static readonly string[] Lights =
        {
            "Local clock",
            "Dawn",
            "Day",
            "Sunset",
            "Night"
        };
        public static readonly string[] Skies =
        {
            "Seasonal",
            "Clear",
            "Rain",
            "Snow",
            "Cherry petals",
            "Fireflies",
            "Maple leaves",
            "Clouds"
        };
        public int Daylight, Weather;
        public static int LightAt(DateTime time)
        {
            int mins = time.Hour * 60 + time.Minute;
            return mins < 330 || mins >= 1170 ? 4 : mins < 480 ? 1 : mins < 1020 ? 2 : 3;
        }

        public static int WeatherAt(DateTime time)
        {
            int season = (time.Month % 12) / 3;
            int n = new Random((int)(time.Ticks / TimeSpan.TicksPerMinute / 20)).Next(100);
            if (n < 30)
                return 1;
            if (n < 43)
                return 7;
            if (n < 60)
                return 2;
            return season == 0 ? 3 : season == 1 ? 4 : season == 2 ? 5 : 6;
        }

        void SkyScene(int a)
        {
            DateTime local = PreviewClock ?? DateTime.Now;
            Daylight = TimeMode == 0 ? LightAt(local) : TimeMode;
            Weather = WeatherMode == 0 ? WeatherAt(local) : WeatherMode;
            bool night = Daylight == 4, cloud = Weather == 2 || Weather == 3 || Weather == 7;
            int hi = night ? navy : Daylight == 1 ? 0x9b76bf : Daylight == 2 ? 0x3a92d6 : 0xb1538b;
            int md = night ? 0x494487 : Daylight == 1 ? 0xf697ac : Daylight == 2 ? 0x66c7e9 : 0xf87b69;
            int lo = night ? sky : Daylight == 1 ? 0xffcf95 : Daylight == 2 ? 0xb2eee3 : 0xffb459;
            if (cloud && !night)
            {
                hi = Daylight == 2 ? 0x456ba0 : 0x725894;
                md = Daylight == 2 ? 0x7faac8 : 0xb981a1;
            }

            R(20, -13, 138, 34, hi);
            R(20, 7, 138, 32, md);
            R(20, 27, 138, 82, lo);
            if (night)
            {
                for (int i = 0; i < 87; i++)
                    P(26 + (i * 71) % 125, -9 + (i * 19) % 59, i % 3 == 0 ? light : shine);
                Star(72, 6, a % 31 < 7 ? 2 : 1, light);
                Star(125, 25, a % 32 >= 22 ? 3 : 1, white);
                E(94, 2, 8, 8, gold);
                E(94, 1, 7, 7, light);
                E(97, -1, 7, 7, hi);
                Star(104, 2, 2, white);
                if (a % 136 < 28)
                {
                    int j = a % 136;
                    L(124 - j * 2, 17 + j / 2, 138 - j * 2, 11 + j / 2, shine);
                    Star(124 - j * 2, 17 + j / 2, 1, light);
                }
            }
            else
            {
                int sx = Daylight == 1 ? 74 : Daylight == 3 ? 102 : 88, sy = Daylight == 2 ? 2 : 24;
                E(sx, sy, 9, 9, gold);
                E(sx, sy, 7, 7, light);
                E(sx - 1, sy - 1, 5, 5, white);
                for (int s = -1; s <= 1; s += 2)
                {
                    R(sx + s * 11 - 1, sy, 3, 1, light);
                    P(sx + s * 8, sy - 8, light);
                }
            }

            for (int i = 0; i < (cloud ? 9 : 4); i++)
            {
                int xx = 15 + (a / (2 + i % 3) + i * 43) % 154, yy = 3 + i * 11 % 35;
                int c = night ? 0x736098 : cloud ? 0xbcbed6 : Daylight == 2 ? white : 0xffdaac;
                if (night && !cloud)
                    continue;
                E(xx, yy, 11, 1, c);
                E(xx - 3, yy - 2, 4, 3, c);
                E(xx + 3, yy - 1, 3, 2, c);
                R(xx - 10, yy + 1, 20, 1, night ? sky : cloud ? 0x989dbd : paper);
            }

            // Distant peaks and a village nestled among pines.
            int mountain = night ? 0x524477 : Daylight == 2 ? 0x749bb6 : 0xbd7285;
            int hill = night ? 0x372e5b : Daylight == 2 ? 0x42818b : 0x805879;
            for (int i = 0; i < 7; i++)
            {
                int x = 24 + i * 22, y = 28 + (i * 7) % 14;
                F(mountain, x - 24, 54, x, y, x + 29, 54);
                if (Weather == 3)
                    F(0xdce4fa, x - 7, y + 8, x, y, x + 11, y + 9, x + 3, y + 6, x + 1, y + 8, x - 2, y + 5);
            }

            E(58, 64, 60, 20, hill);
            E(119, 64, 50, 23, hill);
            R(25, 58, 128, 48, hill);
            for (int i = 0; i < 13; i++)
            {
                int x = 30 + i * 10, y = 43 + (i * 11) % 10;
                R(x - 4, y, 10, 9, night ? plum : oak);
                F(ink, x - 6, y, x + 1, y - 7, x + 7, y);
                F(Weather == 3 ? paper : red, x - 4, y - 1, x + 1, y - 6, x + 5, y - 1);
                R(x - 1, y + 2, 2, 3, night ? gold : light);
                R(x + 3, y + 2, 1, 3, light);
            }

            for (int i = 0; i < 15; i++)
            {
                int x = 28 + i * 9, y = 49 + i * 5 % 9;
                for (int j = 0; j < 3; j++)
                {
                    int w = 3 + j, h = y + j * 4;
                    F(night ? navy : pine, x - w, h + 7, x, h, x + w, h + 7);
                    if (Weather == 3)
                        L(x - w + 1, h + 6, x, h + 1, 0xd3e4ef);
                }
            }

            for (int i = 0; i < 76; i++)
            {
                int speed = 1 + i % 3, xx = 26 + (i * 71 + 137) % 126, yy = -12 + (int)((i * 47L + (long)speed * a / 2) % 84);
                if (Weather == 2)
                {
                    xx = 24 + (int)((i * 37L + 127 - (a % 127)) % 127);
                    yy = -11 + (int)((i * 19L + 4L * a) % 85);
                    L(xx, yy, xx - 1, yy + 3 + (i % 3), night ? 0x9eb1e2 : 0xd4f5ff);
                }
                else
                {
                    xx += (int)(4 * Math.Sin(a * .09 + i * .7));
                    if (Weather == 3)
                    {
                        P(xx, yy, white);
                        if (i % 4 == 0)
                            R(xx, yy, 2, 2, white);
                        if (i % 11 == 0)
                            Star(xx, yy, 1, white);
                    }

                    if (i > 25)
                        continue;
                    if (Weather == 4)
                    {
                        E(xx, yy, 2, 1, 0xff94b5);
                        L(xx - 1, yy, xx + ((yy % 6 < 3) ? 1 : -1), yy - 2, 0xffdbed);
                        P(xx - 1, yy + 1, rose);
                    }

                    if (Weather == 6)
                    {
                        D(xx, yy, 2, 3, i % 2 == 0 ? honey : red);
                        R(xx - 3, yy - 1, 7, 2, i % 2 == 0 ? gold : 0xff8749);
                        L(xx, yy, xx + 1, yy + 3, oak);
                    }

                    if (Weather == 5 && yy % 25 < 16)
                    {
                        E(xx, 49 - yy, 2, 2, 0x95964b);
                        D(xx, 49 - yy, 1, 1, light);
                        P(xx, 49 - yy, white);
                    }
                }
            }

            if (local.Month == 12)
                Sleigh(local);
            // Restore every non-glass pixel. Actors and desk items are composited next.
            for (int index = 0; index < room.Length; index++)
                if (room[index] != C(glass))
                    px[index] = room[index];
        }

        public bool IsGlass(int index)
        {
            return room[index] == C(glass);
        }
    }
}
