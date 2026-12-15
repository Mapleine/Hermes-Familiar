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
        public const int Seasonal=0, Clear=1, Drizzle=2, Snow=3, Rain=4, Breeze=5,
            Wind=6, Overcast=7, Twinkle=8, Cloudy=9;
        public static readonly string[] Skies = {
            "Seasonal", "Clear", "Light rain", "Snow", "Moderate rain",
            "Light wind", "Moderate wind", "Overcast", "Twinkling snow", "Cloudy"
        };
        public static int LoadWeather(int saved, bool legacy)
        {
            if (legacy && saved>=4 && saved<=6) return Seasonal;
            if (legacy && saved==2) return Rain;
            return saved>=0 && saved<Cloudy ? saved : Seasonal;
        }
        public int Daylight, Weather;
        public static int LightAt(DateTime time)
        {
            int mins = time.Hour * 60 + time.Minute;
            return mins < 330 || mins >= 1170 ? 4 : mins < 480 ? 1 : mins < 1020 ? 2 : 3;
        }

        // The same clock drives animation and sound, including time overrides.
        // A repeating front passes through. Calm intervals leave the seasonal layer alone.
        static readonly int[] fronts = {
            Clear,Cloudy,Drizzle,Clear,Breeze,Overcast,Rain,Cloudy,Clear,Wind,Breeze,Clear
        };
        public int Forecast(DateTime local)
        {
            if (WeatherMode!=Seasonal) return WeatherMode;
            int slot=(int)(local.Ticks/TimeSpan.TicksPerMinute/20);
            if (local.Month%12>=3) return fronts[(slot+local.DayOfYear)%fronts.Length];
            bool night=(TimeMode==0 ? LightAt(local) : TimeMode)==4;
            int phase=slot%6;
            return phase==1 || phase==5 ? Cloudy : phase==3 ? Overcast : night ? Twinkle : Snow;
        }

        void SkyScene(int a)
        {
            DateTime local = PreviewClock ?? DateTime.Now;
            Daylight = TimeMode == 0 ? LightAt(local) : TimeMode;
            Weather = Forecast(local);
            int season = WeatherMode==Seasonal ? (local.Month%12)/3 : -1;
            bool snow = Weather==Snow || Weather==Twinkle;
            bool snowy = season==0 || snow;
            bool wet = Weather==Drizzle || Weather==Rain;
            bool windy = Weather==Wind || Weather==Breeze;
            bool night = Daylight==4, heavy = Weather==Overcast || Weather==Rain;
            bool cloud = wet || snow || Weather==Cloudy || heavy;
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
            if (heavy)
            {
                R(20,-13,138,63,night ? 0x3e405f : 0x8594b3);
            }
            else if (night)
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

            for (int i = 0; i < (heavy ? 22 : cloud ? 10 : 4); i++)
            {
                int xx = 15 + ((windy ? a*(Weather==Wind ? 2 : 1) : a / (2 + i % 3)) + i * 43) % 154, yy = 3 + i * 11 % 35;
                int c = night ? 0x736098 : cloud ? 0xbcbed6 : Daylight == 2 ? white : 0xffdaac;
                if (heavy)
                {
                    yy = -7 + i*13%44;
                    E(xx,yy,25,7,night ? 0x4a496b : 0x9eaac2);
                    E(xx-4,yy-3,17,6,night ? 0x56567c : 0xb5bfd2);
                    R(xx-15,yy+4,30,1,night ? 0x68648c : 0xcad1de);
                    continue;
                }
                if (night && !cloud) c=0x514880;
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
                if (snowy)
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
                F(snowy ? paper : red, x - 4, y - 1, x + 1, y - 6, x + 5, y - 1);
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
                    if (snowy)
                        L(x - w + 1, h + 6, x, h + 1, 0xd3e4ef);
                }
            }

            if (season>0) Decorations(season,night,a,wet || windy);
            if (snow) Snowfall(a,Weather==Twinkle);
            if (windy) Gusts(a,Weather==Wind);
            if (wet)
            {
                for(int i=0;i<(Weather==Rain ? 74 : 36);i++)
                {
                    int x=24+(i*37+127-a%127)%127;
                    int y=-11+(int)((i*19L+(Weather==Rain ? 5L : 3L)*a)%106);
                    L(x,y,x-1,y+(Weather==Rain ? 4 : 2)+i%2,night ? 0x9eb1e2 : 0xd4f5ff);
                }
            }

            if (local.Month == 12)
                Sleigh(local);
            // Restore every non-glass pixel. Actors and desk items are composited next.
            for (int index = 0; index < room.Length; index++)
                if (room[index] != C(glass))
                    px[index] = room[index];
        }

        void Snowfall(int a,bool sparkle)
        {
            for(int i=0;i<63;i++)
            {
                int x=26+i*53%126+(int)(4*Math.Sin(a*.09+i*.7));
                int y=-12+(int)((i*31L+(1+i%3)*(long)a/2)%96);
                int phase=(a+7*i)%29;
                int c=!sparkle || phase<9 ? white : phase<19 ? 0xe1c7ff : 0xc0d3e7;
                if (sparkle && phase<3) Star(x,y,phase==1 ? 2 : 1,c);
                else if (i%5==0) R(x,y,2,2,c);
                else P(x,y,c);
            }
        }

        void Gusts(int a,bool brisk)
        {
            int speed=brisk ? 5 : 2;
            int drift=(int)(8*Math.Sin(a*.13));
            for(int i=0;i<(brisk ? 15 : 7);i++)
            {
                int x=12+(int)((i*47L+(long)a*(speed+i%2)+12+drift)%165);
                int y=5+i*29%70+(int)(6*Math.Sin(i+a*.22));
                int c=i%3==0 ? honey : i%3==1 ? mint : 0xa1ce72;
                if (i%3==0)
                {
                    L(x-12,y+2,x-7,y,paper);
                    R(x-7,y,6,1,paper);
                }
                int tilt=(a+i)%10<5 ? 1 : -1;
                E(x,y,2,1,c);
                L(x-3,y+tilt,x+2,y-tilt,leaf);
                P(x+1,y-tilt,c);
            }
        }

        void Decorations(int season,bool night,int a,bool active)
        {
            if (season==2 && !night)
            {
                int k=a%137;
                if (active || k>=68) return;
                int x=21+k*2, y=25+(int)(6*Math.Sin(k*.16)+3*Math.Cos(k*.35));
                int wing=k%2==0 ? 3 : 1;
                for (int s=-1;s<=1;s+=2)
                {
                    L(x,y,x-4,y+s*wing,0xd0fcff,2);
                    L(x+1,y,x+3,y+s*wing,white);
                }
                R(x-6,y,9,1,navy);
                R(x-4,y,4,1,leaf);
                E(x+3,y,1,1,pine);
                P(x+3,y-1,mint);
                return;
            }
            if (season==3 && night)
            {
                for (int i=0;i<5;i++)
                {
                    int x=10+(i*61+a/(3+i))%174, y=23+i*7+(int)(2*Math.Sin(a*.08+i));
                    for (int j=-2;j<=2;j++)
                    {
                        int half=20-4*Math.Abs(j);
                        for(int u=x-half;u<=x+half;u++)
                        {
                            int idx=(y+j+Y)*W+u+X;
                            int c=px[idx];
                            px[idx]=C((((c&0xfefefe)>>1)+0x565575));
                        }
                    }
                }
                return;
            }
            for(int i=0;i<(active ? 10 : 21);i++)
            {
                int x=26+i*53%126+(int)(5*Math.Sin(a*.075+i*.7));
                int y=-8+(int)((i*29L+(2+i%3)*(long)a/4)%91);
                if (season==1)
                {
                    E(x,y,2,1,night ? white : 0xff94b5);
                    L(x-1,y,x+(y%6<3 ? 1 : -1),y-2,night ? 0xe1eeff : 0xffdbed);
                    P(x-1,y+1,night ? 0xd7c7f7 : rose);
                }
                else if (season==2)
                {
                    int phase=(a+i*7)%31;
                    if (phase>=20) continue;
                    y=43+(int)(17*Math.Cos(a*.04+i));
                    if (phase<12) E(x,y,2,2,0x918f50);
                    D(x,y,1,1,light);
                    P(x,y,white);
                }
                else
                {
                    D(x,y,2,3,i%2==0 ? honey : red);
                    R(x-3,y-1,7,2,i%2==0 ? gold : 0xff8749);
                    L(x,y,x+1,y+3,oak);
                }
            }
        }

        public bool IsGlass(int index)
        {
            return room[index] == C(glass);
        }
    }
}
