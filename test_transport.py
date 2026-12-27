"""Use the installed standalone transport contract without importing a live Hermes profile."""
import sys
import importlib.util
from pathlib import Path
from unittest.mock import patch
import subprocess

def module(name,path):
    spec=importlib.util.spec_from_file_location(name,path)
    mod=importlib.util.module_from_spec(spec)
    sys.modules[name]=mod
    spec.loader.exec_module(mod)
    return mod
# Our subprocess is mocked. The platform flag is absent on non-Windows test hosts.
if not hasattr(subprocess, "CREATE_NO_WINDOW") and "--window" not in sys.argv:
    subprocess.CREATE_NO_WINDOW = 0
root=Path(sys.argv[1])
api=module("hermes_test_contract",root/"hermes_cli"/"approval_transport.py")
plugin=module("moonleaf_test",Path(sys.argv[2])/"__init__.py")
if "--window" not in sys.argv:
    plugin._library_running = lambda: 1
req=api.ApprovalRequest.create(command="Sample only · 月の図書館", description="Practice letter only. No live task.", pattern_key="example",pattern_keys=("example",),session_key="test-only",surface="Library test",allow_session=True,allow_permanent=True,timeout_seconds=6)
def invoke():
    return api.invoke_approval_transport(plugin.present,req,timeout_seconds=6)
expected=f"{req.request_id} {req.digest} ".encode("ascii")
for raw,choice in [(expected+b"session","session"),(expected+b"once\r\n","once"),(expected+b"deny","deny"),(expected+b"always","deny"),(b"bad id once","deny"),(expected+b"once\nx","deny"),(b"","deny")]:
    with patch.object(plugin.subprocess,"run",return_value=subprocess.CompletedProcess([],0,raw)) as run:
        result=invoke()
        assert result.choice==choice and result.failure is None,result
        assert run.call_args.args[0][1]=="--letter-session"
from dataclasses import replace
restricted=replace(req,allowed_choices=("once","deny"))
assert plugin._decode_decision(restricted,expected+b"session").choice=="deny"
with patch.object(plugin.subprocess,"run",return_value=subprocess.CompletedProcess([],0,expected+b"session")) as run:
    assert plugin.present(restricted).choice=="deny"
    assert run.call_args.args[0][1]=="--letter"
print("PASS host-validated synthetic responses, mismatches and scope enforcement")
with patch.object(plugin.Path,"is_file",return_value=False):
    result=invoke()
    assert result.choice=="deny" and result.failure=="error",result
print("PASS unavailable helper reports failure to host for configured fallback")
with patch.object(plugin.subprocess,"run",side_effect=subprocess.TimeoutExpired("test",1)):
    result=invoke()
    assert result.choice=="deny" and result.failure is None,result
print("PASS timeout explicitly denies")
if "--window" in sys.argv:
    import time
    start=time.monotonic()
    result=invoke()
    print("Timed letter returned",result.choice,result.failure,round(time.monotonic()-start,1))
    assert result.choice=="deny" and result.failure is None


