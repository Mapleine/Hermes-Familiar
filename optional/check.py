"""Run with bundled Python from hermes-agent cwd. No desktop input."""
import contextlib,importlib.util,json,sys,tempfile,threading,socket
from pathlib import Path
from unittest.mock import patch,Mock
sys.path.insert(0,str(Path.cwd()))
from tools.computer_use import tool
from tools.computer_use.cua_backend import CuaDriverBackend
from bots.desktop import lease
from approval import gate
from approval.gateway_wait import _ApprovalEntry
from tools.user_device import binding
spec=importlib.util.spec_from_file_location("moonleaf_test",Path(__file__).parent/"moonleaf-desk"/"__init__.py")
desk=importlib.util.module_from_spec(spec)
sys.modules[spec.name]=desk
spec.loader.exec_module(desk)
from moonleaf_test import batch

with tempfile.TemporaryDirectory() as tmp:
    desk.home=Path(tmp)
    ctx=Mock()
    desk.register(ctx)
    assert not ctx.register_tool.called
    (desk.home/"enable-batch").touch()
    desk.register(ctx)
    ctx.register_tool.assert_called_once()
    key="moonleaf-isolated"
    entry=_ApprovalEntry(dict(command="test",pattern_key="cua:key:background",allow_session=True))
    gate._gateway_queues[key]=[entry]
    desk.remember(key)
    with socket.socket(socket.AF_UNIX) as sock:
        sock.connect(str(next(desk.home.glob("*.sock"))))
        sock.sendall(b"{}\n")
        card=json.loads(sock.makefile("rb").readline())["letters"][0]
    assert not desk.exchange(dict(card,choice="always"))["changed"]
    assert not desk.exchange(dict(card,digest="wrong",choice="session"))["changed"]
    assert desk.exchange(dict(card,choice="session"))["changed"]
    assert entry.result=="session" and not desk.exchange(dict(card,choice="once"))["changed"]
    gate.approve_session(key,card["scope"])
    row=desk.exchange({})["grants"][0]
    assert desk.exchange(dict(revoke=row))["changed"] and not desk.exchange({})["grants"]
    print("PASS socket, native queue, bound answers, stale request, grants and revoke")

b=object.__new__(CuaDriverBackend)
b._last_target=dict(pid=12,window_id=34)
b._session=Mock(_started=True,_timeout_suspect=False)
b._session_id="isolated"
b._session.call_tool.return_value={"ok":True}
b._snapshot_tokens={3:"abc"}
args=dict(pid=12,window_id=34,foreground_fallback=True,steps=[
    dict(tool="click",args=dict(element=3)),dict(tool="press_key",args=dict(key="return"))])
for invalid in [dict(args,pid=1),dict(args,steps=[]),dict(args,steps=[dict(tool="run_script",args={})]),
                dict(args,steps=[dict(tool="click",args=dict(element=3,pid=1))]),
                dict(args,steps=[dict(tool="hotkey",args=dict(keys=["cmd","shift","q"]))])]:
    try: batch.prepare(invalid,b,tool)
    except ValueError: pass
    else: raise AssertionError(invalid)
with patch.object(tool,"_backend_for_call",side_effect=lambda sid:contextlib.nullcontext(b)), \
     patch.object(binding,"device_task_for",return_value=None), \
     patch.object(lease,"assert_agent_may_act",return_value=None) as admit, \
     patch.object(tool,"_request_approval",side_effect=[None,"denied"]) as ask:
    def run(): return batch.execute(args,session_id="test")
    assert run()=="denied" and not b._session.call_tool.called
    ask.reset_mock()
    ask.side_effect=None
    ask.return_value=None
    assert json.loads(run())["ok"]
    assert [c.args[1]["delivery_mode"] for c in ask.call_args_list]==["background","foreground"]*2
    call=b._session.call_tool.call_args
    assert call.args[1]["session"]=="isolated" and call.kwargs["timeout"]==70
    assert call.args[1]["steps"][0]["args"]=={"element_token":"abc"} and not b._snapshot_tokens
    admit.side_effect=lease.HumanHasControl("test")
    assert "human_has_control" in run()
    assert b._session.call_tool.call_count==1
    print("PASS native Cua wrapper, guard, dispatch, token, lease and preflight")

    admit.side_effect=None
    admit.return_value=Mock(epoch=2)
    b._snapshot_tokens={3:"abc"}
    with patch("bots.desktop.runtime.ensure_started_for_tool"),patch.object(lease,"get",return_value=Mock(epoch=3)):
        assert "takeover" in run()
        assert b._session.call_tool.call_count==1
    admit.return_value=None
    b._session.call_tool.side_effect=TimeoutError()
    assert "interrupted" in run() and b._session.call_tool.call_count==2 and not b._snapshot_tokens
print("PASS epoch change and timeout without replay")

# Exercise the real gateway wait and persistence code, with no network notifier.
from hermes_cli.plugins import PluginManager,PluginContext
from tools.registry import registry
from approval import context
from subprocess import Popen,PIPE
with tempfile.TemporaryDirectory() as tmp:
    manager=PluginManager(owner_home=Path(tmp))
    manifest=next(m for m in manager._scan_directory(Path(__file__).parent,"user") if m.name=="moonleaf-desk")
    module=manager._load_directory_module(manifest)
    module.home=Path(tmp)/".hermes"/"moonleaf-desk"
    module.home.mkdir(mode=0o700,parents=True)
    (module.home/"enable-batch").touch()
    module.register(PluginContext(manifest,manager))
    assert registry.get_entry("computer_use_run_steps",scope=manager.scope_key).toolset=="computer_use"
    assert manager.has_hook("on_tool_start")
    key="moonleaf-queue-test"
    scope="cua:key:background"
    import os
    with Popen([sys.executable,"-u",str(Path(__file__).parent/"moonleaf-desk"/"relay.py")],
               stdin=PIPE,stdout=PIPE,text=True,env=dict(os.environ,HOME=tmp)) as proc:
        def exchange(msg):
            print(json.dumps(msg),file=proc.stdin,flush=True)
            return json.loads(proc.stdout.readline())
        def notify(data):
            state=exchange({})
            card=state["letters"][0]
            assert card["id"]==data["request_id"] and state["state"]["approval"]=="pending"
            assert exchange(dict(id=card["id"],digest=card["digest"],choice="session"))["changed"]
        with patch.object(module,"local",return_value=True),patch.object(gate,"_gateway_notify_cb",return_value=notify),patch.object(context,"_fire_approval_hook",side_effect=lambda hook,**kw:module.approval(**kw)):
            token=context.set_current_session_key(key)
            module.start("computer_use",dict(action="key"))
            result=gate._human_decision(gate._ACTION_GATE,command="Practice letter only",description="Mock action",
                pattern_key=scope,pattern_keys=[scope],session_key=key,approval_callback=None,
                is_cli=False,is_gateway=True,is_ask=False)
            assert result["approved"],result
            module.finish("computer_use",duration_ms=123,status="ok")
            data=exchange({})
            assert data["state"]["elapsed_ms"]==123 and data["state"]["count"]==1
            assert gate.is_approved(key,scope) and not gate.is_approved(key,"cua:key:foreground")
            assert exchange(dict(revoke=data["grants"][0]))["changed"]
            assert not gate.is_approved(key,scope)
            context.reset_current_session_key(token)
        proc.stdin.close()
print("PASS Hermes plugin loader, real gateway wait, relay, telemetry and session persistence")

