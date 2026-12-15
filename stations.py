"""Two suites of original MIDI arrangements for Moonleaf. Run beside score.py."""
from score import *
# One character per eighth. Each phrase has its own progression in scale degrees.
# 1 is the tonic, A the octave, ~ a held note, . a breath.
keys={
 'lydian':[0,2,4,6,7,9,11],
 'major':[0,2,4,5,7,9,11],
 'minor':[0,2,3,5,7,8,10],
 'dorian':[0,2,3,5,7,9,10],
 'mix':[0,2,4,5,7,9,10]}
songs=[
('Skybound','01 - Windmill Passport',62,'major',132,8,[73,60,46,43,48,11],'gallop',
'1451 14516345 64513251 24653451 14516351 4511',
"""5~36A~~B C~A6~5~4 2~57B~A7 A~5~3~~5
6~3~A~76 5~7~3~5~ 64~2~346 5~~~.235
A~A~C~BA 6~D~C~A6 B~7~B~DC A~~~5~3~
7~~5~432 4~6~B~A6 5~2~7~5~ 1~~~~.35
4~26~B~A 6~46D~~~ C~A~6~35 7~~~5~32
3~5~7~B~ A~6~D~CA B~~~7~25 A~~~~~~~"""),
('Skybound','02 - Brasswing Express',57,'dorian',144,8,[30,81,48,34,60,10],'rush',
'1714 17451371 63147511 27346151 17451371 4711',
"""1~5~.135 4~27~452 6~4~1~46 5~7~B~75
1~.35~A7 C~A~75~3 4~2~7~52 1~~~.135
6~AC~BA6 7~35C~B7 A~5~3~1~ 4~~~6~54
2~4~7~A7 B~75~235 A~.5A~.5 A~~~7532
2~4~6~B~ 7~24B~A7 3~57C~BA 6~4~21~4
6~AC~6~5 3~A~.753 2~57BA75 A~~~~~~~"""),
('Skybound','03 - Mothlight Ruins',62,'minor',95,6,[72,11,46,42,48,8],'ruins',
'1617 16453711 64372651 46257131 16453711 6711',
"""5~~31~ 6~5~31 4~~6A6 5~~~.2
3~57C~ B~~7~5 3~1~5~ A~~~~.
6~~A~C D~6~43 5~3~C~ B~~~75
4~~2~4 6~A~65 2~~7~5 1~~~~.
4~1~46 A~6~5~ 2~4~B~ 7~~54~
2~4~7~ A~~531 3~~5~7 A~~~~~"""),
('Skybound','04 - The Clockwork Orchard',60,'mix',146,10,[68,40,45,32,48,10],'odd',
'1415 14157451 36451741 26431751 14157451 4711',
"""1~35~A~53~ 4~16~4~21~ 3~51~3~56~ 7~25~7~B~~
7~24~7~54~ 6~41~4~65~ 2~57~B~A7~ A~~~~.53~1
3~~57~C~B7 6~~35~6~A6 4~~68~D~C6 5~~27~B~~5
A~53~1~35~ 7~42~7~A7~ 6~41~6~54~ 3~~~~.12~3
4~26~4~6B~ A~63~6~AC~ D~A6~4~21~ 3~~~5~7~~5
1~35~A~35~ 2~47~B~42~ 5~7B~7~52~ A~~~~~~~~~""".replace('68','6A')),
('Neon Harbor','01 - Starboard Arcade',60,'dorian',126,8,[81,5,80,38,50,13],'pulse',
'1471 14713651 67412351 31746521 14713651 4711',
""".35~A~5~ .46~A~64 7~2~.47~ 5~~3.121
.35~7~C~ .6A~C~A6 .57~B~75 A~~~.135
6~3~.6A~ 7~4~.7B~ D~~C.A64 5~~~.351
.24~6~42 .35~C~75 7~5B~7~5 A~~~.531
3~~5C~B7 A~5~3~1~ 7~.2~474 6~.1~646
A~C~.A65 7~~B7~52 4~2B~4~2 1~~~~~~~"""),
('Neon Harbor','02 - Blue Hour Tram',58,'major',104,8,[5,66,24,33,49,11],'tram',
'4265 14362511 32654731 64312551 14362511 2511',
"""3~~.5~3~ .46~A~~6 7~.5~32~ 3~6~.A65
4~2~6~~4 .57~B~5~ .A5~3~5~ 3~~~.235
7~~5C~B7 6~~4B~A6 A~~63~1~ 2~~~.5~7
6~4~.A64 7~2~.B75 3~5~7~~5 1~~~.123
3~6~A~C~ D~~A~654 5~7~B~C~ A~~~.5~3
2~4~6~A~ B~7~.54~ 2~.57~B7 A~~~~~~~"""),
('Neon Harbor','03 - Glass Elevator',64,'minor',137,8,[80,30,5,38,48,12],'breaks',
'1716 16753171 37416511 46731251 16753171 6511',
"""5~.35~1~ 6~.36~A~ B~~72~47 5~2~.5~7
C~75~37~ A~53~15~ 7~42~72~ 1~~~.123
3~.57~C7 4~.27~B7 6~.14~A6 5~~3.135
A~6~3~6~ B~7~5~2~ A~.3~5~3 1~~~.135
4~6~A~D~ C~~A6~53 7~B~D~B~ C~~~.7~5
A~5~3~1~ 4~6~B~A6 7~.5~2~7 A~~~~~~~"""),
('Neon Harbor','04 - Last Ferry Home',61,'lydian',92,8,[11,73,5,36,48,8],'drift',
'1241 12513621 43712561 62351421 12513621 2511',
"""3~~~5~6~ B~~A6~4~ 7~~~5~2~ 3~~~.123
5~~7C~~5 6~~A6~3~ 4~6~B~A6 5~~~~~.3
4~~6A~~6 5~~37~C~ B~7~4~2~ 3~~~.5~6
4~2~B~~6 5~B~7~~5 A~6~3~1~ 5~~~~~.3
6~~35~A~ B~A~6~4~ 3~5~7~C~ B~~~.57~
A~~5~3~1 A~6~4~~3 2~4~6~~B A~~~~~~~""")]
def arrange(num,station,name,root,key,bpm,width,patch,style,harmony,melody):
    scale=keys[key]; rng=random.Random(2700+num)
    chords=list(map(int,harmony.replace(' ','')))
    lines=melody.split()
    assert len(chords)==40 and len(lines)==24
    for s in lines: assert len(s)==width,(name,s)
    def note(d):
        a,b=divmod(d-1,7)
        return root+12*a+scale[b]
    voices=[[] for _ in range(7)]
    def when(t):
        swing=.15 if style=='tram' else .045 if style in ('gallop','breaks') else 0
        return round(tick*(t+(swing if int(t)%2 else 0)))
    def hit(c,t,d,l,v):
        i=6 if c==9 else c
        n=note(d) if c!=9 else d
        start=when(t)
        voices[i].append((start,bytes((144+c,n,v+rng.randint(-2,2)))))
        voices[i].append((start+round(l*tick),bytes((128+c,n,0))))
    def stack(c,t,pitches,l,v):
        for i,d in enumerate(pitches):hit(c,t+i*.032,d,l,v-i)
    def drum(t,n,v):hit(9,t,n,.21,v)
    neon=station=='Neon Harbor'
    for n,ch in enumerate(chords):
        t=n*width
        mode='intro' if n<4 else 'theme' if n<12 else 'reply' if n<20 else 'bridge' if n<28 else 'return' if n<36 else 'outro'
        intro=mode=='intro';bridge=mode=='bridge';outro=mode=='outro'
        bass=ch-14 if note(ch-14)>=34 else ch-7
        triad=sorted((p-7 if p>=6 else p) for p in (ch,ch+2,ch+4))
        seventh=ch+6
        while seventh>6:seventh-=7
        pad=triad+([seventh] if neon else [])
        if n==39:
            hit(3,t,bass,width-.4,67)
            stack(4,t,triad,width-.5,50)
            stack(2,t,triad,width-.8,45)
            hit(0,t,8,width-.8,78)
            hit(5,t+1,12,width-1.5,46)
            continue
        if (intro or n%4==0 or bridge or mode=='return') and style!='odd':
            stack(4,t,pad,width-.28,35 if not bridge else 42)
        if style=='gallop':
            for i in range(8):
                hit(2,t+i,ch+[-7,-3,0,2,4,2,0,-3][i],1.2,51 if i%2==0 else 43)
            for i,d in [(0,0),(3,4),(4,7),(6,4)]:hit(3,t+i,bass+d,.78 if i else 2.1,66)
            if not intro:
                for j in [0,3,4]:drum(t+j,36,59)
                for j in [2,6]:drum(t+j,38,51)
        if style=='ruins':
            hit(3,t,bass,5.75,61)
            for i,d in enumerate([-7,-3,0,2,4,2]):hit(2,t+i,ch+d,1.66,47 if i%3 else 55)
            if n%4==3:drum(t+3,81,33)
            if n>=12 and not bridge:
                for i in (0,3):drum(t+i,36,43)
        if style=='odd':
            for i in (0,3,5,8):
                hit(3,t+i,bass+(4 if i in (3,8) else 0),1.39,69)
                drum(t+i,36 if i in (0,5) else 37,56)
                stack(2,t+i+1,triad,.74,51)
            if n%2==0:stack(4,t,triad,8.7,39)
            for i in range(10):drum(t+i,42,32 if i in (0,3,5,8) else 22)
        if style=='rush':
            for i in range(8):
                hit(3,t+i,bass+[0,0,7,0,0,4,7,4][i],.71,73 if i%2==0 else 64)
                drum(t+i,42,35 if i%2 else 26)
            for j in [0,3,4,5.5]:drum(t+j,36,77)
            for j in [2,6]:drum(t+j,38,72)
            for j in (0,3,6):stack(2,t+j,triad,1.4,58)
            if n%4==3:
                for j in (6.5,7,7.5):drum(t+j,38,52)
        if neon:
            if style in ('pulse','breaks'):
                for j in ([0,2,4,6] if style=='pulse' else [0,1.5,3.5,4,7]):drum(t+j,36,87)
                for j in (2,6):drum(t+j,38,74)
                for j in range(8):
                    drum(t+j,42,44 if j%2 else 28)
                    if j%2:drum(t+j+.5,42,27)
                if style=='pulse':
                    for j in range(16):
                        hit(2,t+j*.5,ch+[-7,-3,0,2,4,2,0,-3][j%8],.39,41 if j%2 else 45)
                else:
                    for j in (0,1.5,3,5,6.5):stack(2,t+j,pad,.77,45)
                for i,p in [(0,0),(1,7),(2.5,0),(3,4),(4,0),(5,7),(6.5,4),(7,7)]:
                    if not bridge or i in (0,3,4,7):hit(3,t+i,bass+p,.44 if i%1 else .84,73)
            elif style=='tram':
                for j in [0,3,4,7]:drum(t+j,36,63)
                for j in [2,6]:drum(t+j,37,60)
                for j in range(8):drum(t+j,42,32)
                for j in [0,2.5,5,7]:stack(2,t+j,pad,.75,47)
                for j,d in [(0,0),(2,4),(3,6),(4,7),(6,4)]:hit(3,t+j,bass+d,1.65 if j%4==0 else .72,71)
            else:
                for j,d in enumerate([-7,-3,0,2,6,4,2,0]):hit(2,t+j,ch+d,1.68,42)
                for j,d in [(0,0),(4,7)]:hit(3,t+j,bass+d,3.3,61)
                if n>=4:
                    drum(t,36,60);drum(t+4,38,47)
                    for j in (1,3,5,7):drum(t+j,42,31)
        if intro or outro:
            for j,d in enumerate([0,4,2,0] if intro else [4,2,0,-3]):
                hit(5,t+j*width/4,ch+d,1.4,56 if intro else 49)
            if n in (3,37,38):
                for j,d in enumerate([ch,ch+2,ch+4]):hit(1,t+width-3+j,d,.81,69)
            continue
        line=lines[(n-4)%24]
        part=1 if mode=='reply' or (bridge and n%4>1) else 0
        for j,s in enumerate(line):
            if s in '~.':continue
            d='1234567ABCDE'.index(s)+1; z=j+1
            while z<len(line) and line[z]=='~':z+=1
            dur=z-j
            hit(part,t+j,d,dur*(.94 if dur>1 else .81),85 if j==0 else 80)
            if mode=='return' and dur>1:
                hit(1,t+j+.05,d-2,dur*.79,50)
            if bridge and dur>=2:hit(5,t+j+.31,d+7,.68,36)
        if n%4==3 and mode!='bridge':
            for j,d in enumerate((ch+4,ch+2,ch)):hit(5,t+width-3+j,d,.82,46)
    total=when(40*width); tempo=round(60000000/bpm)
    conductor=[(0,meta(3,name.encode())),(0,meta(88,bytes((width//2,2,24,8)))),(0,meta(81,tempo.to_bytes(3,'big')))]
    for j,ratio in [(20,1.033),(28,1),(38,1.08),(39,1.21)]:
        conductor.append((when(j*width),meta(81,round(tempo*ratio).to_bytes(3,'big'))))
    tracks=[pack(conductor,total)]
    for i,events in enumerate(voices):
        c=i if i!=6 else 9
        pre=[(0,meta(3,['Theme','Countermelody','Rhythm','Bass','Pad','Glimmer','Kit'][i].encode())),(0,bytes((176+c,10,[58,75,39,64,81,91,64][i])))]
        if i!=6:pre.append((0,bytes((192+c,patch[i]))))
        tracks.append(pack(pre+events,total))
    path=out/station
    path.mkdir(exist_ok=True)
    (path/(name+'.mid')).write_bytes(b'MThd'+struct.pack('>IHHH',6,1,len(tracks),tick*2)+b''.join(tracks))
if __name__=='__main__':
    for i,p in enumerate(songs):arrange(i,*p)
    import circuit
    circuit.generate()

