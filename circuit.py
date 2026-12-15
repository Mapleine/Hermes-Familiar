"""Astral Circuit. Four original FM arrangements for the Moonleaf synth."""
from score import meta, pack, out, tick
import struct

# Four-bar prelude, two eight-bar themes, middle eight, harmonized return and coda.
# Pitches are scale degrees. An underscore sustains an eighth note, a dot rests.
pieces = [
    ("01 - Orbital Bazaar", 62, 116, [0,2,3,5,7,9,10], [82,62,4,39,50,11],
     "1415 14174125 67452341 36251475 14174125 4711",
     """.35_6.A7 6_4.2_46 5.35.A_C B_75_3.2
        4.6_A_64 3__1.235 4.6.B_A6 5___.235
        C_BA6_53 7.5_2_47 6__A.C_B A_76.5_3
        2.4_5_62 3_5.7_AB A_64.23_ 1___.35A
        3__5.7_B C_3_2_1. 4__6A_46 5_B_A_75
        A.75.3_1 4_2.6_A_ 7__5.357 B___A_75"""),
    ("02 - Moonstone Relay", 59, 132, [0,2,3,5,7,8,10], [62,80,4,39,48,12],
     "1675 16751345 63174251 46152735 16751345 6711",
     """1.35A_53 6_3.A_C_ 7.47B_74 5_2.75_3
        1_3.5_A_ C_7_5.31 4.6A.B_A 7___5.32
        6_A_C_6A B_75.3_5 A__C.BA5 7_2_4.57
        6_4.A_B_ 2_46B_42 5.75.2_3 1___.13A
        A_64A.64 6.CA.31_ 5_31.5_A 7__5.257
        B_64.2_4 7__B.D_B C__A7_53 5___.531"""),
    ("03 - Cloudsea Customs", 60, 102, [0,2,4,6,7,9,11], [5,82,4,39,49,10],
     "1251 12513621 62154731 32651251 12513621 2511",
     """3__.5_6A B_6.4_2_ 5_7_B.75 3__2.12_
        5.C_B_75 6__A.36_ 4_B_A.64 3___.235
        A_6.3_AC B___6_42 3.57A_53 2__5.7_B
        4_A_B_A4 7_5.2_47 3.C_75_2 1____.35
        3_57C_53 2__4.6_B A.6_3_16 7___5_23
        1_35.6_A 4_26B_A6 5__7.B_7 A____.53"""),
    ("04 - Last Lift to Lyra", 57, 94, [0,2,3,5,7,9,10], [80,4,30,39,50,11],
     "1741 17413651 42651741 67452351 17413651 4711",
     """5__3.1_3 4.7_B_74 6__4A_64 3____.15
        7__B.5_3 6_3.1_36 5_72.57_ A___.A75
        6.4_A_6_ B__6.42_ 3_61.3_6 5___2_75
        A__5.3_1 7_4.2_47 6__A.C_A 5___3.15
        6___3_61 7_B_4_7_ A__64.6A B_7.5_2_
        2__4.6_B C_75.3_5 7__2.57B A_______""")]

def arrange(index, name, root, bpm, scale, programs, harmony, melody):
    progression = [int(n)-1 for n in harmony.replace(" ", "")]
    lines = melody.split()
    assert len(progression)==40 and len(lines)==24 and all(len(s)==8 for s in lines)
    tracks = [[] for _ in range(7)]
    def pitch(d):
        return root + scale[d%7] + 12*(d//7)
    def clock(s):
        return round((s + ([.13,.04,.20,.14][index] if s%2==1 else 0))*tick/2)
    def play(ch, pos, key, length, v):
        channel = 9 if ch==6 else ch
        tracks[ch].extend([(clock(pos),bytes([144+channel,key,v])),
                           (clock(pos+length),bytes([128+channel,key,0]))])

    for bar, d in enumerate(progression):
        t = bar*16
        intro, bridge, end = bar<4, 20<=bar<28, bar>=36
        bass = pitch(d)-24
        if bass<34: bass+=12
        if bass>46: bass-=12
        # Voice-led ninths above the bass. Leave a hole in the middle for the lead.
        chord = [48+(pitch(d+n)-48)%12+offset for n,offset in [(2,0),(6,12),(8,12)]]
        if bar==39:
            for i, key in enumerate(chord+[root+12]):
                play(4,t+i*.24,key,13,58)
            play(3,t,bass,12,80)
            play(5,t,root+24,9,63)
            play(6,t,36,1,80)
            continue
        if bridge or intro or end or bar%4==0:
            for key in chord: play(4,t,key,14,38 if not bridge else 47)
        if intro or end or bar%4==3:
            for i,n in enumerate([0,4,6,8] if not end else [8,6,4,2]):
                play(5,t+2+i*4,pitch(d+n),2.6,54 if intro or end else 38)

        sparse = intro and bar<2 or bridge and bar%8<2 or end
        kicks = [[0,6,10],[0,3,8,10],[0,7,10],[0,6,11]][index]
        if not sparse:
            for j in kicks: play(6,t+j,36,1,94 if j==0 else 78)
            for j in [4,12]: play(6,t+j,38 if index<2 else 37,1,86)
            for j in range(0,16,2):
                play(6,t+j,42,1,52 if j%4 else 33)
            if bar%4==3:
                for j in [11,14,15]: play(6,t+j,38,.65,39+(j-11)*7)
            else: play(6,t+15,42,.6,32)
        else:
            play(6,t,36,1,68)
            play(6,t+8,37,1,48)
        # Muted sixteenths, popped octaves and a chromatic approach to the next root.
        groove = [
          [(0,0,2.4),(3,12,.75),(6,0,1.6),(9,7,.8),(10,12,1.4),(13,0,1)],
          [(0,0,2),(3,7,1),(5,12,1),(7,0,.7),(8,0,2),(11,10,1),(14,7,.7)],
          [(0,0,4),(6,7,1),(7,12,1.7),(10,0,2.7),(14,7,.8)],
          [(0,0,3),(5,7,1.7),(8,12,2),(11,0,2.8)]
        ][index]
        for j,offset,length in ([(0,0,6),(10,7,3)] if sparse else groove):
            play(3,t+j,bass+offset,length,88 if j==0 else 75 if offset==12 else 70)
        if bar%2==1 and not sparse:
            play(3,t+15,35+(pitch(progression[bar+1])-36)%12,.75,62)
        for j in ([0,10] if sparse else [[2,7,12],[2,6,11,14],[3,9,13],[2,7,12]][index]):
            for i,key in enumerate(chord):
                play(2,t+j+i*.04,key,3.7 if sparse else 1.16,46 if j<10 else 40)
        if intro or end: continue

        line = lines[(bar-4)%24]
        for j,s in enumerate(line):
            if s in "_.": continue
            degree = "1234567ABCDE".index(s)
            z=j+1
            while z<8 and line[z]=="_": z+=1
            length = (z-j)*2-.35
            start = t+j*2
            if j in (2,5) and line[j-1]=="." and index!=2:
                start-=1
            part = 1 if bridge or 12<=bar<20 and bar%4>=2 else 0
            play(part,start,pitch(degree),length,80 if j==0 else 72)
            if bar>=28 and length>2:
                play(1,start+.07,pitch(degree-2),length*.86,44)
            elif bridge and length>3:
                play(5,start+2,pitch(degree+7),1.6,35)
    total=clock(40*16)
    tempo=round(60000000/bpm)
    header=[(0,meta(3,name.encode())),(0,meta(88,bytes([4,2,24,8]))),
            (0,meta(81,tempo.to_bytes(3,'big')))]
    output=[pack(header,total)]
    for i, events in enumerate(tracks):
        c = i if i!=6 else 9
        title=["Ribbon lead","Reply","Offbeats","Slap bass","Halo","Glass","Kit"][i]
        setup=[(0,meta(3,title.encode())),(0,bytes([176+c,10,[61,80,36,64,74,98,64][i]]))]
        if i!=6: setup.append((0,bytes([192+c,programs[i]])))
        output.append(pack(setup+events,total))
    folder = out/"Astral Circuit"
    folder.mkdir(exist_ok=True)
    (folder/(name+".mid")).write_bytes(b"MThd"+struct.pack(">IHHH",6,1,len(output),tick*2)+b"".join(output))

def generate():
    for i, piece in enumerate(pieces): arrange(i,*piece)

if __name__ == "__main__":
    generate()
