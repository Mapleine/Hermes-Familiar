"""Windows integration probe. Real host transport and child process. Never executes a command."""
import ctypes as c
import importlib.util
from pathlib import Path
import subprocess, sys, time
from ctypes import wintypes as w

user = c.WinDLL('user32')
visit = c.WINFUNCTYPE(w.BOOL, w.HWND, w.LPARAM)
def windows(pid, parent=None):
    found = {}
    @visit
    def collect(h, param):
        owner = w.DWORD()
        user.GetWindowThreadProcessId(h,c.byref(owner))
        if owner.value == pid and user.IsWindowVisible(h):
            s = c.create_unicode_buffer(2048)
            user.SendMessageTimeoutW(h,13,len(s),s,2,400,None)
            found[s.value] = h
        return True
    user.EnumChildWindows(parent,collect,0) if parent else user.EnumWindows(collect,0)
    return found

def module(name,path):
    spec=importlib.util.spec_from_file_location(name,path)
    mod=importlib.util.module_from_spec(spec)
    sys.modules[name]=mod
    spec.loader.exec_module(mod)
    return mod

def probe(root,plugin_dir,legacy):
    host=module("contract",root/"hermes_cli/approval_transport.py")
    plugin=module("cues",plugin_dir/"__init__.py")
    observed=[]
    # Observe only this test's child, including when a separate session has a letter.
    original=subprocess.Popen
    class Child(original):
        def __init__(self,*a,**kw):
            assert Path(a[0][0]).resolve()==(plugin_dir/"MoonleafLetter.exe").resolve()
            super().__init__(*a,**kw)
            observed.append(self)
    subprocess.Popen=Child
    for level,command in [('LOW','git status'),('CAUTION','example-tool --sample'),('HIGH','Remove-Item example.txt')]:
        request=host.ApprovalRequest.create(command=command,description="Practice only. No command will run. Delete nothing.",
                pattern_key="practice",pattern_keys=("practice",),session_key="practice",surface="Familiar test",
                allow_session=False,allow_permanent=False,timeout_seconds=8)
        start=len(observed)
        visible=[]
        def inspect():
            if len(observed)!=start+1 or visible: return
            for title,hwnd in windows(observed[-1].pid).items():
                if 'Approval request' not in title: continue
                items=windows(observed[-1].pid,hwnd)
                if "Deny" not in items: continue
                visible.append(items)
                user.PostMessageW(hwnd,16,0,0) # Close only this practice window.
        result=host.invoke_approval_transport(plugin.present,request,timeout_seconds=8,on_poll=inspect,poll_interval=.15)
        assert result.choice=='deny' and not result.failure, result
        assert visible and observed[-1].poll()==0, "window or helper exit missing"
        labels=visible[0]
        print("Practice",level,"displayed",set(labels)&{'HIGH','CAUTION','LOW','Copy request'},"closed with deny")
        if legacy: break
        assert level in labels and 'Copy request' in labels
        assert any(command in s and "RISK / "+level in s for s in labels)

def close_test(exe):
    p=subprocess.Popen([str(exe),'--log',str(Path.cwd()/'absent-test.log')],cwd=exe.parent)
    for _ in range(70):
        time.sleep(.1)
        for title,h in windows(p.pid).items():
            if title.endswith('Moonleaf Library'):
                user.PostMessageW(h,16,0,0)
                assert p.wait(timeout=5)==0
                print('PASS normal WM_CLOSE and process exit',p.pid)
                return
    raise AssertionError('Window unavailable or another copy already running')

if __name__=='__main__':
    if sys.argv[1]=='--close': close_test(Path(sys.argv[2]).resolve())
    else: probe(Path(sys.argv[1]),Path(sys.argv[2]).resolve(),'--legacy' in sys.argv)
