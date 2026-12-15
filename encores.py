"""Two new radio finales. Only create missing files, never alter the curated library."""
import struct
from pathlib import Path
from score import meta, pack

def arrange(circuit):
    if circuit:
        folder,title,bpm,beats='Astral Circuit','Perihelion Hop',124,8
        root,scale,patch=60,[0,2,3,5,7,9,10],[82,62,4,39,50,11]
        # C Dorian, call-and-response in clipped sixteenths.
        progression='1415 14167425 36371451 67142575 14167425 4711'
        a='''1.35_63. 4_6.A.64 3.57_A75 6__3.235
             7.2_4.27 6.4_A_BA 6_42.4_6 5___7_53'''.split()
        b='''3__5.7AB C_A6_3.6 5.37_BA7 4_2.7_45
             3_1.35A_ 6_A_C_BA 7_57B_75 A___.531'''.split()
        bridge='''6__A6_35 7___4_27 5_31.3_5 4_6.A_C_
                  B_64_2.4 5_B_7_5. 4_27.4_7 5___.753'''.split()
        coda=['4_6.A_C_','7__42.75','1.35_A_C','A_______']
    else:
        folder,title,bpm,beats='Blue Harbor','Sea Glass at Dawn',86,6
        root,scale,patch=62,[0,2,4,5,7,9,11],[5,80,4,38,49,10]
        # A swaying six-eight. The second statement moves from keys to a square lead.
        progression='4151 41563625 41563511 63254125 41563625 4511'
        a='''6__5_3 5_3_12 2_57_5 3___5.
             7_53_2 3_61_3 4__6_4 2___35'''.split()
        b='''A__6_4 5_3_5A 7_57_B A___65
             3_57_5 2___75 3_2_1_ 1___35'''.split()
        bridge='''6_3_6A B_75_3 4__2_6 5___7.
                  A_64_A C_A_53 4_6A_B 7___52'''.split()
        coda=['6__A_6','5_27_5','3_5_2_','1_____']
    melody=[None]*4+a+b+bridge+a+coda
    chords=[int(i)-1 for i in progression.replace(' ','')]
    assert len(chords)==len(melody)==40
    tracks=[[] for _ in range(7)]
    def note(d):
        return root+scale[d%7]+12*(d//7)
    def hit(ch,t,key,duration,vel):
        channel=9 if ch==6 else ch
        start=round(t*240)
        end=round((t+duration)*240)
        tracks[ch].extend([(start,bytes([144+channel,key,vel])),(end,bytes([128+channel,key,0]))])
    for bar,(degree,phrase) in enumerate(zip(chords,melody)):
        t=beats*bar
        passing=20<=bar<28
        bass=note(degree)-24
        chord=[48+(note(degree+n)-48)%12 for n in (2,4,6)]
        if bar==39:
            chord=[54,57,64] if not circuit else [51,55,62]
        for j,k in enumerate(chord):
            if not circuit or passing or bar%2==0 or bar==39:
                hit(4,t+.07*j,k,beats-.24,38 if not passing else 50)
        if bar==39:
            hit(3,t,bass,beats-1,73)
            hit(5,t+.25,root+24,beats-1,52)
        elif circuit:
            for pos,step,length in [(0,0,1.2),(1.55,7,.36),(3,4,.72),(4.55,0,.75),(6,7,.36),(7.55,4,.33)]:
                if not passing or pos in (0,3,6): hit(3,t+pos,note(degree+step)-24,length,88 if pos==0 else 71)
            for pos in ([1.55,4.55] if passing else [1.55,3.55,5,6.55]):
                for k in chord: hit(2,t+pos,k,.36,53)
            for pos in range(8):
                hit(6,t+pos,42,.32,36 if pos%2==0 else 51)
                if pos in (0,3,5): hit(6,t+pos,36,.42,82)
                if pos in (2,6): hit(6,t+pos,38,.38,66)
            if bar%4==3:
                for j in range(3): hit(6,t+6.5+j*.5,41+j*2,.31,48+j*7)
        else:
            hit(3,t,bass,2.7,76)
            hit(3,t+3,bass+7,2.5,58)
            for j,step in enumerate([0,4,8,2,6,4]):
                hit(2,t+j,note(degree+step)-12,1.36,49 if j%3 else 58)
            if 4<=bar<36 and not passing:
                hit(6,t,36,.6,54)
                hit(6,t+3,38,.4,42)
                for j in (2,5): hit(6,t+j,42,.5,31)
        if phrase is None:
            for j,step in enumerate([4,8,6]):
                hit(5,t+j*(beats/3),note(degree+step),1.55,53-j*7)
            continue
        assert len(phrase)==beats
        for j,tone in enumerate(phrase):
            if tone in '_.': continue
            deg='1234567ABCDE'.index(tone)
            dur=1
            while j+dur<beats and phrase[j+dur]=='_': dur+=1
            lead=1 if (12<=bar<20 or passing and circuit) else 0
            start=t+j+(.1 if circuit and j%2 else 0)
            hit(lead,start,note(deg),dur*(.78 if circuit else .93),77 if j%3 else 84)
            if 28<=bar<36 and dur>=2:
                hit(1-lead,start+.045,note(deg-2),dur*.75,43)
            if dur>=3 and bar!=39:
                hit(5,start+.7,note(deg+7),1.25,41)
                hit(5,start+1.6,note(deg+4),1.03,35)
    total=40*240*beats
    tempo=round(60000000/bpm)
    conductor=[(0,meta(3,title.encode())),(0,meta(88,bytes([4,2,24,8] if circuit else [6,3,36,8]))),
               (0,meta(81,tempo.to_bytes(3,'big'))),(total-beats*480,meta(81,round(tempo*1.08).to_bytes(3,'big')))]
    chunks=[pack(conductor,total)]
    for i,events in enumerate(tracks):
        channel=9 if i==6 else i
        setup=[(0,bytes([176+channel,10,[58,75,40,64,83,94,64][i]]))]
        if i!=6: setup.append((0,bytes([192+i,patch[i]])))
        chunks.append(pack(setup+events,total))
    path=Path(__file__).parent/'Radio'/folder/('05 - '+title+'.mid')
    if not path.exists():
        with path.open('xb') as f:
            f.write(b'MThd'+struct.pack('>IHHH',6,1,len(chunks),480)+b''.join(chunks))
        print('Created',path.name)

if __name__=='__main__':
    arrange(False)
    arrange(True)
