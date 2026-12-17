"""Strict subset of native run_steps. No arbitrary driver argument forwarding."""
import json

TOOLS = {"press_key":"key", "hotkey":"key", "type_text":"type", "click":"click",
         "double_click":"double_click", "right_click":"right_click", "scroll":"scroll",
         "set_value":"set_value"}
SCHEMA = dict(name="computer_use_run_steps", description=(
    "Run 1-16 short actions on the last computer_use capture. Supply its pid and window_id. "
    "Each step is {tool,args}. Use press_key {key}, hotkey {keys:[modifier,key]}, type_text {text}, "
    "click/double_click/right_click {element}, set_value {element,value}, scroll {direction,amount}. "
    "Use captured element numbers. Stops on failure. Re-capture before retrying. Never replay blindly."),
    parameters=dict(type="object",additionalProperties=False,required=["pid","window_id","steps"],
    properties=dict(pid=dict(type="integer"),window_id=dict(type="integer"),
        steps=dict(type="array",minItems=1,maxItems=16,items=dict(type="object",
            required=["tool","args"],additionalProperties=False,properties=dict(
                tool=dict(type="string",enum=list(TOOLS)),args=dict(type="object")))),
        delivery_mode=dict(type="string",enum=["background","foreground"]),
        foreground_fallback=dict(type="boolean"),observe=dict(type="boolean"))))

def require(ok, message="Invalid batch arguments"):
    if not ok:
        raise ValueError(message)

def prepare(args, backend, facade):
    require(type(args) is dict and args.keys() <= SCHEMA["parameters"]["properties"].keys())
    target = backend._last_target or {}
    for k in ("pid","window_id"):
        require(type(args.get(k)) is int and args[k]>0 and args[k]==target.get(k),
                "input_target_mismatch: capture that window first")
    steps = args.get("steps")
    require(type(steps) is list and 1 <= len(steps) <= 16)
    mode = args.get("delivery_mode","background")
    fallback = args.get("foreground_fallback",False)
    require(mode in ("background","foreground") and type(fallback) is bool
            and type(args.get("observe",False)) is bool)
    wire = dict(pid=args["pid"],window_id=args["window_id"],steps=[],
                delivery_mode=mode,foreground_fallback=fallback)
    if args.get("observe"):
        wire["observe"] = {"include_screenshot":False}
    checks = []
    for step in steps:
        require(type(step) is dict and set(step)=={"tool","args"})
        name, a = step["tool"], step["args"]
        require(name in TOOLS and type(a) is dict)
        action = TOOLS[name]
        native = a.copy()
        view = a.copy()
        if action=="key":
            keys = a.get("keys") if name=="hotkey" else [a.get("key")]
            require(set(a)==({"keys"} if name=="hotkey" else {"key"}) and type(keys) is list
                    and (2<=len(keys)<=5 if name=="hotkey" else len(keys)==1))
            require(all(type(k) is str and k.isascii() and k.isalnum() and len(k)<=24 for k in keys))
            require(all(k.lower() in ("cmd","ctrl","shift","option","alt","command","control") for k in keys[:-1]))
            view = {"keys":"+".join(keys)}
        elif action=="type":
            require(set(a)=={"text"} and type(a["text"]) is str and 0<len(a["text"])<=4096)
        elif action=="scroll":
            require(set(a)=={"direction","amount"} and a["direction"] in ("up","down","left","right")
                    and type(a["amount"]) is int and 1<=a["amount"]<=50)
        else:
            if action=="set_value":
                require(set(a)=={"element","value"} and type(a["value"]) is str and len(a["value"])<=4096)
            else:
                require(set(a)=={"element"})
            idx = native.pop("element")
            require(type(idx) is int and backend._snapshot_tokens.get(idx),"Stale element: capture again")
            native["element_token"] = backend._snapshot_tokens[idx]
        for delivery in (["background","foreground"] if fallback and mode=="background" else [mode]):
            item = dict(view,delivery_mode=delivery)
            blocked = facade._reject_unsafe(action,item)
            require(not blocked,blocked)
            checks.append((action,item))
        wire["steps"].append(dict(tool=name,args=native))
    return wire,checks

def execute(args, **kw):
    from bots.desktop import lease
    from tools.computer_use import tool
    from tools.computer_use.cua_backend import CuaDriverBackend
    from tools.user_device.binding import device_task_for
    try:
        sid = kw.get("session_id")
        require(sid and not device_task_for(kw.get("task_id")), "Requires a local captured session")
        admitted = lease.assert_agent_may_act()
        if admitted is not None:
            from bots.desktop.runtime import ensure_started_for_tool
            ensure_started_for_tool()
        def fence():
            lease.assert_agent_may_act()
            require(admitted is None or lease.get().epoch==admitted.epoch,"Human takeover: result discarded")
        with tool._backend_for_call(sid) as backend:
            require(isinstance(backend,CuaDriverBackend) and backend._session._has_tool("run_steps"),
                    "unsupported: requires Cua run_steps")
            require(backend._session._started and not backend._session._timeout_suspect,
                    "Capture again after a driver interruption")
            wire,checks = prepare(args,backend,tool)
            for action,item in checks:
                fence()
                denied = tool._request_approval(action,item)
                if denied:
                    return denied
            fence()
            try:
                result = backend.call_tool("run_steps",wire,timeout=70)
            finally:
                backend._snapshot_tokens.clear()
                fence()
            return json.dumps(result)
    except ValueError as exc:
        return json.dumps(dict(ok=False,error=str(exc)))
    except lease.HumanHasControl:
        return json.dumps(dict(ok=False,error="human_has_control"))
    except Exception:
        return json.dumps(dict(ok=False,error="Batch unavailable or interrupted. Inspect state before continuing."))
