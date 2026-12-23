namespace Moonleaf
{
    public partial class Library
    {
        void Computer(Mood m)
        {
            int q = t % 24;
            // Four staggered rows, with a long space bar on the far edge.
            B(61,105,44,15,pine);
            R(62,118,42,1,oak);
            for (int row=0; row<4; row++)
            {
                int ky=106+3*row;
                for(int col=0; col<10; col++)
                {
                    if(row==0 && col>=2 && col<=7) continue;
                    int kx=63+4*col+(row%2);
                    R(kx,ky,3,2,col==0 && row==3 ? pink : col==9 ? mint : paper);
                    R(kx,ky+1,3,1,col==9 ? pine : tan);
                }
            }
            R(72,106,21,2,gold);
            int mx=111+(m==Mood.Pointer?Wave(24,2):0);
            O(mx,113,5,6,pine);
            O(mx,112,4,5,paper);
            R(mx,113,1,4,oak);
            R(mx-1,113,2,2,pink);
            int lx=74+Wave(14,5), rx=92+Wave(12,5);
            if(m==Mood.Typing || m==Mood.Compressing)
            {
                R(lx,115,3,2,q%6<3?mint:gold);
                R(rx,112,3,2,q%6<3?gold:mint);
            }
            int tap = m == Mood.Compressing ? (q%2 == 0 ? 3 : -2) : 0;
            Hand(lx,107+tap+(m==Mood.Typing?Wave(6,2):0),63,103);
            if(m==Mood.Pointer) Hand(mx,109+Wave(12,1),109,102);
            else Hand(rx,106-tap+(m==Mood.Typing?Wave(5,2):0),110,103);

            // The glass faces the librarian. We see the side bevel, vents and brass moon.
            B(129,106,7,13,oak);
            B(121,117,23,4,honey);
            for(int i=0;i<6;i++)
            {
                R(119,80+i,2+i,1,ink);
                R(144-i,80+i,2+i,1,ink);
                if(i>1) { R(120,80+i,i-1,1,pink); R(145-i,80+i,i-1,1,pink); }
            }
            B(116,85,33,27,honey);
            R(117,86,2,25,mint);
            B(119,86,30,26,oak);
            B(121,87,27,22,pine);
            R(122,88,25,1,mint);
            for(int i=0;i<5;i++) R(124+i*2,104,1,3,ink);
            // A rounded gold crescent with a small glint between its tips.
            E(133, 96, 6, 6, 0xe99a37);
            E(133, 95, 6, 6, 0xffdb58);
            E(136, 93, 5, 5, pine);
            R(134, 88, 5, 1, mint);
            L(128, 94, 130, 91, 0xfff4a4);
            R(130, 99, 4, 1, 0xffed84);
            Star(138, 94, q < 12 ? 2 : 1, 0xffffc9);
            P(125, 91, mint);
            P(143, 100, light);
            R(142,105,3,1,q<12?mint:gold);
            L(137,111,143,116,ink);
            L(143,116,151,116,ink);
            // A small floating thought bubble keeps the action visible from behind.
            int y=65+Wave(24,1);
            B(121,y,24,14,ink,honey);
            R(127,y+14,3,2,gold);
            R(125,y+17,2,1,gold);
            if(m==Mood.Pointer)
            {
                int px=131+Wave(24,4);
                if(q<5) D(px,y+4,q+1,q+1,pink);
                for(int i=0;i<7;i++) R(px,y+3+i,1+i/2,1,paper);
                L(px+2,y+7,px+5,y+10,paper);
            }
            else if(m==Mood.Typing)
            {
                for(int i=0;i<=q/2;i++) R(125+i%6*3,y+4+i/6*4,2,2,i==q/2?gold:mint);
            }
            else if(m==Mood.Compressing)
            {
                int inset = q/4;
                for (int i=0;i<3;i++)
                    R(124+inset,y+3+i*3,18-2*inset,2,i==1?gold:mint);
            }
            else if(m==Mood.Processing)
            {
                for(int i=0;i<3;i++) D(126+i*7,y+7+(q/4%3==i?-2:1),2,2,i==1?gold:mint);
            }
            else
            {
                B(125,y+2,16,10,paper);
                L(126,y+3,133,y+8,oak);
                L(139,y+3,133,y+8,oak);
                D(133,y+8,2,2,red);
                R(133,y+7,1,3,gold);
            }
        }
    }
}
