using System;

namespace Moonleaf
{
    public partial class Library
    {
        void LensShine(int x, int y, int k)
        {
            // A line of window light climbs both lenses as she tips her head.
            int sweep = Math.Min(17, Math.Min(k - 3, 36 - k) * 2);
            for (int s = -1; s <= 1; s += 2)
            {
                int a = x + 11*s;
                for (int v = -8; v <= 8; v++)
                    for (int u = -8; u <= 8; u++)
                    {
                        int d = 10 - v + u/2;
                        if (u*u+v*v > 67 || d > sweep) continue;
                        int edge = (u + 2*v + k*2 + 72) % 18;
                        P(a+u, y+v, d == sweep ? mint : edge < 4 ? 0xc0f5ff : v > 4 ? 0x9edbee : white);
                    }
                if (k >= 11 && k <= 25)
                    Star(a + 6*s, y-5, 1 + Math.Max(0, Wave(12,2)), white);
            }
        }

        void Study(int x, int y)
        {
            Glasses(x,y);
            int k = t % 48;
            if (Variant == 5)
            {
                // Lift an illustrated index card, then slip it behind the brass label.
                int lift = Math.Min(18,Math.Min(k,47-k)*2);
                int a = 72 + Math.Max(0,Math.Min(33,(k-9)*2));
                // Both cuffs are behind the drawer. Only the fingers wrap over the rim.
                int z = 105-lift;
                // Release before the card drops into the slot, then reach back for the next one.
                int handX = a-10-Math.Max(0,k-41)*5;
                Sleeve(handX,z+2,63,106);
                Sleeve(123,107,114,102);
                B(92,97,29,19,wood);
                for(int i=0; i<3; i++)
                {
                    B(94,95+3*i,25,10,paper);
                    R(95+i*8,94+3*i,6,3,i==0 ? pink : i==1 ? mint : gold);
                }
                Tome(57,115,28,6,leaf);
                Tome(58,109,26,5,red);
                B(a-10,z-7,22,15,tan);
                R(a-9,z-6,20,12,paper);
                R(a-7,z-4,6,8,pine);
                Star(a-4,z,2,mint);
                for(int i=0;i<3;i++) R(a+1,z-3+i*3,7-i,1,oak);
                B(91,104,31,14,oak);
                B(93,106,27,10,wood,honey);
                B(99,108,14,6,light,gold);
                R(102,110,8,1,dk);
                Paw(handX,z+3);
                Paw(122,108);
                if (k>38) Star(114,102,1+(k-39)%3,gold);
                return;
            }

            LensShine(x, y, k);

            if (Variant == 0)
            {
                // Elbows planted on the desk, with alternating fingers over the knuckles.
                int h = y + 13 + Math.Max(0,Wave(48,2));
                E(x,114,27,3,wood);
                for (int s = -1; s <= 1; s += 2)
                {
                    Sleeve(x+8*s,h+4,x+22*s,111);
                    L(x+17*s,108,x+21*s,109,hem);
                    P(x+13*s, h+7, gold);
                    Paw(x+6*s,h+1);
                }
                E(x,h+1,8,5,peach);
                for (int j = 3; j >= 0; j--)
                {
                    int s = j%2 == 0 ? 1 : -1, yy = h-4+j*2;
                    L(x-6*s,yy+1,x+4*s,yy,rose,3);
                    L(x-6*s,yy+1,x+4*s,yy,j==3 ? peach : skin,2);
                    R(x+3*s,yy,2,1,silk);
                }
                Tome(89,117,26,5,pine);
                Tome(62,116,23,5,red);
                D(x,110,2,3,gold);
                P(x,110,white);
            }
            else
            {
                Sleeve(66,104,62,107);
                Sleeve(110,104,114,107);
                Book(88,113+Wave(24,1),true);
                for (int i=0; i<4; i++)
                {
                    int age=(t+7*i)%28, side=i%2==0 ? -1 : 1;
                    int xx=x+side*(29+age/3), yy=104-age;
                    D(xx,yy,2,3,ink);
                    Star(xx,yy,age<20 ? 2 : 1,i<2 ? mint : gold);
                }
            }
        }

        void Constellation(int x)
        {
            int k=t%48;
            int[] ax = {46,52,70,88,106,124,130};
            int[] ay = {70,47,32,25,32,47,70};
            for (int i=0; i<ax.Length; i++)
            {
                int age = (k-i*4+48)%48;
                if (i>0)
                    L(ax[i-1],ay[i-1],ax[i],ay[i],age < 4 ? light : leaf);
                Star(ax[i],ay[i],age<5 ? 4 : age<23 ? 2 : 1,i%2==0 ? mint : gold);
            }
            if (k>=25 && k<43)
            {
                int z = 25+Wave(16,2);
                D(x,z,6,8,ink); D(x,z,5,7,gold); D(x,z,3,5,pine);
                Star(x,z,2,white);
            }
        }
    }
}
