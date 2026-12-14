import runpy
plugin=runpy.run_path('optional/moonleaf-cues/__init__.py')
class Host:
    def register_approval_transport(self, name, present):
        assert name=='moonleaf' and callable(present)
    def register_hook(self, name, fn):
        assert name=='on_tool_start'
        self.fn=fn
host=Host()
plugin['register'](host)
for tool,cmd,m in [('terminal','curl -L https://example.invalid -o book.txt','Downloading'),('terminal','openutau song.ustx','Composing'),('terminal','python -c "import mido"','Composing'),('web_search','','Researching'),('write_file','','Writing'),('skill_view','','Reading'),('terminal','echo test','Thinking')]:
    assert plugin['classify'](tool,dict(command=cmd))==m
for tool,data in [('patch',{'new_string':'tempo = 135'}), ('write_file',{'path':'garden.py','content':'import pretty_midi'}), ('terminal',{'command':'python compose.py'}), ('patch',{'patch':'x'*24000+' note_on'}), ('write_file', {'path':'Intro.musicxml'}), ('execute_code',{'code':'from midiutil import MIDIFile'})]:
    assert plugin['classify'](tool,data)=='Composing',(tool,list(data))
assert plugin['classify']('patch', {'new_string':'score += 100'})=='Writing'
assert host.fn(tool_name='terminal',args={'command':'musescore piece.mscz'}) is None
