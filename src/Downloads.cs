using System;

namespace Moonleaf
{
    public partial class Library
    {
        // One six-second performance. The meter is choreography, not a byte count.
        internal const int TransferFrames = 48;
        void DownloadPose(ref int x, ref int y, ref int gaze, ref Mood expression)
        {
            int k = t % TransferFrames;
            x = Variant == 2 ? 71 : 74;
            gaze = 2;
            if (Variant == 0)
            {
                x -= Math.Min(5, k / 6) + Math.Max(0, 4-Math.Abs(k-27));
                y += k < 18 ? 3 : k < 29 ? 0 : k < 35 ? -4 : 1;
                expression = k < 15 ? Mood.Reading : k < 24 ? Mood.Idle : Mood.Downloading;
            }
            else
            {
                if (Variant == 2 && k >= 30) y -= Math.Max(0, Wave(14, 4));
                expression = k < 9 ? Mood.Reading : k < 33 ? Mood.Downloading : Mood.Complete;
            }
        }

        void Download(int x, int y)
        {
            int k = t % TransferFrames, full = Variant == 0 ? 35 : 31;
            int fill = Math.Min(60, k * 60 / full);
            // Enamel inset, scalloped end caps, ten facets and a travelling glint.
            B(54, 18, 69, 13, gold);
            B(56, 20, 65, 9, navy);
            R(58, 21, 60, 1, plum);
            int mid = Variant == 1 ? 0xe58335 : Variant == 2 ? 0x9985ef : 0x37c4b7;
            int hi = Variant == 1 ? 0xffdc72 : Variant == 2 ? 0xf9c2ff : 0xadffe1;
            R(58, 22, fill, 5, mid);
            R(58, 22, fill, 2, hi);
            for (int i = 1; i < 10; i++) R(57 + 6*i, 22, 1, 5, dk);
            if (fill > 0) R(57 + fill, 22, 1, 5, white);
            for (int s = -1; s <= 1; s += 2)
            {
                int a = 88 + s*35;
                D(a, 24, 7, 8, ink);
                D(a, 24, 6, 7, gold);
                D(a, 24, 4, 5, pine);
                D(a, 24, 3, 4, k < full ? mid : light);
                P(a-1, 23, white);
                if (k >= full) Star(a, 24, 3 + Wave(8,1), white);
            }
            if (k >= full) Star(58 + (k-full)*5%60, 21, 2, white);
            if (Variant == 0) Overload(k, x, y);
            else if (Variant == 1) TeaTransfer(k);
            else Hatchling(k);
        }

        static readonly int[] Bindings = { pine, red, 0x65529c, 0xb96537, leaf, 0x47639e, red, 0x59436e };
        void Overload(int k, int x, int y)
        {
            int catchUp = Math.Min(6, Math.Max(0, k-28));
            int sway = k < 14 ? 0 : Wave(10, Math.Min(14, k-12)) * (6-catchUp)/6;
            int left = 68 + 4*catchUp, right = 128 - catchUp/2;
            int ly = 110 - 3*catchUp, ry = 106 - 4*catchUp;
            Sleeve(left, ly, 58, 105);
            Sleeve(right, ry, 93, 103);
            E(108, 115, 20, 2, wood);
            for (int i = 0; i < Bindings.Length; i++)
            {
                int age = k - 4*i, w = 32 - i%3*2;
                if (age < 0) break;
                int a = 108 + (i%2 == 0 ? -1 : 1)*(i%3) + sway*i*i/36;
                int z = 116 - i*8;
                if (age < 2)
                {
                    int r = age == 0 ? 5 : w/2;
                    R(a-r, z-6, 2*r, 2, light);
                    Star(a+r, z-6, 2, white);
                    Star(a-r, z-6, 2, mint);
                    continue;
                }
                if (age == 2) z -= 3;
                int edge = a-w/2, c = Bindings[i];
                Tome(edge, z, w, 8, c);
                int spine = i%2 == 0 ? edge : edge+w-7;
                B(spine, z-8, 8, 8, c);
                R(spine+2, z-7, 1, 6, gold);
                R(spine+5, z-7, 1, 6, gold);
                R(edge+9, z-4, w-18, 1, tan);
                if (i%3 == 1) R(a-2, z-5, 2, 7, red);
                if (age < 6) Star(a+w/2+2, z-5, 5-age, light);
            }
            Paw(left, ly);
            Paw(right, ry);
            if (k >= 18)
            {
                for (int s = -1; s <= 1; s += 2)
                    L(x+6*s,y-7,x+15*s,y-4,dk,2);
                if (k < 35)
                {
                    int a = 109+sway, z = 108-8*Math.Min(7,k/4);
                    L(a+18,z-3,a+21,z-7,light,2);
                    L(a+19,z+1,a+24,z-1,white);
                }
            }
            if (k >= 30)
            {
                int a = x-25, z = y-9+Math.Min(13,k-30);
                F(ink,a,z-9,a-4,z,a+4,z);
                O(a,z,4,5,0x54a7e5);
                F(0x81e8ff,a,z-6,a-3,z+1,a+2,z+1);
                R(a-2,z,2,3,white);
                if (k >= 35 && k < 41) Star(108,47,3,light);
            }
        }

        void Teapot(int x, int y)
        {
            // Ring handle, swept spout and foot in the cup's glazed diamond pattern.
            O(x+14,y-2,9,9,white);
            O(x+15,y-2,5,6,dk,gold);
            F(ink,x-9,y+6,x-19,y+1,x-22,y-7,x-26,y-11,x-18,y-11,x-14,y-5,x-8,y-4);
            F(glaze,x-10,y+4,x-18,y,x-21,y-8,x-23,y-10,x-19,y-10,x-15,y-4,x-8,y-3);
            L(x-19,y-7,x-15,y-2,glazeLight);
            R(x-25,y-11,8,2,gold);
            O(x,y+10,10,2,gold);
            O(x,y,15,11,glaze);
            E(x,y-2,13,7,glazeLight);
            E(x+2,y,11,8,glaze);
            R(x-10,y-5,2,5,white);
            R(x-8,y+6,17,1,gold);
            O(x,y-10,10,3,gold);
            E(x,y-10,8,2,dk);
            D(x,y,6,6,pine);
            D(x,y,5,5,gold);
            D(x,y,3,4,0xfff4cc);
        }

        void TeaLid(int lid, int top)
        {
            O(lid,top,10,3,glaze);
            R(lid-8,top+1,17,1,gold);
            O(lid,top-4,3,3,gold);
        }

        void TeaTransfer(int k)
        {
            int x = 105, y = 104 - Math.Max(0, 5-k);
            if (k < 3)
            {
                Hand(84+k*5, 109-k*5, 57, 106);
                Hand(114+k*3, 109-k*2, 96, 105);
                Star(x, 104, 3+k*3, light);
                return;
            }
            int lift = Math.Min(6, Math.Max(0, Math.Min(k-2, 32-k)));
            int lid = x-5*lift, top = y-12+lift+Math.Min(2,lift);
            Sleeve(lid-4, top-3, 57, 106);
            Sleeve(x+19, y, 96, 105);
            E(x, 115, 18, 2, wood);
            Teapot(x, y);
            int level = Math.Max(0,Math.Min(7,(k-5)*7/26));
            for (int i=0; i<level; i++)
            {
                int d = 2-Math.Min(2,Math.Abs(3-i)/2);
                R(x-d,y+3-i,2*d+1,1,0xde7428);
            }
            if (k >= 7 && k < 30)
            {
                // Droplets merge into an amber ribbon under the right-hand jewel.
                int end = Math.Min(94, 38+(k-7)*8);
                for (int z=34; z<=end; z++)
                {
                    int a = 123-(z-34)*18/60 + (int)Math.Round(Math.Sin((z+k*2)*.22));
                    if ((z+80-4*k)%15 < 4) continue;
                    R(a-2,z,5,1,0x9e4027);
                    R(a-1,z,3,1,0xff952c);
                    P(a-1,z,0xffec88);
                }
                if (end==94)
                {
                    E(x,y-10,7,1,0xffae3c);
                    Star(x+5*Wave(8,1),y-12,2,white);
                }
            }
            if (k < 9) Star(x+12, y-8, 9-k, light);
            TeaLid(lid, top);
            Paw(lid-5,top-4);
            Paw(x+19,y);
            if (k >= 31)
            {
                for (int j=0; j<2; j++)
                    for (int i=0; i<Math.Min(17,(k-28)*3); i++)
                        P(x+5+j*4+(int)Math.Round(2*Math.Sin((k+i)*.52+j)),y-15-i,white);
                if (k>=34) Heart(x+12,71-(k-34)/2,pink);
            }
        }

        void Hatchling(int k)
        {
            int x = 108 + (k>=20 && k<31 ? Wave(5,2) : 0);
            int rise = Math.Min(8,Math.Max(0,k-30));
            Sleeve(x-12,108,58,106);
            Sleeve(x+12,108,97,105);
            O(108,114,17,3,gold);
            if (k < 31)
            {
                for (int i=0;i<4;i++)
                {
                    int age=k-i*6;
                    if (age<0 || age>10) continue;
                    int a=108+(i%2==0 ? 1 : -1)*(10-age)*2, z=36+age*5;
                    L(a,z,a+(a-108)/4,z-6,light);
                    Star(a,z,3,0xffcf52);
                }
                O(x,100,12,15,0x63469a);
                E(x,98,10,12,0x9980d9);
                E(x+2,101,9,11,0x7353b2);
                R(x-7,93,2,6,0xffdeff);
                D(x,100,6,8,navy);
                Star(x,100,4,k<10 ? shine : light);
                if (k>=22)
                {
                    L(x-6,87,x,91,ink,2);
                    L(x,91,x-3,94,ink,2);
                    if (k>=26) L(x-3,94,x+8,100,light,2);
                }
            }
            else
            {
                int y=101-rise*3+Wave(8,2);
                for (int s=-1;s<=1;s+=2)
                {
                    int a=x+19*s, z=y-2+Wave(6,6);
                    F(ink,x+5*s,y+7,x+11*s,z,a,z-3,a-s,z+9,x+13*s,z+7,x+10*s,y+12);
                    F(0x58b8b7,x+6*s,y+7,x+12*s,z+1,a-s,z-1,a-2*s,z+6,x+13*s,z+5,x+10*s,y+10);
                    L(x+8*s,y+6,x+13*s,z+3,0xb0ffde);
                    F(ink,x+3*s,y-5,x+9*s,y-13,x+8*s,y);
                    F(gold,x+4*s,y-5,x+8*s,y-10,x+7*s,y-2);
                }
                O(x,y+9,7,9,0x42b6a7);
                E(x,y+11,4,5,light);
                O(x,y,10,8,0x73dfb5);
                E(x,y+3,7,4,0xffefa9);
                for (int s=-1;s<=1;s+=2)
                {
                    O(x+5*s,y-1,2,3,ink);
                    P(x+5*s,y-2,white);
                    P(x+2*s,y+3,dk);
                    O(x+5*s,y+9,3,2,0x73dfb5);
                    Star(x+17*s,54+(k-31)*2,2,light);
                }
                D(x,y-6,2,3,gold);
                R(x-1,y+5,3,1,0x893c4a);
                if (k>=33 && k<39)
                    for (int s=-1;s<=1;s+=2)
                    {
                        int age=k-33;
                        D(x+s*(9+age*2),90-age*4+age*age,2,3,0xb69aef);
                    }
                if(k>38) Heart(x, y-15-(k-38),pink);
            }
            // Broken half-shell stays cupped in both palms.
            F(ink,x-12,102,x-6,107,x-2,103,x+3,108,x+8,103,x+12,105,x+8,113,x,116,x-9,113);
            F(0xb69aef,x-10,105,x-6,109,x-2,105,x+3,110,x+8,105,x+10,106,x+7,112,x,114,x-8,112);
            Paw(x-12,108);
            Paw(x+12,108);
        }
    }
}
