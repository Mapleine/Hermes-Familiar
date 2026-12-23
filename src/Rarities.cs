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

        void RareScene(Mood m, int x, int y)
        {
            int k = t%24;
            int bob = Wave(24,2);
            int sway = Wave(24,5);
            int lift = Wave(12,2);
            if (m == Mood.Idle)
            {
                int j = 102+bob;
                B(x-10,j-11,21,24,pine);
                R(x-8,j-9,17,19,leaf);
                R(x-6,j-8,2,15,mint);
                B(x-11,j-13,23,5,honey);
                for (int i = 0; i < 6; i++)
                {
                    int a = (k+4*i)%24;
                    int u = x+(i%2 == 0 ? 1 : -1)*(a*2+i);
                    Star(u,j-3-a*3,1+a%3,a%2 == 0 ? light : mint);
                }
                Hand(x-12,j+3,65,104);
                Hand(x+12,j+3,111,104);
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
            else if (m == Mood.Researching)
            {
                int a = 88+sway;
                O(a,102,16,16,honey);
                O(a,102,13,13,paper);
                D(a,102,11,2,gold);
                D(a,102,2,11,gold);
                L(a-sway,112,a+sway,92,pine,3);
                L(a,102,a+sway,92,red,3);
                O(a,102,3,3,gold);
                Hand(a-15,107,65,104);
                Hand(a+15,107,111,104);
                Star(a+12,90,2+k%3,white);
            }
            else if (m == Mood.Thinking)
            {
                int a = x+sway*4;
                int h = 30+bob;
                O(x,30,34,9,sky);
                E(x,30,32,7,navy);
                Star(x,30,6+lift,gold);
                O(a,h,5,5,mint);
                O(2*x-a,60-h,4,4,pink);
                L(a-7,h+2,a+7,h-2,light);
                Hand(72,99+bob,64,105);
                Hand(107,94-bob,108,104);
            }
            else if (m == Mood.Downloading)
            {
                int fall = k < 15 ? k*5 : 70;
                int a = 143-fall*fall/100;
                int h = 30+fall;
                for (int i = 1; i < 5; i++)
                {
                    Star(a+i*3,h-i*5,1+i%2,i%2 == 0 ? gold : mint);
                }
                int dip = k == 15 ? 4 : 0;
                Hand(77,106+dip,66,104);
                Hand(107,106+dip,111,104);
                Parcel(a,h+dip);
            }
            else if (m == Mood.Writing)
            {
                Sheet(88,115,false);
                int dx = k < 8 ? 0 : (k-8)*6;
                int a = 78+dx;
                int h = 104-dx*dx/105;
                Hand(70,105-bob,65,104);
                Hand(104,100-sway,110,104);
                F(ink,a-14,h-2,a+17,h-10,a-5,h+10,a-6,h+3);
                F(white,a-12,h-2,a+14,h-9,a-4,h+7,a-5,h+2);
                L(a-5,h+2,a+13,h-8,tan);
                if (dx > 0) { Star(a-12,h+7,2,light); }
            }
            else if (m == Mood.Composing)
            {
                B(71,100,34,17,wood);
                B(69,99,38,5,gold);
                D(88,110,5,4,honey);
                O(88,110,2,2,red);
                L(107,108,116,108,ink,2);
                L(116,108,116,108+sway,oak,2);
                Hand(70,109,64,105);
                Hand(117,108+sway,108,103);
                O(88,95,5,4,mint);
                D(88+sway,90,5,6,light);
                for (int i = 0; i < 3; i++)
                {
                    int age = (k+8*i)%24;
                    Note(122+age/2,85-age*2,i == 1 ? pink : gold);
                }
            }
            else if (m == Mood.Approval)
            {
                int h = 85+bob;
                int a = 121+sway;
                E(a,h,11,8,0xb3ace3);
                O(a+7,h-6,6,6,paper);
                P(a+9,h-7,ink);
                D(a+14,h-5,3,1,gold);
                F(white,a,h,a-19,h-8-lift*3,a-11,h+2);
                Parcel(a,h+14);
                Hand(a-12,h+18,108,104);
                Hand(69,99+bob,64,103);
            }
            else if (m == Mood.Complete)
            {
                int h = y-33+bob;
                F(ink,x-20,h-15,x-8,h-6,x,h-21,x+9,h-6,x+20,h-15,x+16,h+2,x-16,h+2);
                F(gold,x-18,h-12,x-7,h-4,x,h-18,x+8,h-4,x+18,h-12,x+15,h,x-15,h);
                B(x-17,h-3,35,6,honey);
                D(x,h-4,6,7,red);
                D(x,h-5,3,4,pink);
                Star(x,h-18,3,white);
                for (int s = -1; s <= 1; s += 2)
                {
                    Star(x+s*26,h-5,3+lift,light);
                    Hand(x+s*33,y+11+sway,x+s*20,100);
                }
            }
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
            else if (m == Mood.Resting)
            {
                int a = 122+sway;
                int h = 37+bob;
                O(111,57,2,2,paper);
                O(116,51,3,3,paper);
                O(a,h-6,21,16,paper);
                F(wood,a-16,h,a+16,h,a+9,h+6,a-9,h+6);
                F(leaf,a-1,h-2,a-1,h-19,a-14,h-2);
                F(pink,a+1,h-2,a+1,h-15,a+12,h-2);
                L(a-11,h+7,a+11,h+7,mint,2);
                Hand(74,111,65,104);
                Hand(100,111,111,104);
            }
            else if (m == Mood.Tea)
            {
                B(78,94,21,23,pine);
                R(80,97,17,17,mint);
                R(82,99,2,13,white);
                L(94,99,101+sway,78,red,2);
                O(88,94,10,4,leaf);
                O(86,90,7,6,paper);
                Flower(90,85+bob,pink);
                Hand(76,103,65,104);
                Hand(100+sway,93,110,104);
            }
            else if (m == Mood.Pet)
            {
                int a = 97+sway;
                B(a-17,87,35,31,wood);
                B(a-15,89,31,27,gold);
                R(a-12,92,25,21,leaf);
                D(a-7,98,3,5,paper);
                D(a+7,98,3,5,paper);
                O(a,104,10,8,paper);
                E(a-5,100,4,4,honey);
                R(a-6,103,2,3,ink);
                R(a+4,103,2,3,ink);
                D(a,107,2,1,pink);
                Hand(a-17,107,70,104);
                Hand(a+17,107,115,104);
                Heart(147,75+bob,pink);
            }
            else if (m == Mood.Hello)
            {
                int a = 122+sway;
                int h = 75+bob;
                O(a,h,14,15,paper);
                E(a,h,12,13,red);
                Flower(a,h,gold);
                L(a,h+14,a,102,wood,3);
                Hand(a,97,109,104);
                Hand(64,91+sway,65,102);
                Star(a+14,h-12,3+lift,light);
            }
            else
            {
                int a = 88+sway*3;
                int h = 107+bob;
                B(62,99,54,20,paper);
                for (int i = 0; i < 5; i++)
                {
                    int c = i == 0 ? red : i == 1 ? honey : i == 2 ? gold : i == 3 ? mint : sky;
                    L(66,104+i*2,a,h-4+i*2,c,2);
                }
                L(a,h,a+14,h-23,ink,4);
                L(a+1,h,a+15,h-23,gold,2);
                D(a,h,4,5,leaf);
                Hand(64,111,64,104);
                Hand(a+11,h-15,110,104);
                Star(a-4,h-5,3+lift,white);
            }
        }
    }
}
