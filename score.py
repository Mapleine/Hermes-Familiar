"""Four original miniature RPG scores for Moonleaf Radio. Standard MIDI type 1."""
import struct, pathlib, random
from itertools import chain
out=pathlib.Path(__file__).parent/'legacy-exports'
out.mkdir(exist_ok=True)
tick=240 # ticks per eighth
def var(n):
    a=[n&127]
    while n>127:
        n>>=7;a.insert(0,128|(n&127))
    return bytes(a)
def meta(k,b): return bytes((255,k))+var(len(b))+b
def pack(events,end):
    t=0; b=bytearray()
    for time,data in sorted(events,key=lambda p:p[0]):
        b+=var(time-t)+data;t=time
    b+=var(max(0,end-t))+meta(47,b'')
    return b'MTrk'+struct.pack('>I',len(b))+b

# Scale steps. A through E denote degrees 8 to 12, a dot is a rest.
pieces=[
('01 - Apricot Post',62,118,8,[71,11,45,32,48,46],
'1 5 6 3 4 1 2 5 1 5 6 3 4 2 5 1 6 3 4 1 2 6 4 5 1 3 6 1 4 2 5 1',
'''3-5-6-5- 2--3-21- 3-6-A-76 5--32---
4-6-5-43 1-35A--- 6--54-32 5----.12
3-5-6-5- 2--3-25- 6-A-B-A6 5-3-2-3-
4-65A-64 2-46B-A6 5-7B7-52 1----.56
A---6-AB C-B-7-5- 6-45A-65 3---5-32
4--56-4- 3--56--. 4-6-A-C- B---7-5-
C--BA-5- 7-5-3-5- 6--5A-76 5-3-A---
D-C-A-65 4--32-46 5-7-B-7- A-------'''),
('02 - Waltz of the Paper Birds',63,102,6,[10,73,46,42,48,8],
'1 3 4 5 6 2 5 1 1 3 4 5 6 2 5 1 4 5 3 6 2 5 1 1 4 5 3 6 2 5 1 1',
'''5---32 3-5-7- 6---54 2---12
3-6-A- B--A64 5-2-7- 5---.3
5---32 3-5-7- 6-A-DC B---A7
A---65 4-2-46 7--B75 A----.
6---A6 7-B-D- C---B7 A---65
4-6-B- 7---54 3-5-A- C---AB
D-C-A6 7-5-7- 5--32- 3---65
4--246 5-7-B7 A----- .-----'''),
('03 - Calico Cafe',65,108,8,[24,68,4,33,48,11],
'1 6 2 5 3 6 2 5 1 6 2 5 3 6 2 1 4 4 3 6 2 5 1 5 1 6 2 5 3 6 5 1',
''' .35-6-53 .13-6--- .24-6-54 .2-57--.
.35-7-53 6--53-1- 2-4-6--4 5---.12-
.35-6-53 .13-A--- .24-6-B6 .5-7B--.
7-5-3--5 6-AC-A65 4-6-2-4- 3----.5-
6--A-65- 4-.4-65- 7--B-75- 3-.3-65-
4--6-B-A 7--2-5-- 3-5-A-35 2----12-
.35-6-53 .13-6-5- .24-6-54 .2-57-5-
.35-7-53 6-A-C-A6 5-2-7--5 A-------'''),
('04 - Lanterns on the Lake',60,69,6,[8,72,46,43,48,9],
'6 4 1 5 6 4 2 5 1 3 4 5 6 2 5 1 4 5 3 6 4 5 1 1 6 4 1 5 4 5 1 1',
'''3--5-6 A----6 5---32 2----.
3--5-6 A--C-A 6--4-2 5----.
5--A-B C----7 6--A65 2----.
3--6-A B--A-6 5--7-2 1----.
4--6-A B--A-7 5--3-5 6---.5
4--6-C B--7-5 A----- .---56
A--6-3 4--6-4 5---32 2---.3
4--6-A B--7-5 A----- .-----''')]
steps=[0,2,4,5,7,9,11]
def compose(idx,name,root,bpm,bar,programs,progression,score):
    rng=random.Random(314+idx)
    def note(d):return root+12*((d-1)//7)+steps[(d-1)%7]
    def tm(t):
        # A slight lilt in the cafe.
        return round((t+(.11 if idx==2 and t%2==1 else 0))*tick)
    parts=[[] for _ in range(7)]
    def play(ch,t,d,length,vel):
        p=6 if ch==9 else ch
        key=d if ch==9 else note(d)
        assert 0<=key<=127
        start=tm(t)
        parts[p].append((start,bytes((144+ch,key,vel+rng.randint(-2,2)))))
        parts[p].append((start+max(1,round(length*tick)),bytes((128+ch,key,0))))
    lines=score.split(); chords=list(map(int,progression.split()))
    assert len(lines)==len(chords)==32 and all(len(l)==bar for l in lines),[l for l in lines if len(l)!=bar]
    order=list(range(32))
    if idx==1: order=list(range(16))+list(range(16,32))+list(range(8,16))
    for n,j in enumerate(order):
        ch=chords[j];t=n*bar;line=lines[j]
        last=n==len(order)-1
        cadence=last or (j in [30,31] and idx in [1,3])
        # Voice leading folds the upper harmony into one octave.
        triad=sorted([d-7 if d>=6 else d for d in (ch,ch+2,ch+4)])
        bass=ch-14-(7 if ch>=5 else 0)
        # Bass stays close to the low C.
        if note(bass)<34:bass+=7
        if cadence:
            play(3,t,bass,bar*.91,54)
        elif idx==0:
            play(3,t,bass,2.65,74);play(3,t+4,bass+4,2.15,61)
            if n%4==3: play(3,t+7,bass+7,.72,57)
        elif idx==1:
            play(3,t,bass,3.9,64)
        elif idx==2:
            for at,p,d in [(0,bass,2.3),(3,bass+4,.73),(4,bass+7,2.35),(7,bass+4,.78)]:
                play(3,t+at,p,d,65)
        else:play(3,t,bass,5.7,49)
        # Accompaniment, pads and a secondary countermelody.
        if idx in (0,1,2) and not cadence:
            pulse=[2,6] if idx==0 else [2,4] if idx==1 else [0,3,5.5]
            for beat in pulse:
                for i,p in enumerate(triad):
                    play(2,t+beat+.035*i,p,1.32 if idx==1 else .99,47 if i<2 else 53)
        if idx==3 or (j>=16 and idx==1) or cadence:
            arp=[ch-7,ch-3,ch,ch+2,ch+4,ch+2]
            for i,p in enumerate(arp):
                play(2,t+i,p,1.65,44-i*2)
        if j>=8 or idx==3:
            for p in triad:play(4,t+.04,p,bar-.21,31 if idx==2 else 38)
        if (n%4 in [1,3] and not last and j!=31):
            for i,p in enumerate([ch+4,ch+2,ch]):
                play(5,t+bar-3+i,p,.82,39-i*3)
        if j>=16 and j<24:
            play(0,t,triad[2],bar*.71,48)
        for i,s in enumerate(line):
            if s in ('.','-'):continue
            step='1234567ABCDE'.index(s)+1
            length=1
            while i+length<len(line) and line[i+length]=='-':length+=1
            voice=1 if (16<=j<24 or (idx==1 and n>=32)) else 0
            play(voice,t+i,step+(7 if idx==1 and voice==0 else 0),length*(.83 if length==1 else .94),86 if i==0 else 78)
            if j>=24 and j<31 and length>1:play(5,t+i+.04,step-2,length*.73,43)
        if idx in (0,2) and not last:
            for at in [0,4]:play(9,t+at,36,.45,50)
            for at in [2,6]:play(9,t+at,37 if idx==2 else 38,.52,42)
            for at in range(8):play(9,t+at,42,.24,24 if at%2==0 else 33)
        if idx==1 and n%4==0 and not last:play(9,t,81,.8,34)
    meter=(6,3) if idx==3 else (bar//2,2)
    tempo=round(60000000/bpm)
    conductor=[(0,meta(3,name.encode())),(0,meta(0x58,bytes((*meter,36 if idx==3 else 24,8)))),(0,meta(0x51,tempo.to_bytes(3,'big')))]
    for b,m in [(len(order)-2,1.035),(len(order)-1,1.12)]:
        conductor.append((tm(b*bar),meta(81,round(tempo*m).to_bytes(3,'big'))))
    total=tm(len(order)*bar)
    tracks=[pack(conductor,total)]
    for i,events in enumerate(parts):
        if not events:continue
        channel=i if i!=6 else 9
        pre=[(0,meta(3,['Melody','Answer','Arpeggio','Bass','Strings','Bell echoes','Brushes'][i].encode())),(0,bytes((176+channel,10,[60,76,38,64,84,95,64][i])))]
        if i!=6: pre.append((0,bytes((192+i,programs[i]))))
        tracks.append(pack(pre+events,total))
    (out/(name+'.mid')).write_bytes(b'MThd'+struct.pack('>IHHH',6,1,len(tracks),tick*2)+b''.join(tracks))
if __name__=='__main__':
    for i,piece in enumerate(pieces):
        compose(i,*piece)
