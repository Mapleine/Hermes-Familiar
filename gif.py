from PIL import Image
from pathlib import Path
# Encode rendered pixel buffers losslessly with one palette per scene.
sequence=[("Reading",2),("Thinking",1),("Approval",2),("Idle",3),("Complete",2),("Writing",0)]
files=[Path("frames")/f"{key}-{variant}-{i}.png" for key,variant in sequence for i in range(36 if key=='Thinking' or variant==3 else 80 if key=='Resting' else 24)]
frames=[]
for path in files:
    with Image.open(path) as im:
        colors={(0,0,0,0):0}
        for _,c in im.getcolors(256):
            colors.setdefault(c,len(colors))
        palette=bytes(v for c in colors for v in c[:3]).ljust(768,b'\x00')
        data=bytes(map(colors.__getitem__,im.get_flattened_data()))
        frame=Image.frombytes("P",im.size,data)
        frame.putpalette(palette)
        frames.append(frame)
out="Moonleaf.gif"
frames[0].save(out,save_all=True,append_images=frames[1:],loop=0,transparency=0,disposal=2,duration=125,optimize=False)
with Image.open(out) as im:
    print(im.size,im.n_frames,im.info['duration'])
    for i in range(im.n_frames):
        im.seek(i)
        assert im.convert('RGBA').tobytes()==Image.open(files[i]).tobytes(),i
