using System;

namespace Moonleaf
{
    public partial class Library
    {
        void Studio(int x, int y)
        {
            int tick = t % 48;
            if (Variant == 0)
            {
                // Work down the canvas in alternating brush strokes.
                int pass = tick / 6, d = Math.Min(5, tick % 6) * 5;
                int tip = 111 + ((pass & 1) == 0 ? d : 25 - d);
                B(121, 61, 6, 52, oak);
                for (int s = -1; s <= 1; s += 2)
                {
                    L(122, 79, 122 + 12*s, 112, ink, 4);
                    L(123, 79, 123 + 12*s, 112, honey, 2);
                }
                B(106, 68, 35, 35, tan);
                R(108, 70, 31, 31, paper);
                B(104, 101, 39, 4, honey);
                B(118, 65, 12, 5, wood);
                R(120, 66, 8, 1, gold);
                int[] bands = { 0x675498, 0xb273ad, 0xff9984, 0xffcc81, 0x51baba, 0x327699 };
                for (int j = 0; j < 27; j++)
                for (int i = 0; i < 27; i++)
                {
                    if (j / 5 > pass || (j / 5 == pass && ((pass & 1) == 0 ? i : 26-i) > d + 1)) continue;
                    int c = bands[Math.Min(5, j*6/27)];
                    if ((i-16)*(i-16)+(j-12)*(j-12) <= 25) c = 0xfff3ae;
                    if (j >= 18) c = Math.Abs(i-16) <= (j%3)+1 && j%2 == 0 ? light : j < 22 ? 0x428fa8 : 0x336588;
                    if (j >= Math.Min(11+i*8/9, 14+(26-i)*4/5)) c = j < 17 ? 0x544678 : 0x253854;
                    P(110+i,72+j,c);
                }
                if (pass >= 6) Star(135,72,2 + tick%3,white);
                O(73,107,13,8,tan);
                E(73,106,12,6,paper);
                E(69,103,3,2,red);
                E(76,103,2,2,gold);
                E(81,107,2,2,leaf);
                E(74,110,3,1,sky);
                Hand(62,109,58,105);
                int ty = pass < 6 ? 74 + pass*5 : 93 - (tick-36)*2;
                if (pass >= 6) tip = 109 + Wave(12,3);
                int ax = tip-12, ay = ty+12;
                Sleeve(ax,ay,107,106);
                L(ax-5,ay+5,tip,ty,ink,3);
                L(ax-4,ay+6,tip,ty+2,honey);
                L(tip-4,ty+4,tip,ty,light,2);
                E(tip,ty,2,2,bands[Math.Min(5,pass)]);
                Paw(ax,ay);
            }
            else if (Variant == 1)
            {
                Glasses(x,y);
                // A sprite grows on the floating magnified grid above her tablet.
                int oy = 49 + Wave(24,2);
                B(112,oy,35,37,leaf);
                B(114,oy+2,31,31,navy);
                R(117,oy+34,9,1,mint);
                R(137,oy+34,4,1,gold);
                string[] rows = { ".........",".mm......",".mlm..mm.","..ll.mlm.","....ll...","..ggggg..","..rooor..","...ror...","...rrr..." };
                int count = 0, cx = 0, cy = 0;
                for (int j = 8; j >= 0; j--)
                for (int i = 0; i < 9; i++)
                {
                    int a = 116+i*3, b = oy+4+j*3;
                    R(a,b,2,2,0x423b69);
                    char p = rows[j][i];
                    if (p == '.' || count++ > tick*3/4) continue;
                    cx = a; cy = b;
                    R(a,b,3,3,p=='m'?mint:p=='l'?leaf:p=='g'?gold:p=='o'?honey:red);
                }
                if (tick < 34) Star(cx+1,cy+1,2,white);
                else { Star(115,oy,2+tick%3,gold); Star(144,oy+30,2,mint); }
                B(64,100,42,17,ink);
                B(65,101,40,14,pine);
                R(68,103,27,10,sky);
                for (int i = 0; i < 3; i++) R(98,103+i*4,4,2,i==0?pink:i==1?gold:mint);
                Hand(62,108,58,105);
                int px = 82 + Wave(16,9), py = 109+Wave(8,3);
                L(px,py,px+16,py-18,ink,3);
                L(px+1,py,px+17,py-18,mint);
                Hand(px+10,py-10,108,106);
            }
            else
            {
                // Rotate a faceted crystal around its vertical axis. Draw only front faces.
                O(88,114,19,5,wood);
                O(88,112,19,4,gold);
                E(88,111,16,3,pine);
                E(88,111,11,2,mint);
                int z = 99 + Wave(24,2);
                int[] colors = {0x278798,0x46cdd0,0x99ffdb,0xf5ffee,0x84d3ee,0x7a89da};
                for (int i = 0; i < 6; i++)
                {
                    double a = Math.PI*(i/3.0 + tick/24.0);
                    double b = a + Math.PI/3;
                    int left = 88+(int)Math.Round(Math.Cos(a)*12), right = 88+(int)Math.Round(Math.Cos(b)*12);
                    if (right <= left) continue;
                    int yl = z-(int)Math.Round(3*Math.Sin(a)), yr = z-(int)Math.Round(3*Math.Sin(b));
                    F(colors[i],88,z-13,left,yl,right,yr);
                    F(colors[(i+4)%6],88,z+12,left,yl,right,yr);
                    L(88,z-13,left,yl,white);
                    L(left,yl,right,yr,mint);
                    L(left,yl,88,z+12,leaf);
                    L(88,z-13,right,yr,light);
                }
                for (int s = -1; s <= 1; s += 2)
                {
                    int a = 88+s*(22+Wave(16,3)), b = 101+s*Wave(24,6);
                    Hand(a,b,88+s*24,107);
                    Star(88+s*15,b-10,1+(tick+(s+1)*2)%4,s<0?mint:light);
                }
            }
        }
    }
}
