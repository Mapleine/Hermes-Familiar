"""Porchlight • six original miniatures for the Moonleaf instruments.

Run with Python 3 to engrave the six type-1 MIDI files. Each melody is written
in eighth notes. Dashes sustain, dots breathe, lower case is the upper octave,
a comma drops an octave. The same knock (G up to E, then D down to A) comes
home in a different voice in each piece.
"""
from pathlib import Path
import re
import struct

from score import meta, pack

DEST = Path(__file__).parent / "Radio" / "Porchlight"
T = 240
# Bass, then the keyboard player's left-to-right voicing. Keep the ninths open.
HARMONY = {
    "C":   (36, 48, 55, 59, 64, 67), "C6":  (36, 48, 55, 57, 64, 67),
    "C/E": (40, 48, 55, 60, 64, 67), "C/G": (43, 48, 52, 55, 60, 64),
    "C7":  (36, 48, 52, 58, 64, 67), "Cm":  (36, 48, 55, 60, 63, 67),
    "Dm":  (38, 50, 57, 60, 65, 69), "Dm/F":(41, 50, 57, 62, 65, 69),
    "D":   (38, 50, 57, 60, 66, 69), "D/F#":(42, 50, 57, 60, 62, 66),
    "Em":  (40, 47, 55, 59, 62, 67), "E":   (40, 47, 56, 59, 62, 64),
    "E/G#":(44, 52, 56, 59, 62, 64), "Eb":  (39, 51, 55, 58, 62, 67),
    "F":   (41, 48, 53, 57, 60, 64), "F/A": (45, 48, 53, 57, 60, 65),
    "F/G": (43, 48, 53, 57, 60, 65), "Fm":  (41, 48, 53, 56, 60, 65),
    "G":   (43, 50, 55, 59, 62, 67), "G/B": (35, 50, 55, 59, 62, 67),
    "Gm":  (43, 50, 55, 58, 62, 65), "G7":  (43, 50, 53, 59, 62, 67),
    "Am":  (45, 48, 52, 57, 60, 64), "Am/G":(43, 48, 52, 57, 60, 64),
    "Am/E":(40, 48, 52, 57, 60, 64), "A":   (45, 49, 52, 55, 61, 64),
    "Ab":  (44, 51, 56, 60, 63, 67), "Bb":  (34, 50, 53, 58, 62, 65),
    "Bm":  (35, 50, 54, 59, 62, 66), "B":   (35, 51, 54, 57, 59, 63),
}


def tune(title, shift, meter, level, patches, sections):
    length = 6 if meter in ("6/8", "3/4") else 8
    tracks = [[] for _ in range(8)]
    conductor = [(0, meta(3, title.encode())),
                 (0, meta(88, bytes((int(meter[0]), 3 if meter == "6/8" else 2,
                                    36 if meter == "6/8" else 24, 8))))]
    for ch, (name, pan, program) in enumerate(zip(
            ("Traveler", "Reply", "Keys", "Wood", "Strings", "Lamp", "Bass", "Steps"),
            (61, 81, 41, 88, 68, 32, 64, 64), patches + (0,), strict=True)):
        port = 9 if ch == 7 else ch
        tracks[ch].extend([(0, meta(3, name.encode())), (0, bytes((192+port, program))),
                           (0, bytes((176+port, 10, pan)))])

    def play(ch, at, pitch, beats, velocity):
        key = pitch + (shift if ch != 7 else 0)
        port = 9 if ch == 7 else ch
        start = round((bar * length + at) * T)
        tracks[ch].extend([(start, bytes((144+port, key, round(velocity * dynamic * level)))),
                           (start + round(beats * T), bytes((128+port, key, 0)))])

    def line(ch, text, strength, gate):
        t = 0
        tokens = re.findall(r"[A-Ga-g.][#b]?,?-*", text)
        for token in tokens:
            duration = 1 + token.count("-")
            note = token[0]
            if note != ".":
                key = 60 + (0, 2, 4, 5, 7, 9, 11)["CDEFGAB".index(note.upper())]
                key += 12 * (note.islower() - ("," in token)) + ("#" in token) - ("b" in token)
                accent = 4 if t == 0 else -4 if duration == 1 else 0
                play(ch, t, key, duration - gate, strength + accent)
            t += duration
        if t != length or "".join(tokens) != text:
            raise ValueError((title, bar+1, text, t, length))

    bar = 0
    for style, tempo, dynamic, voice, chords, melody, answer in sections:
        conductor.extend([(bar*length*T, meta(6, style.encode())),
                          (bar*length*T, meta(81, round(60000000 / tempo).to_bytes(3, "big")))])
        bars = chords.split()
        replies = answer.split() if answer else ["." * length] * len(bars)
        for i, (name, lead, reply) in enumerate(zip(bars, melody.split(), replies, strict=True)):
            b, lo, a, m, h, hi = HARMONY[name]
            keys = (lo, a, m, h, hi)
            line(voice, lead, 81 if voice == 0 else 74, .21 if style == "skip" else .065)
            line(1 if voice == 0 else 0, reply, 51, .12)
            if style in ("lamp", "still", "door"):
                # Widely spaced left hand, with the top of the chord arriving late.
                if style != "still" or i % 2 == 0:
                    play(6, 0, b, length-.35, 57)
                for j, key in enumerate((lo, m, h) if style != "still" else (lo, h)):
                    play(2, j*.105, key, length-.44, 46-j*3)
                if style == "door" and i % 2 == 0:
                    play(5, length/2, hi+12, 1.7, 37)
            elif style in ("tide", "rise", "garden", "return"):
                play(6, 0, b, length-.26, 66)
                order = ((0,1,3,4,2,1) if i%2 == 0 else (0,2,3,1,3,2)) if length == 6 else (
                    (0,1,3,2,4,3,1,2) if i%2 == 0 else (0,2,3,4,1,3,2,1))
                for t, k in enumerate(order):
                    if t == length-1 and i % 4 == 3:
                        continue
                    play(3 if style == "garden" else 2, t + .035*(t%2), keys[k],
                         1.76, (55,41,48,45)[t%4])
                if style in ("rise", "return"):
                    for key in (a, h):
                        play(4, .08, key, length-.14, 52)
                    play(5, length/2, hi+12, 1.5, 38)
                elif style == "garden":
                    play(2, 3.5, h+12, 2.4, 36)
                    play(2, 5.5, m+12, 2.1, 33)
            elif style in ("skip", "waltz", "box"):
                play(6, 0, b, 1.4 if style == "skip" else 3.55, 65)
                for t in (2, 4):
                    for k in (a, m if t == 2 else h):
                        play(3, t+.04, k, .72 if style == "skip" else 1.53, 51 if t == 2 else 45)
                if style == "skip":
                    play(6, 3.5, a-12, .72, 48)
                    if i%2 == 1:
                        play(7, 4, 81, .24, 31)
                elif style == "box":
                    play(2, 1, h, 2.4, 46)
                    play(2, 3, hi, 2.4, 43)
                else:
                    play(4, 0, h, 5.9, 51)
            elif style in ("oars", "wind", "sail"):
                for t, key in ((0,b), (1.5,b+12), (3,b), (4,b), (6,lo), (7,a-12)):
                    play(6, t, key, .76 if t%1 else .93, 73 if t%4 == 0 else 60)
                for t in (0,3,4,6):
                    for key in (lo, m):
                        play(3, t, key, 1.25 if t%4 == 0 else .63, 57)
                for t in range(8):
                    play(7, t, 42, .26, 34 if t%2 == 0 else 24)
                for t in (0,3,4):
                    play(7, t, 36, .32, 73)
                for t in (2,6):
                    play(7, t, 38, .38, 55)
                if style != "oars":
                    play(4, 0, h, 7.9, 64)
                    play(4, 0, a, 7.9, 51)
                if style == "sail":
                    for t, k in enumerate((0,1,2,3,4,3,2,1)):
                        play(2, t, keys[k]+12, .83, 46)
            elif style == "coda":
                play(6, 0, b, length-.4, 60)
                for j, key in enumerate((lo, a, m, h, hi)):
                    play(2, j*.17, key, length-1.2, 50-j*3)
            else:
                raise ValueError(style)
            bar += 1
    end = bar*length*T
    data = b"MThd"+struct.pack(">IHHH", 6, 1, 1+len(tracks), 2*T)
    data += b"".join(pack(track, end) for track in [conductor, *tracks])
    (DEST / (title+".mid")).write_bytes(data)


if __name__ == "__main__":
    DEST.mkdir(exist_ok=True)

    path = "C G/B Am Am/G F C/E Dm G7"
    knock = "G,-E-DA, C--.D- E-G-CA, B,-.G,A,B, C-E-G- c-B-GE F--DA,C B,---.G,"
    # A dotted step in the road. A lower answering voice joins on the second hill.
    tune("01 - Where the Steps Begin", 2, "6/8", 1.06, (73, 0, 0, 46, 49, 10, 32), [
        ("lamp", 78, .80, 1, "C6 F C/E G", ".....G, E--DA,C .G,--.C D---.G,", ""),
        ("tide", 84, .95, 0, path, knock, ""),
        ("tide", 86, .98, 0, "C G/B Am Em F Fm C/G C6",
         "G,-E-DA, C--.DE G-A-cB G---.E A-c-e- d-c-Ab- GE--DC C----.",
         "...... ...G,A,B, C--... .B,-D-A, F,-.A,-. ...F-D E----G, .G,E-D-"),
        ("rise", 91, 1.00, 0, "Bb F/A Gm C7 F D/F# F/G G",
         "F--GABb c--A-F D--.GA Bb-G-E- F-A-cA d---cA G--FDA B---.G",
         "D----- ..CF-- Bb,--D-- .C-D-C C----- A--F#-- F-E-D- ..D--B,"),
        ("lamp", 76, .81, 1, "Am Em F Fm", "c-B-GE D---.B, C-E-G- Ab---..", ""),
        ("return", 85, 1.00, 0, "C G/B Am Am/G F Fm C/G G",
         "G-e-dA c--.de G-A-cB G--.EG A-c-e- f-edcAb G---.E D---.G,",
         "G,-E-DA, C--.D- E---.A, C--.DE F--C-- .F-E-D E-D-C- B,-----"),
        ("door", 73, .80, 1, "F Fm C/E Dm", "C-E-DA, Ab,---.G, C--G-E F--DA,C", ""),
        ("coda", 62, .73, 1, "G7 C6", "B,----G, C-----", ""),
    ])

    # The postman keeps losing his hat. Short, deliberately off-beat interruptions.
    dash = "E.G.A. c--.BA G.E.C. D---.G, C.D.E. F-A-dc B.G.DE C---.G,"
    square = "C6 Am C/E G Am D G7 C"
    tune("02 - The Kite Postman", 5, "3/4", 1.04, (71, 11, 0, 45, 48, 10, 33), [
        ("skip", 139, .91, 1, "C6 G7 C6 G7", "G,.E.DA, .B,.D.G, G,.E.DA, B,-.GAB", ""),
        ("skip", 146, 1.0, 0, square, dash, "...CEG ...... ...G,.C ...... ...C.E ...... ...D-. ...CDE"),
        ("skip", 146, 1.0, 0, "C6 Am C/E G F Dm G7 C",
         "E.G.A. c--.BA G.E.C. d--.BG A.c.A. F.EDC. B,.G,.D. C---..", ""),
        ("waltz", 133, .97, 0, "Fm Cm Bb Eb Ab Fm D G",
         "Ab---.G Eb-G-c- d-c-BbG Bb---.F G-Bb-ec Ab-G-F- F#-A-dc B--.GA",
         "..C-Eb- ...C-- F----- .Eb-DF- C----- ...C-D D--C-- G,-B,-D-"),
        ("skip", 141, .93, 1, "F C/E Dm A Dm G Em Am",
         "c.A.G. E--.CD F.D.A,. C#-E-AG F.A.F. B.G.DE G-E-B,- C--.DE", ""),
        ("skip", 149, 1.02, 0, square, dash,
         "G,.E.DA, C--... ...GEC B,---.. ...E.C A,-.A-. ...B-A G--.D-"),
        ("waltz", 141, 1.00, 0, "F Fm C/E A Dm D/F# F/G G7",
         "c--.Ac d-c-Ab- G-E-CG A--.GE F-A-c- d--.Ac B--A-F D---.G,", ""),
        ("skip", 149, .99, 0, "C G/B Am E/G# F Dm G7 C6",
         "E.G.A. d--.BG c.A.E. B--.GE F.A.c. d-F-A- B.G.DE C-.c-.", ""),
        ("coda", 125, .8, 1, "G7 C6", "B,.D.G,. C-..c.", ""),
    ])

    # A minor. The last three notes of the knock become a sigh in the rain.
    rain = "Am Am/G D/F# F Em F Dm E"
    sigh = ".E---D-A, C----.CD A,--D--EF# G-F---.C B,---.G,CE F--ED-C- .A,-D--CA, B,----.G#,-"
    tune("03 - Rain in the Orchard", 0, "4/4", 1.22, (42, 73, 4, 0, 48, 10, 32), [
        ("still", 67, .77, 1, "Am Am/G F E", "........ ....e-d- A----.c- B----...", ""),
        ("garden", 76, .92, 0, rain, sigh, ""),
        ("tide", 77, .9, 1, "Am G/B C Em F Dm E/G# Am",
         ".e--d-A- c----.de G--.c--B G---.EGB A--Gc-G- F--.E-D- E-B---G#- A-----..",
         "A,------- B,------- C-----B,A, G,--E---- .A,--C--- D--.A,--C B,---.E-D C----..."),
        ("rise", 83, 1.03, 0, "Bb C7 F Fm C/E D/F# F/G G",
         "D----.EF G-Bb--A-G F--A-.GE F--GAb--F E--.G-cB A-F#---DE F-A-c-A- G----.G-",
         "...FA-D- ...EG-Bb- ....c--A Ab--c---- ....c--- .d--c-A- c----A-- B----..."),
        ("lamp", 69, .80, 1, "F Em Dm E", "A--G-E-- G---.ED- F---.EDC B,----...", ""),
        ("garden", 74, .94, 0, rain, sigh, "........ ....E-G- A----... ..c---A- G--.B--- A--.c--- d--c-A-- G#---B---"),
        ("still", 64, .83, 1, "Am Am/G F Fm", "A----.cB G--E---- .C--E-D- Ab,----.G,-", ""),
        ("coda", 55, .72, 0, "Am/E Am", "A,---B,--C A,------.", ""),
    ])

    # The dotted bass is the ferry engine. The horn call passes to a high reed.
    crossing = "Am F C G Dm Am/E F E"
    ferry = "A,---E-DC A,--.C-DE G--ED-G- B,---.G,A,B, D--F-EDC E-A---GE F--A-c-B G#----.E-"
    tune("04 - The Last Ferry West", -2, "4/4", 0.94, (81, 71, 4, 30, 48, 11, 38), [
        ("oars", 125, .84, 1, "Am Am/G F E", "....A,.E. ..D-A,--- ....A,.F. E--.B,--G#,", ""),
        ("wind", 129, .91, 0, crossing, ferry, ""),
        ("oars", 130, .93, 1, "Am F C G Dm C/E F G",
         "A---e-dc A--.c-de G--ec-G- B---.GAB d-F-A-GF E--G-c-B A--G-E-F G---..DE",
         "....E-DC A,------- .G,-C---- D--G,---- F----.A,- C--.G,--C A,--C---- D----..."),
        ("sail", 134, 1.00, 0, "C G/B Am Em F C/E Dm G7",
         "G-e---dA c----.de g--ed-c- B-G---.E A-c---BA G--cE-G- F-A-d-cA B----.GA",
         "E--.C--- D--.B,--D E---A--- G--ED--- F---.EDC E----.G,- A,--F--E- D----..."),
        ("lamp", 104, .80, 1, "Ab Bb Cm Gm Ab Fm E G7",
         "G---Eb--C D----.FG c--G-Eb-- D---Bb,--D Eb--G-c-Bb Ab--F--Eb- E---.G#-B G---..DE", ""),
        ("wind", 129, .93, 0, crossing, ferry, ""),
        ("sail", 135, .97, 0, "C G/B Am Gm F Fm C/G G",
         "G-e---dA c----.de g--ed-c- Bb-G---.F A--c-e-d c-Ab--FG- G--ED-C- B,----.G,-",
         "E---G--- .D---B,-D A------- D---Bb--- F---A--- F--.C--- E--G,---- .D--G---"),
        ("coda", 102, .84, 1, "F C/E Dm C6", "A--.G-E- G----.DE F--DA,-B,- C-------", ""),
    ])

    # A waltz for two cups, the second voice picking up the first voice's rests.
    cups = "C6 Em F C/E Dm Am F/G G7"
    waltz = ".G,E-DA, C---.G, A,-C-ED G---.. .A,F-ED C--.E- A-F-D- B,---.."
    tune("05 - Two Cups by the Window", 3, "3/4", 1.14, (10, 71, 0, 24, 48, 10, 32), [
        ("still", 83, .84, 0, "C6 Fm C/E G7", "..G-ED C---.Ab, G,--.CE D--...", ""),
        ("box", 91, .93, 0, cups, waltz, ""),
        ("waltz", 94, .94, 1, "C6 Em F C/E Dm Fm C/G C",
         ".Ge-dA c--.G- A-c-ed G---.. .Ad-cA Ab--F-D E--DC- C---..",
         "...... ..E-G- ...... .GE-DC ...... ..F-Ab- ...... .G,E-DA,"),
        ("tide", 99, .92, 1, "Eb Gm Ab Eb Bb F/A Dm G7",
         "G-Bb-d- c-Bb-G- Eb---.G Bb-G-F- D--.CD A--.GF A-d-cA B--.G-", ""),
        ("door", 78, .79, 0, "F Fm Em A", "A---G- Ab--FC- B,---.E C#--.E-", ""),
        ("box", 90, .95, 0, cups, waltz, "...C-- ..G-ED ...... .G,-C-E ...A,-C .E-DC- ...... .G-A-B"),
        ("waltz", 88, .90, 1, "F Fm C/E A Dm G7", "c-B-A- Ab--F-G E-G-cB A---.G F--EDC D---.G,", ""),
        ("coda", 69, .81, 0, "C6 C6", "E--.DA, C----.", ""),
    ])

    # The whole journey comes back as the sound of someone on the stairs.
    # Leave a space for the answer before the final statement.
    steps = ".G,E--DA,- C----.DE G--E-.CA, B,---.G,A,B, C--E-G-- c--B-GE- F---EDCA, B,----.G,-"
    tune("06 - I Knew Your Footsteps", 3, "4/4", 1.09, (0, 73, 0, 46, 49, 10, 32), [
        ("still", 62, .83, 0, "C6 Fm C/E G", ".....G,-E D---Ab,--- G,---.C-E D----...", ""),
        ("lamp", 69, .94, 0, path, steps, ""),
        ("tide", 72, .97, 1, "C G/B Am Em F Fm C/G C7",
         ".Ge--dA- c----.de G--A-c-B G----.EG A-c---e- d-c-Ab-F- G---E-DC Bb,---..C-",
         "........ ...G,-D-E C--.B,A,-- G,----... .C--E-F- Ab,--C-D-- E--.G,-B,- C----..."),
        ("rise", 77, 1.01, 1, "F C/E Dm Am Bb F/A F/G G7",
         "A---.GAc G--E-G-- F-A---c- E---.CDE F--D--FG A--c--AF G--A-c-d B----.GA",
         "F--C---- E--.B,-C- D-----A,- C----... D---.F-D C--A,---- F-E-D-C- D----..."),
        ("return", 78, 1.03, 1, "Ab Bb Gm Cm Ab Fm Dm G",
         "c---.Bbcd f---d-Bb- G-Bb---d- eb-c---G- Ab-c-eb-d- c----.AbG A---F-D- G----...",
         "Eb---C--- D---F--- D--.Bb,--- Eb---G--- Eb-F-G--- Ab,--C---- D---A,--C B,-------"),
        ("still", 56, .76, 0, "F Fm", "C--E-D-- Ab,----...", ""),
        ("door", 66, .9, 0, "C G/B Am Em", ".G,E--DA,- C----.DE G-A--c-B G----.EG", ""),
        ("rise", 73, 1.02, 1, "F C/E Dm E/G# Am Am/G D/F# Fm",
         "A-c---BA G--cE-G- F--A--d- B--A-G#E- A---e-dc G--.c-d- A---F#-DE F----.G-",
         "C---E--- E----.C- D---F--- E---.DE- C---.B,A,- C--.E--- D--.A,--- Ab,--C-D--"),
        ("return", 71, 1.05, 1, "C G/B Am Gm F Fm C/G G7",
         ".Ge--dA- c----.de g---e-dc Bb----.GA c---.A-G Ab--F--DC E---G-ED C-B,---.G,",
         ".G,E--DA,- C----.DE G--E-.CA, D---.C-D F--E-C-- C----.D- C--G,---- .D--B,---"),
        ("lamp", 63, .88, 0, "F Fm C/E Dm", ".G,E--DA,- Ab,----.G,- C---.G-E F---EDCA,", ""),
        ("coda", 52, .77, 0, "G7 C6", "B,----.G,- C-------", ""),
    ])
