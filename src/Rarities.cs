namespace Moonleaf
{
    public partial class Library
    {
        void Overclock(int x, int y)
        {
            // A knotted terry band sits above her fringe. The tails flick on each burst.
            int h = y - 24;
            int flutter = Wave(6, 2);
            F(ink, x-25,h, x-43,h-8+flutter, x-40,h+1, x-44,h+8+flutter, x-25,h+4);
            F(red, x-26,h+1, x-41,h-6+flutter, x-38,h+1, x-42,h+6+flutter, x-26,h+3);
            for (int i = -29; i <= 29; i++)
            {
                int top = h + i*i/132;
                R(x+i,top,1,9,ink);
                R(x+i,top+1,1,7,red);
                R(x+i,top+2,1,4,paper);
                P(x+i,top+6,pink);
            }
            O(x-28,h+5,4,4,red);
            D(x,h+4,5,5,ink);
            Star(x,h+4,4,gold);
            for (int s = -1; s <= 1; s += 2)
            {
                int a = x + s*11;
                E(a,y,8,8,0x92c9df);
                E(a,y-1,8,6,0xd4edf1);
                int glint = Wave(16,3);
                L(a-5+glint,y+4,a+1+glint,y-5,white,2);
                L(a+glint,y+4,a+4+glint,y-3,white);
                int k = (t+4*s+4)%16;
                int drop = y-15+k;
                if (k < 12)
                {
                    D(x+s*32,drop,3,5,ink);
                    O(x+s*32,drop+2,3,3,0x64caec);
                    D(x+s*32,drop,2,3,0x64caec);
                    P(x+s*32-1,drop+1,white);
                }
            }
            Glasses(x,y);
            Computer(Mood.Compressing);
        }

        void Parcel(int x, int y)
        {
            B(x-13,y-8,27,17,paper);
            L(x-12,y-7,x,y+2,honey,2);
            L(x+12,y-7,x,y+2,honey,2);
            D(x,y+2,4,4,red);
            Star(x,y+2,2,gold);
        }

        void CaseBoard(int x, int y)
        {
            int k = t%24;
            int drop = k < 3 ? (3-k)*12 : k > 20 ? (k-20)*12 : 0;
            if (drop >= 24)
            {
                Hand(66,108,65,104);
                Hand(109,108,111,104);
                return;
            }
            int a = 136;
            int h = 74+drop;
            Sleeve(a-8,h+22,110,104);
            B(a-20,h-18,43,36,wood);
            B(a-18,h-16,39,32,0xc87a50,honey);
            for (int i = 0; i < 5; i++)
            {
                int u = a-13+i*7;
                int v = h+(i%2 == 0 ? -9+i : 6);
                R(u-4,v-2,10,10,oak);
                R(u-4,v-3,9,10,i == 1 ? mint : i == 2 ? 0xffa6be : light);
                R(u-2,v+2,5,1,wood);
                R(u-2,v+4,3,1,honey);
            }
            L(a-13,h-9,a-6,h+6,red,2);
            L(a-6,h+6,a+15,h-5,red,2);
            L(a+15,h-5,a-13,h-9,red,2);
            L(a+1,h-7,a+8,h+6,red,2);
            for (int i = 0; i < 5; i++)
            {
                O(a-13+i*7,h+(i%2 == 0 ? -9+i : 6),2,2,pink,red);
            }
            Paw(a-7,h+18);
            int u0 = x-11+Wave(12,2);
            int v0 = k > 14 ? 90 : y+drop;
            L(u0-15,v0+18,u0,v0,ink,6);
            L(u0-14,v0+19,u0,v0,oak,3);
            Hand(u0-12,v0+17,65,104);
            O(u0,v0,12,12,gold);
            O(u0,v0,10,10,0xbce7f4);
            if (k > 14)
            {
                L(u0-6,v0+2,u0+1,v0-6,white,2);
                return;
            }
            E(u0+2,v0,5,6,navy);
            E(u0+3,v0-1,3,4,ink);
            L(u0-7,v0,u0-2,v0-6,white,2);
            P(u0+4,v0-3,white);
        }

        void PuzzleClick(int x)
        {
            int j = t % 48;
            int gap = System.Math.Min(10, System.Math.Max(0, System.Math.Max(27-j, j-39)*2));
            int rise = System.Math.Max(0, 4-System.Math.Abs(28-j));
            int h = 105-rise;
            int wobble = gap*Wave(24,4)/10;
            int a = x-gap, b = x+gap;
            int left = h+wobble, right = h-wobble;
            Sleeve(a-17,left+4,64,104);
            Sleeve(b+17,right+4,110,104);
            // Recess on the mint piece, matching tab on the rose one.
            B(b-1,right-9,19,19,pine);
            R(b,right-8,16,13,mint);
            R(b+1,right-8,14,2,0xd2ffed);
            O(b+8,right-11,4,4,mint);
            R(b+6,right-11,5,5,mint);
            O(b+3,right,5,5,shade);
            R(b-1,right-2,4,5,shade);
            B(a-17,left-9,18,19,red);
            R(a-16,left-8,16,13,pink);
            R(a-15,left-8,14,2,0xffc7bd);
            O(a-9,left-10,4,4,shade);
            O(a+3,left,4,4,pink);
            R(a-2,left-2,6,5,pink);
            R(a+2,left-2,3,1,white);
            Paw(a-17,left+5);
            Paw(b+17,right+5);
            if (j >= 27 && j < 41)
            {
                int age = j-27;
                Heart(x,29-age*2,pink);
                for (int s = -1; s <= 1; s += 2)
                {
                    Star(x+s*(9+age),22-age,age < 7 ? 3 : 1,light);
                    if (age < 6) { Star(x+s*(20+age),h-11-age,3,gold); }
                }
            }
        }

        void EurekaKettle(int x, int y)
        {
            int j = t%48;
            int a = 105;
            int h = 104;
            int pop = System.Math.Max(0, 9-System.Math.Abs(j-28)*2);
            Hand(x-17,y+14,64,105);
            Sleeve(a+19,h,105,105);
            E(a,115,18,2,wood);
            Teapot(a,h);
            TeaLid(a,h-12-pop);
            Paw(a+19,h);
            // Steam curls up from under the lid and becomes a thought.
            for (int i = 0; i < 4; i++)
            {
                int age = (j+6*i)%24;
                int u = a+9+age+Wave(16,2);
                O(u,91-age,1+age/10,1+age/10,white,0xa7dce5);
            }
            int z = 135+Wave(24,2);
            int top = 32+Wave(16,2)+System.Math.Max(0,System.Math.Max(4-j,j-43))*3;
            if (j >= 26 && j < 42)
            {
                B(z-4,top-3,9,21,gold);
                R(z-2,top,2,11,light);
                O(z,top+24,4,4,gold);
                Star(z-12,top+5,3,white);
                Star(z+11,top+15,3,light);
            }
            else
            {
                L(z-9,top+6,z-5,top,sky,8);
                L(z-5,top,z+5,top,sky,8);
                L(z+5,top,z+9,top+6,sky,8);
                L(z+9,top+6,z,top+14,sky,8);
                L(z,top+14,z,top+17,sky,8);
                L(z-9,top+6,z-5,top,white,5);
                L(z-5,top,z+5,top,white,5);
                L(z+5,top,z+9,top+6,white,5);
                L(z+9,top+6,z,top+14,white,5);
                L(z,top+14,z,top+17,white,5);
                O(z,top+25,3,3,white,sky);
            }
        }

        void Idea(int x)
        {
            int k = t%24;
            int h = 19+Wave(12,1);
            Hand(66,105,65,102);
            Hand(109,105,110,102);
            if (k < 8)
            {
                for (int i = 0; i < 8; i++)
                {
                    int j = (i+k)%8;
                    int u = j < 3 ? j*6-6 : j == 3 ? 9 : j < 7 ? 30-j*6 : -9;
                    int v = j < 3 ? -7 : j == 3 || j == 7 ? 0 : 7;
                    B(x+u-2,h+v-2,6,6,i < 3 ? sky : i < 6 ? 0x74bdff : white);
                }
            }
            else if (k >= 13 && k < 17)
            {
                int d = (k-12)*5;
                for (int s = -1; s <= 1; s += 2)
                {
                    D(x+s*d,h-d/2,2,4,white);
                    D(x+s*d/2,h+d,3,2,gold);
                    Star(x+s*d,h+5,3,light);
                }
            }
            else
            {
                bool bright = k >= 17;
                int r = bright ? 12 : 9;
                int c = bright ? 0xffef72 : k%2 == 0 ? gold : sky;
                if (bright)
                {
                    for (int s = -1; s <= 1; s += 2)
                    {
                        Star(x+s*20,h,3+Wave(6,1),white);
                        L(x+s*12,h-12,x+s*16,h-16,gold,2);
                        L(x+s*12,h+12,x+s*16,h+16,gold,2);
                    }
                    E(x,h,15,15,light);
                }
                O(x,h,r,r,c);
                B(x-5,h+r-2,11,8,sky);
                R(x-4,h+r,9,2,white);
                R(x-3,h+r+3,7,1,lilac);
                L(x-4,h,x,h+5,wood);
                L(x,h+5,x+4,h,wood);
                L(x,h+5,x,h+r-3,wood);
                E(x-4,h-4,2,3,white);
                if (bright) { Star(x+4,h-4,4,white); }
            }
        }

        void OrbitMail(int x)
        {
            int k = t%24;
            int u = Wave(24,32);
            int v = k < 12 ? 7-k : k-19;
            O(x,20,38,10,gold);
            E(x,20,36,8,navy);
            Star(x,20,7+Wave(12,2),light);
            O(x+u,20+v,6,6,mint);
            L(x+u-8,23+v,x+u+8,17+v,white);
            O(x-u,20-v,4,4,pink);
            int d = k < 5 ? 0 : k < 17 ? k-5 : 12;
            int a = x+51-d*d/3;
            int h = 22+d*7+(k == 17 ? 4 : 0);
            Hand(73,108+(k == 17 ? 4 : 0),66,104);
            Hand(108,108+(k == 17 ? 4 : 0),111,104);
            if (k < 5) { Star(x+50,21,2+k,white); }
            else
            {
                if (k < 18)
                {
                    for (int i = 1; i < 6; i++)
                    {
                        Star(a+i*d/2,h-i*5,1+i%2,i%2 == 0 ? gold : mint);
                    }
                }
                Parcel(a,h);
                if (k >= 18) { Star(a+16,h-12,3,light); }
            }
        }

        void MirrorBall(int x)
        {
            int h = 17+Wave(12,1);
            L(x,-12,x,h,ink,3);
            L(x+1,-12,x+1,h,white);
            O(x,h,17,17,navy);
            for (int j = -3; j <= 3; j++)
            {
                for (int i = -4; i <= 4; i++)
                {
                    int u = i*4+t%4-1;
                    int c = (i+j+15-t/4%5)%5;
                    if (u*u+j*j*16 < 196)
                    {
                        R(x+u-1,h+j*4-1,3,3,c == 0 ? pink : c == 1 ? mint : c == 2 ? light : c == 3 ? lilac : white);
                    }
                }
            }
            Star(x+Wave(16,9),h-6,4,white);
            for (int s = -1; s <= 1; s += 2)
            {
                int a = x+s*(49+Wave(24,10));
                int c = s < 0 ? pink : mint;
                L(x+s*14,h+8,a,52,c,2);
                Star(a,52,4,white);
                Note(a+s*6,76+Wave(12,4),c);
                E(a,116,13,2,c);
                Hand(x+s*34,88+s*Wave(12,10),x+s*21,102);
            }
        }

        void Watch(int x)
        {
            int k = t%24;
            int h = 98+(k < 4 ? (4-k)*2 : k > 20 ? (k-20)*2 : 0);
            int tap = k < 8 ? 7 : (k%5)*2;
            int a = x+17;
            Hand(a+15,h+8,111,104);
            O(a,h-17,5,5,gold);
            E(a,h-17,2,2,wood);
            O(a,h,16,16,honey);
            O(a,h,14,14,paper,gold);
            for (int s = -1; s <= 1; s += 2)
            {
                R(a-1,h+11*s,3,2,wood);
                R(a+11*s,h-1,2,3,wood);
                D(a+8*s,h-8,1,1,honey);
                D(a+8*s,h+8,1,1,honey);
            }
            L(a,h,a-6,h-4,navy,2);
            L(a,h,a+4+k/6,h-8+k/6,red,2);
            O(a,h,2,2,gold);
            Hand(a-14-tap,h-4-tap,65,104);
            if (tap == 0) { Star(a-18,h-13,4,light); }
        }

        void SweetCrown(int x, int y)
        {
            int h = y-34+Wave(24,1);
            F(ink,x-21,h-15,x-9,h-7,x,h-23,x+9,h-7,x+21,h-15,x+16,h+2,x-16,h+2);
            F(gold,x-19,h-12,x-8,h-5,x,h-20,x+8,h-5,x+19,h-12,x+15,h,x-15,h);
            B(x-17,h-3,35,6,honey);
            R(x-15,h-2,31,2,light);
            for (int s = -1; s <= 1; s += 2)
            {
                O(x+s*19,h-14,3,3,white,honey);
                D(x+s*12,h-5,3,4,red);
                D(x+s*12,h-6,2,2,pink);
                for (int i = 1; i <= 3; i++)
                {
                    E(x+s*i*5,h,1,1,white);
                }
                Star(x+s*26,h-5,3+Wave(12,2),light);
                Hand(x+s*33,y+11+Wave(24,5),x+s*20,100);
            }
            D(x,h-7,8,9,light);
            Heart(x,h-6,red);
            Heart(x,h-8,pink);
            P(x-2,h-10,white);
            Star(x,h-19,4,white);
        }

        void Snores()
        {
            for (int i = 0; i < 3; i++)
            {
                int age = (t+i*8)%24;
                int x = 80+age+Wave(24,5);
                int y = 99-age*4;
                int w = 4+age/4;
                for (int j = 0; j < 3; j++)
                {
                    int r = 4-j;
                    int c = j == 0 ? navy : j == 1 ? lilac : white;
                    for (int d = -w; d <= w; d++)
                    {
                        E(x+d,y-w,r,r,c);
                        E(x-d,y+d,r,r,c);
                        E(x+d,y+w,r,r,c);
                    }
                }
            }
        }

        void Berry(int x, int y)
        {
            D(x,y+1,6,7,red);
            E(x,y-1,5,4,pink);
            R(x-4,y-5,9,2,leaf);
            D(x,y-6,2,3,mint);
            P(x-2,y-2,white);
            P(x+2,y,light);
            P(x-1,y+2,light);
        }

        void Parfait(int x)
        {
            int a = x+34;
            Sleeve(a+13,104,x+22,104);
            O(a,117,12,3,0xa6def2);
            B(a-3,105,7,12,white);
            F(ink,a-17,88,a+17,88,a+9,109,a-9,109);
            for (int i = 0; i < 19; i++)
            {
                int w = 15-i*2/5;
                R(a-w,89+i,w*2+1,1,i < 4 ? pink : i < 9 ? paper : i < 13 ? red : i < 16 ? light : honey);
                R(a-w+2,89+i,2,1,white);
            }
            L(a+7,88,a+15,66,wood,5);
            L(a+8,88,a+16,67,gold,2);
            O(a,88,17,4,paper);
            E(a,84,13,6,white);
            E(a-1,78,8,5,paper);
            E(a,75,5,4,white);
            Berry(a-9,85);
            Berry(a+9,85);
            Berry(a,71);
            Paw(a+13,104);
            int h = 96+Wave(24,8);
            Hand(x-19,h+12,x-23,104);
            L(x-18,h+11,x-5,h,navy,3);
            L(x-18,h+11,x-5,h,white);
            O(x-4,h,5,3,lilac);
            E(x-4,h-2,4,2,pink);
            Star(a+21,83,2+t%3,light);
        }

        void Portrait(int x)
        {
            int h = 107+Wave(24,1);
            for (int s = -1; s <= 1; s += 2) Sleeve(x+s*21,h+5,x+s*25,104);
            B(x-21,h-17,43,35,wood);
            B(x-19,h-15,39,31,gold,honey);
            B(x-16,h-13,33,27,pine);
            E(x,h,14,12,leaf);
            F(ink,x-11,h,x-11,h-10,x-4,h-6,x+4,h-6,x+11,h-10,x+11,h);
            O(x,h+1,12,8,paper);
            for (int s = -1; s <= 1; s += 2)
            {
                int a = x+5*s;
                E(a,h-4,4,3,s < 0 ? honey : wood);
                D(x+9*s,h-6,1,2,pink);
                E(a,h+1,1,2,ink);
                P(a,h,white);
                R(a-1,h+4,3,1,pink);
                L(x+8*s,h+3,x+14*s,h+2,wood);
                D(x+4*s,h+10,4,3,red);
                Flower(x+17*s,h-13,light);
                Paw(x+s*21,h+5);
            }
            D(x,h+3,2,1,wood);
            E(x,h+10,2,2,gold);
            Star(x+10+Wave(24,5),h-14,3,white);
        }

        void Biscuits(int x)
        {
            int a = 149;
            int press = Wave(12,2);
            O(a,115,22,6,sky);
            E(a,114,20,4,lilac);
            R(a-14,118,29,1,0xffc4ee);
            for (int s = -1; s <= 1; s += 2)
            {
                int u = a+s*5;
                int h = 111+s*press;
                bool down = s*press > 0;
                int width = down ? 4 : 3;
                E(u,115,down ? 5 : 3,1,sky);
                R(u-3,107,7,h-107,ink);
                R(u-2,106,5,h-105,paper);
                O(u,h,width,down ? 2 : 3,paper);
                R(u-2,h-2,5,2,paper);
                P(u-1,h+(down ? 1 : 2),tan);
                P(u+1,h+(down ? 1 : 2),tan);
                D(a+s*16,114,2,2,white);
                Hand(x+s*13,107,x+s*22,103);
            }
        }

        void Chalk(int x)
        {
            // Paint both sleeves first. The brush hand stays below the bottom rail.
            int k = t%48;
            int n = System.Math.Min(26,k);
            int tip = x-12+(k < 36 ? n : (47-k)*26/11);
            int top = k < 36 ? 106-n*(26-n)/25 : 106+System.Math.Min(3,System.Math.Min(k-36,47-k));
            int grip = x+7+(tip-x)/2;
            Sleeve(x-24,108,65,104);
            Sleeve(grip,117,111,105,5);
            B(x-23,90,47,23,wood);
            B(x-21,92,43,20,0x183e45,honey);
            R(x-22,111,45,1,tan);
            for (int i = 0; i <= n; i++)
            {
                int u = x-12+i;
                int h = 106-i*(26-i)/25;
                R(u,h-4,1,2,pink);
                R(u,h-2,1,2,light);
                R(u,h,1,2,mint);
                R(u,h+2,1,2,0x86daff);
            }
            Star(x-15,97,k >= 27 ? 3 : 1,light);
            Star(x+15,97,k >= 30 ? 3 : 1,white);
            Paw(x-24,108);
            L(tip-1,top,grip-1,117,ink,3);
            L(tip,top,grip,117,honey);
            L(tip,top,tip+(grip-tip)/4,top+3,white,2);
            Paw(grip,117);
        }

        void Firefly(int x, int y, int phase)
        {
            int age = (t+phase)%16;
            bool lit = age >= 4 && age <= 11;
            if (lit) E(x,y,3,3,0x908555);
            if (age == 7 || age == 8) Star(x,y,4,light);
            E(x,y,2,2,lit ? gold : leaf);
            R(x-1,y-1,3,2,lit ? white : light);
            R(x-1,y-2,3,1,dk);
            int wing = age%4 < 2 ? 3 : 2;
            R(x-3,y-wing,2,1,mint);
            R(x+2,y-wing,2,1,mint);
        }

        void FireflyLantern(int x, int j)
        {
            Sleeve(x-14,j+5,65,104);
            Sleeve(x+14,j+5,111,104);
            // Rolled lip, indigo glass and a curved bright edge.
            O(x,j+1,14,13,glazeLight);
            E(x,j+1,12,11,navy);
            E(x,j+2,11,9,pine);
            B(x-9,j-13,19,6,glazeLight);
            R(x-7,j-11,15,6,navy);
            O(x,j-13,11,3,glazeLight);
            E(x,j-13,8,1,navy);
            R(x-9,j-9,19,2,gold);
            R(x-8,j-9,6,1,light);
            R(x-11,j-4,2,6,white);
            R(x-9,j-6,2,2,white);
            R(x+10,j-3,1,5,mint);
            R(x-6,j+11,12,1,white);
            Firefly(x-5+Wave(24,2),j+2+Wave(16,2),0);
            Firefly(x+4+Wave(16,2),j-2-Wave(24,2),6);
            Firefly(x+3-Wave(24,2),j+6+Wave(12,1),10);
            // A pair escape along the outside of her hair, clear of her eyes.
            for (int s = -1; s <= 1; s += 2)
            {
                int age = (t+(s+1)*12)%48;
                int outwards = System.Math.Min(42,age*3);
                int height = age < 14 ? age/3 : (age-14)*2+4;
                int u = x+s*outwards+Wave(12,2);
                int v = j-14-height+Wave(16,2);
                if (age < 43) Firefly(u,v,s*3+4);
                if (age >= 43) Star(u,v,48-age,light);
            }
            Paw(x-14,j+5);
            Paw(x+14,j+5);
        }

        void ExtraScene(Mood m, int x, int y)
        {
            int k = t%24;
            int bob = Wave(24,2);
            int sway = Wave(24,5);
            int lift = Wave(12,2);
            if (m == Mood.Idle)
            {
                FireflyLantern(x,106+Wave(24,1));
            }
            else if (m == Mood.Reading)
            {
                Glasses(x,y);
                Sleeve(x-22,107,65,103);
                Sleeve(x+22,107,111,103);
                Book(x,115,false);
                int top = 91-bob;
                B(x-13,top+5,27,9+bob,0xb699d7);
                for (int s = -1; s <= 1; s += 2)
                {
                    int a = x+s*11;
                    B(a-4,top,9,12,paper);
                    D(a,top+4,1,2,navy);
                    F(ink,a-6,top,a,top-9,a+6,top);
                    F(red,a-4,top-1,a,top-7,a+4,top-1);
                }
                O(x,100,4,5,wood);
                Star(x,top-5,3,gold);
            }
            else if (m == Mood.Researching) { CaseBoard(x,y); }
            else if (m == Mood.Thinking)
            {
                if (Variant == 4) PuzzleClick(x);
                else if (Variant == 5) EurekaKettle(x,y);
                else Idea(x);
            }
            else if (m == Mood.Downloading) { OrbitMail(x); }
            else if (m == Mood.Writing)
            {
                Sheet(88,115,false);
                int dx = k < 6 ? 0 : (k-6)*8;
                int a = 83+dx;
                int h = 104-dx*dx/132-Wave(12,2);
                Hand(69,106-bob,65,104);
                Hand(101+sway,103-sway,110,104);
                for (int i = 1; i < 6; i++)
                {
                    if (dx > i*7) { D(a-14-i*5,h+i*3,1,1,light); }
                }
                F(ink,a-17,h-3,a+19,h-11,a-4,h+11,a-7,h+3);
                F(white,a-14,h-3,a+15,h-10,a-4,h+8,a-6,h+2);
                F(lilac,a-6,h+2,a+15,h-10,a-4,h+8);
                L(a-6,h+2,a+15,h-10,sky);
                L(a-4,h+7,a+13,h-8,white);
                if (dx > 0) { Star(a-12,h+7,2,light); }
            }
            else if (m == Mood.Composing) { MirrorBall(x); }
            else if (m == Mood.Approval) { Watch(x); }
            else if (m == Mood.Complete) { SweetCrown(x,y); }
            else if (m == Mood.Error)
            {
                int h = 29+bob;
                O(x,h,23,7,navy);
                O(x-7,h-5,10,8,sky);
                E(x+8,h-4,9,7,sky);
                for (int i = 0; i < 7; i++)
                {
                    int drop = (k+5*i)%12;
                    L(x-18+i*6,h+8+drop,x-19+i*6,h+11+drop,0x8ee4ff);
                }
                Hand(x-25,77+lift,65,102);
                Hand(x+25,77-lift,110,102);
            }
            else if (m == Mood.Tea) { Parfait(x); }
            else if (m == Mood.Pet && Variant == 4) { Biscuits(x); }
            else if (m == Mood.Pet) { Portrait(x); }
            else if (m == Mood.Hello)
            {
                for (int s = -1; s <= 1; s += 2)
                {
                    if (y < 91)
                    {
                        int dy = y - 76;
                        Sleeve(x + s * 23, 108, s < 0 ? x - 25 : x + 23, (s < 0 ? 106 : 105) + dy);
                    }
                    Paw(x+s*23,108);
                    if (y > 98) continue;
                    E(x+s*15,y+7,6,3,0xff8993);
                    for (int i = -3; i <= 3; i += 3)
                    {
                        L(x+s*15+i,y+6,x+s*15+i-1,y+8,0xff586e);
                    }
                }
                if (k >= 6 && k < 21) { Heart(x+40,67-k,pink); }
            }
            else { Chalk(x); }
        }
    }
}
