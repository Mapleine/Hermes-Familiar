import runpy
plugin=runpy.run_path('optional/moonleaf-cues/__init__.py')
class Host:
    def register_approval_transport(self, name, present):
        assert name=='moonleaf' and callable(present)
    def register_hook(self, name, fn):
        assert name in ('on_tool_start','subagent_start','subagent_stop','on_session_prompt','on_session_prompt_settled')
        if name=='on_tool_start': self.fn=fn
host=Host()
plugin['register'](host)

# A detached call may return before the child. Only the final stop clears Pip.
import sys
if sys.platform == 'win32':
    import ctypes
    from ctypes import wintypes
    kernel = ctypes.WinDLL('kernel32')
    kernel.OpenEventW.argtypes = [wintypes.DWORD, wintypes.BOOL, wintypes.LPCWSTR]
    kernel.OpenEventW.restype = wintypes.HANDLE
    kernel.CloseHandle.argtypes = [wintypes.HANDLE]
    def summoned():
        probe = kernel.OpenEventW(0x100000, False, r'Local\Moonleaf_Hermes_Delegating')
        if probe:
            kernel.CloseHandle(probe)
        return bool(probe)
    if not summoned():
        plugin['child_started'](child_session_id='a')
        plugin['child_started'](child_session_id='b')
        assert summoned()
        plugin['child_stopped'](child_session_id='b')
        assert summoned()
        plugin['child_stopped'](child_session_id='a')
        assert not summoned()
        print("PASS Windows child lifetime signal")

for tool,cmd,m in [('terminal','curl -L https://example.invalid -o book.txt','Downloading'),('terminal','openutau song.ustx','Composing'),('terminal','python -c "import mido"','Composing'),('web_search','','Researching'),('write_file','','Writing'),('skill_view','','Reading'),('terminal','echo test','Thinking')]:
    assert plugin['classify'](tool,dict(command=cmd))==m
for tool,data in [('patch',{'new_string':'tempo = 135'}), ('write_file',{'path':'garden.py','content':'import pretty_midi'}), ('terminal',{'command':'python compose.py'}), ('patch',{'patch':'x'*24000+' note_on'}), ('write_file', {'path':'Intro.musicxml'}), ('execute_code',{'code':'from midiutil import MIDIFile'})]:
    assert plugin['classify'](tool,data)=='Composing',(tool,list(data))
assert plugin['classify']('patch', {'new_string':'score += 100'})=='Writing'
for tool,cmd,m in [
    ("reflection","","Reflecting"), ("skill_manage","","Learning"), ("memory","","Remembering"),
    ("image_generate","","Painting"), ("forge_sprite","","PixelArt"),
    ("forge_tileset","","PixelArt"), ("forge_model3d","","Sculpting"),
    ("terminal","python -c 'from vislib import project'","Painting"),
    ("terminal","blender --background mock.blend","Sculpting"),
    ("terminal","python -m pixelize","PixelArt"), ("rookery_render","","Composing"),
    ("vision_analyze","","Reading"), ("read_file","flowers.png","Reading")]:
    assert plugin["classify"](tool,dict(command=cmd))==m,tool
assert host.fn(tool_name='terminal',args={'command':'musescore piece.mscz'}) is None
