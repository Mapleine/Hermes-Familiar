"""Run with the Hermes Python environment and its workspace on PYTHONPATH.
Uses real in-memory Hermes waiters and a test RPC adapter. No network or profile access.
"""
import asyncio
import base64
from concurrent.futures import ThreadPoolExecutor
import json
import os
from pathlib import Path
import runpy
import tempfile
import threading
from types import SimpleNamespace
from unittest.mock import patch

temp = tempfile.TemporaryDirectory(dir=Path.cwd())
os.environ["HERMES_HOME"] = temp.name
from approval import clarify_gateway as gateway
from gateway import session_server_requests as server, session_prompt_hooks as hooks
from gateway.session_pending_controls import PendingControls
from tools.clarify_tool import _normalize_questions, _result

plugin = runpy.run_path("optional/moonleaf-cues/__init__.py")
for kind in ["sudo", "secret", "approval", "vault.code", "vault.unlock_prompt"]:
    plugin["prompt"](kind=kind,session_id="practice",prompt_id="sample",params={"question":"Test?"})
assert not plugin["_open"]
events = SimpleNamespace(lock=threading.RLock(), publish=lambda *a,**kw:None)
controls = PendingControls(events)
sid, pid = "practice", "test-1"
generation=7

class Client:
    async def rpc(self, method, **params):
        if method=="session.resume":
            assert params==dict(session_id=sid,omit_messages=True)
            return dict(session_id=sid,execution_generation=generation,
                        prompts=controls.snapshot(sid,generation),open_requests=server.open_requests(events,sid))
        if method=="clarify.respond":
            assert params["session_id"]==sid and params["execution_generation"]==generation
            return controls.respond(sid,generation,params["prompt_id"],{"answer":params["answer"]},kind="clarify")
        if method=="approval.respond":
            assert params["session_id"] == sid and params["execution_generation"] == generation
            return controls.respond(sid, generation, params["prompt_id"], {"choice":params["choice"]})
        assert method=="clarify.lock"
        remaining=server.lock_answer(**params, session_ok=lambda s,e:s==sid and e is events)
        return dict(status="ok" if remaining is not None else "expired", remaining=remaining)

def deliver(key,pages,answers):
    return asyncio.run(plugin["_deliver"](Client(),key,pages,answers))

nonce = "a"*32
opened=[]
def capture(name, authority, payload):
    if name==hooks.OPENED:
        opened.append(payload)
        ready.set()

ready=threading.Event()
with patch.object(hooks,"_enqueue",capture):
    entry=gateway.register(pid,sid,"Paint which sky?",["Day (Recommended)","Night"],authority={})
    # Avoid loading the entire messaging gateway for its one-line display filter.
    import sys
    from agent.redact import redact_approval_display
    with patch.dict(sys.modules,{"gateway.run":SimpleNamespace(_redact_approval_command=lambda s:redact_approval_display(s,force=True))}):
        controls.register_clarify(sid,generation,entry)
    hooks.control_opened(None,sid,controls,pid)
    packet=opened.pop()
    pages=plugin["_pages"](hooks._redacted(packet["params"]))
    for raw in ["wrong\npick 1\n",nonce+"\npick 3\n",nonce+"\npick 0\n",nonce+"\ntext \n",nonce+"\npick 4\n",nonce+"\nonce\n"]:
        try:
            plugin["_answers"](raw.encode(),nonce,pages)
        except ValueError:
            continue
        raise AssertionError(raw)
    reply=plugin["_answers"]((nonce+"\npick 2\n").encode(),nonce,pages)
    assert not deliver((sid,pid,6),pages,reply)
    assert not deliver((sid,"another-id",7),pages,reply)
    assert deliver((sid,pid,7),pages,reply)
    assert not deliver((sid,pid,7),pages,reply)
    assert gateway.wait_for_response(pid,1)=="Night"
    print("PASS real single-question waiter, stale ID, generation mismatch, malformed data and duplicate submission")

    ready.clear()
    transport=object()
    events.fanout=SimpleNamespace(transports=lambda:[transport],write=lambda frame:None)
    questions,_=_normalize_questions([{"question":"Include?", "choices":["Cat","Flower","Sun"],"multi_select":True},{"question":"Title?"}])
    with ThreadPoolExecutor(max_workers=1) as pool:
        future=pool.submit(server.ask_viewer_result,events,sid,"clarify",{"questions":questions},timeout=5,qids=["q0","q1"])
        assert ready.wait(3)
        packet=opened.pop()
        key=(sid,packet["prompt_id"],None)
        pages=plugin["_pages"](hooks._redacted(packet["params"]))
        raw=(nonce+"\npick 5\ntext ").encode()+base64.b64encode("月と星".encode())+b"\n"
        answers=plugin["_answers"](raw,nonce,pages)
        assert deliver(key,pages,answers)
        actual=json.loads(_result(questions,future.result()))
        assert actual["outcome"]=="submitted" and [q["user_response"] for q in actual["responses"]]==[["Cat","Sun"],"月と星"],actual
        assert not deliver(key,pages,answers)
        print("PASS real batch waiter, multi-select and Unicode typed reply through Hermes result assembly")
# Real prompt hooks and native pending controls. Only the final in-memory
# receiver is synthetic. No tool executes and no running gateway is contacted.
import time
for folder in ("optional", "macos/optional"):
    cues = runpy.run_path(folder+"/moonleaf-cues/__init__.py")
    for choice in ("once", "session", "deny"):
        pid = "test-" + choice
        key = (sid, pid, generation)
        received = []
        data = dict(command="<example> (plugin approval rule)", description="Practice 月", request_id=pid,
                    allow_session=choice!="once", smart_denied=choice=="deny",
                    allow_permanent=False, runs_on="local", why="Test")
        with patch.dict(sys.modules, {"gateway.run":SimpleNamespace(_redact_approval_command=lambda s:s)}):
            controls.register(sid, "test", generation, data, timeout_s=60, created_at=time.time(),
                              deadline_at=time.time()+60)
        controls.remote_responders[pid] = lambda *args:received.append(args)
        with patch.object(hooks, "_enqueue", capture):
            hooks.control_opened(None,sid,controls,pid)
        event = opened.pop()
        card = event["params"] = hooks._redacted(event["params"])
        ns = cues["prompt"].__globals__
        with patch.dict(ns, {"_library_running":lambda:1}), patch("threading.Thread") as thread, \
             patch("approval.context._get_approval_transport_config", return_value=("moonleaf","builtin")):
            cues["prompt"](**event)
            cues["prompt"](**event)
            thread.assert_called_once()
            args = thread.call_args.kwargs["args"]
            assert args[1] == key and args[3] == card and args[-1] is True
            # Exercise the exact helper switch, not just the final RPC. Settle
            # the synthetic prompt while the helper is waiting for an answer.
            with patch.object(Path, "is_file", return_value=True), \
                 patch("subprocess.CREATE_NO_WINDOW", 0, create=True), patch("subprocess.Popen") as spawn:
                child = spawn.return_value.__enter__.return_value
                child.poll.return_value = None
                def withdraw(*args, **kwargs):
                    cues["settled"](**event)
                    return b"", None
                child.communicate.side_effect = withdraw
                cues["_ask"](*args[1:])
                spawn.assert_called_once()
                assert spawn.call_args.args[0][1] == ("--letter-session" if choice=="session" else "--letter")
                child.kill.assert_called_once()
                assert args[2].is_set() and not cues["_open"]
        def approve(card=card, key=key, answer=choice, live=True):
            # Keep settlement in this fixture too, out of Hermes' plugin thread.
            with patch.object(hooks, "_enqueue", capture):
                return asyncio.run(cues["_approve"](Client(),key,card,answer,lambda:live))
        for bad in (dict(jobs=[]), dict(edit={}), dict(kind="secret"), dict(choices=["always"])):
            try:
                cues["_approval_packet"]({**card, **bad}, 45)
            except ValueError:
                continue
            raise AssertionError(bad)
        assert not approve(answer="always") and not approve(live=False)
        assert not approve(key=(sid,pid,6)) and not approve(key=(sid,"wrong",7))
        assert not approve(card=dict(card,command="changed"))
        if choice!="session":
            assert not approve(answer="session")
        else:
            # An identical command can be waiting for a different, one-run decision.
            other = dict(data, request_id="test-parallel", allow_session=False)
            with patch.dict(sys.modules, {"gateway.run":SimpleNamespace(_redact_approval_command=lambda s:s)}):
                peer = controls.register(sid, "test", generation, other)
            controls.remote_responders[peer["prompt_id"]] = lambda *args:received.append(args)
            other_key = (sid, peer["prompt_id"], generation)
            assert not approve(key=other_key) and not approve(card=peer, key=other_key)
        assert not received and approve() and not approve()
        assert received==[("approval",pid,choice)]
        if choice=="session":
            assert approve(card=peer,key=other_key,answer="deny")
            assert received[-1]==("approval",peer["prompt_id"],"deny")
    print("PASS", folder, "gateway hooks, exact live approval binding, replay, stale, restricted and withdrawn cards")
temp.cleanup()
