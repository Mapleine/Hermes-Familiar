"""Local interactive Hermes gateway only. The owner connects over SSH."""
import re
import hashlib, json, os, socket, threading, time
from pathlib import Path
from collections import OrderedDict

home = Path.home()/".hermes"/"moonleaf-desk"
guard = threading.RLock()
sessions = OrderedDict()
active = OrderedDict()
children = set()
last = {}
server = None

def serve(listener):
    while True:
        conn,_ = listener.accept()
        with conn:
            conn.settimeout(2)
            try:
                with conn.makefile("rb") as source:
                    for line in source:
                        response = exchange(json.loads(line))
                        conn.sendall(json.dumps(response).encode()+b"\n")
            except (OSError, ValueError, KeyError):
                pass

def ensure_server():
    global server
    if server is not None:
        return
    home.mkdir(mode=0o700,exist_ok=True)
    st = home.lstat()
    if home.is_symlink() or st.st_uid!=os.getuid() or st.st_mode & 0o077:
        raise PermissionError("Private directory required")
    path = home/f"{os.getpid()}.sock"
    path.unlink(missing_ok=True)
    listener = socket.socket(socket.AF_UNIX)
    listener.bind(str(path))
    listener.listen(2)
    server = listener
    threading.Thread(target=serve,args=(listener,),daemon=True).start()

def remember(key):
    from approval import gate
    if not key or key=="default":
        return
    tag = hashlib.sha256(key.encode()).hexdigest()[:12]
    with guard:
        ensure_server()
        sessions[tag] = (key,gate._session_grant_key(key))
        sessions.move_to_end(tag)
        if len(sessions)>64:
            sessions.popitem(last=False)

def exchange(msg):
    from approval import gate
    with guard:
        known = dict(sessions)
        state = dict(last)
        running = list(active.values())
        delegating = bool(children)
    letters, grants = [], []
    changed = False
    for tag,(key,grant_key) in known.items():
        with gate._lock:
            scopes = gate._session_approved.get(grant_key,set())
            for scope in sorted(scopes):
                if not scope.startswith("cua:"):
                    continue
                row = [tag,scope]
                if msg.get("revoke")==row:
                    scopes.discard(scope)
                    changed = True
                else:
                    grants.append(row)
            for data in gate.list_gateway_approvals(key):
                scope = data.get("pattern_key","")
                if (not scope.startswith("cua:") or not data.get("command")
                    or data.get("pattern_keys",[scope]) != [scope]):
                    continue
                card = dict(id=data["request_id"],scope=scope,session=tag,
                    command=data["command"],reason=data.get("description",""),
                    allowed=data.get("allow_session") is True,
                    seconds=min(300,int(data.get("timeout_s") or 60)))
                card["digest"] = hashlib.sha256(json.dumps(card,sort_keys=True).encode()).hexdigest()
                choice = msg.get("choice")
                if (msg.get("id")==card["id"] and msg.get("digest")==card["digest"]
                    and (choice in ("once","deny") or choice=="session" and card["allowed"])):
                    changed = bool(gate.resolve_gateway_approval(key,choice,request_id=card["id"]))
                else:
                    letters.append(card)
    now = time.monotonic()
    running = [v for v in running if now-v["start"]<600]
    if running:
        state = dict(running[-1])
        state["elapsed_ms"] = int((now-state.pop("start"))*1000)
        if letters:
            state.update(mood="Permission",approval="pending")
        elif state["mood"] != "Traveling" and state["elapsed_ms"]>1800:
            state["mood"]="Processing"
    if delegating and not letters:
        state = dict(mood="Delegating")
    return dict(letters=letters,grants=grants,state=state,changed=changed,
                delegating=delegating,running=bool(running) or delegating)

def local():
    from approval import context
    from gateway.hosted_room_execution_policy import profile_routed
    return context.is_local_interactive_session() and not profile_routed()

def travel(tool_name, args):
    name = str(tool_name).lower()[:150]
    if re.search(r"(?:^|[_.:-])(?:ssh|scp|sftp|rsync|network|remote_exec|remote_shell|port_forward|tunnel)(?:$|[_.:-])", name):
        return "Traveling"
    if name in {"terminal", "shell", "bash", "powershell", "execute_code"}:
        command = str(args.get("command") or args.get("code") or "")[:4096]
        if re.search(r"(?:^|[\n;&|])\s*(?:sudo\s+)?(?:[\w:./\\-]+[/\\])?(?:ssh|scp|sftp|rsync|ping|traceroute|tracert|test-netconnection|nslookup|dig|sshuttle|mosh|sshfs|git\s+(?:push|fetch|pull))(?:\.exe)?(?=\s|$)", command, re.I):
            return "Traveling"

def start(tool_name="",args=None,tool_call_id="",session_id="",**kw):
    if travel(tool_name, args if isinstance(args, dict) else {}):
        if local():
            with guard:
                ensure_server()
                if len(active)>=128:
                    active.popitem(last=False)
                active[(session_id,tool_call_id)] = dict(start=time.monotonic(),mood="Traveling")
        return
    if tool_name not in ("computer_use","computer_use_run_steps") or not local():
        return
    from approval import context
    from plugins.computer_use import configured_backend_name
    remember(context.get_current_session_key())
    args = args or {}
    action = args.get("action","run_steps")
    mood = "Typing" if action in ("type","key","set_value") else "Processing" if action in (
        "capture","list_windows","list_apps","wait") else "Pointer"
    from approval import gate
    scope = "cua:"+str(action)+":"+str(args.get("delivery_mode") or "background")
    grant = gate._approval_scope(context.get_current_session_key(),scope) if action!="run_steps" else None
    with guard:
        ensure_server()
        if len(active)>=128:
            active.popitem(last=False)
        active[(session_id,tool_call_id)] = dict(start=time.monotonic(),mood=mood,
            backend=configured_backend_name(),count=len(args.get("steps") or []) if tool_name.endswith("steps") else 1,
            approval=grant or "no prompt")

def approval(session_key="",pattern_key="",session_id="",tool_call_id="",choice=None,**kw):
    if not pattern_key.startswith("cua:") or not local():
        return
    remember(session_key)
    with guard:
        item = active.get((session_id,tool_call_id))
        if item is not None:
            item["approval"] = choice or "pending"

def finish(tool_name="",session_id="",tool_call_id="",duration_ms=0,status="",**kw):
    with guard:
        item = active.pop((session_id,tool_call_id),None)
        if item:
            item.pop("start")
            last.clear()
            last.update(item,elapsed_ms=duration_ms,activity=item["mood"],mood="Complete" if status=="ok" else "Error",
                        stamp=time.time_ns())

def child_started(child_session_id=None, **kw):
    if not local():
        return
    with guard:
        ensure_server()
        children.add(child_session_id)

def child_stopped(child_session_id=None, **kw):
    with guard:
        children.discard(child_session_id)

def register(ctx):
    ctx.register_hook("subagent_start", child_started)
    ctx.register_hook("subagent_stop", child_stopped)
    ctx.register_hook("on_tool_start",start)
    ctx.register_hook("post_tool_call",finish)
    ctx.register_hook("pre_approval_request",approval)
    ctx.register_hook("post_approval_response",approval)
    if (home/"enable-batch").is_file():
        from .batch import SCHEMA,execute
        ctx.register_tool(name=SCHEMA["name"],toolset="computer_use",schema=SCHEMA,handler=execute)
