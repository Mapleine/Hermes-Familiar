"""Windows owner console. Only SSH carries approval data. Nothing is logged."""
import base64, json, queue, subprocess, threading, time, tkinter as tk
from pathlib import Path
from tkinter import ttk
import runpy

import re
import sys

plugin = Path(__file__).resolve().parent / "moonleaf-cues"
cues = runpy.run_path(str(plugin / "__init__.py"))
opening = cues["_library_running"]
signal = cues["signal"]


def command(target, identity=None):
    if not re.fullmatch(r"[a-zA-Z0-9_][a-zA-Z0-9_.@-]{0,254}", target):
        raise ValueError("Use an existing SSH alias or user@host")
    key = ["-o", "IdentitiesOnly=yes", "-i", str(identity)] if identity else []
    return ["ssh", "-T", "-o", "BatchMode=yes", "-o", "StrictHostKeyChecking=yes",
            "-o", "ClearAllForwardings=yes", "-o", "ForwardAgent=no",
            "-o", "ServerAliveInterval=5", "-o", "ServerAliveCountMax=2",
            "-o", "ConnectTimeout=6", *key, target,
            "python3 -u ~/.hermes/plugins/moonleaf-desk/relay.py"]


outbox = queue.Queue()
inbox = queue.Queue()
stop = threading.Event()


def connected(proc, token):
    # The GUI may close, or Familiar may quit while the SSH read is blocked.
    done = threading.Event()
    def watch():
        while not done.wait(.2):
            if stop.is_set() or opening() != token:
                if proc.poll() is None:
                    proc.terminate()
                return
    threading.Thread(target=watch, daemon=True).start()
    try:
        while not stop.is_set() and opening() == token:
            try:
                source, msg = outbox.get(timeout=.45)
                if source != token:
                    continue
            except queue.Empty:
                msg = {}
            if opening() != token or stop.is_set():
                break
            proc.stdin.write(json.dumps(msg).encode() + b"\n")
            proc.stdin.flush()
            reply = proc.stdout.readline(1048577)
            if not reply.endswith(b"\n") or len(reply) > 1048576:
                raise ConnectionError()
            data = json.loads(reply)
            if not isinstance(data, dict):
                raise ValueError()
            inbox.put((token, data))
    finally:
        done.set()
        if proc.poll() is None:
            proc.terminate()


def connect(cmd):
    while not stop.is_set():
        token = opening()
        if not token:
            stop.wait(.4)
            continue
        try:
            with subprocess.Popen(cmd, stdin=-1, stdout=-1, stderr=subprocess.DEVNULL,
                                  creationflags=subprocess.CREATE_NO_WINDOW) as proc:
                connected(proc, token)
        except (OSError, ValueError):
            inbox.put((token, {"offline": True}))
            stop.wait(4)


def letter(card):
    scope=card["scope"]
    reason=card["reason"]+"\n"+scope+"   /   "+card["session"]
    if card["allowed"]:
        reason+="\nThis session permits this action and delivery mode across windows until revoked or the session ends."
    lines=[card["id"].encode(),card["digest"].encode(),str(card["seconds"]).encode()]
    lines.extend(base64.b64encode(v.encode()) for v in (card["command"],reason,"Mac • "+scope))
    p=subprocess.Popen([str(plugin/"MoonleafLetter.exe"),"--letter-session" if card["allowed"] else "--letter"],
                       stdin=-1,stdout=-1,creationflags=subprocess.CREATE_NO_WINDOW)
    p.stdin.write(b"\n".join(lines)+b"\n")
    p.stdin.close()
    return p

def run(cmd):
    window=tk.Tk()
    window.title("Moonleaf  ·  Mac letters")
    window.configure(bg="#281d35")
    window.resizable(False,False)
    def label(text,size=10,color="#ffeac7"):
        item=tk.Label(window,text=text,font=("Segoe UI",size),fg=color,bg="#281d35")
        item.pack(anchor="w",padx=18,pady=4)
        return item
    label("✦   Moonleaf   /   Session permissions",14,"#ffcd7b")
    status=label("Waiting for Familiar…")
    telemetry=label("Waiting for computer use",10,"#96e6d4")
    label("Session ID                  Action and delivery mode")
    box=tk.Listbox(window,width=54,height=5,font=("Consolas",10),bg="#392941",fg="#ffeac7",
                   selectbackground="#195955",relief="flat",exportselection=False)
    box.pack(padx=18,pady=4)
    rows=[]
    token = None
    def revoke():
        if token and opening() == token and box.curselection():
            outbox.put((token, dict(revoke=rows[box.curselection()[0]])))
    ttk.Button(window,text="Revoke selected grant",command=revoke).pack(pady=10)
    current=None
    shown=set()
    prior=()
    sent=0
    def poll():
        nonlocal current,prior,sent,token
        active = opening()
        if active != token:
            if current and current[1].poll() is None:
                current[1].terminate()
            current = None
            token = active
            shown.clear()
            rows.clear()
            box.delete(0,tk.END)
            prior = ()
            cues["child_stopped"](child_session_id="mac-desk")
            status["text"] = "Connecting…" if token else "Disconnected · open Familiar to resume"
            telemetry["text"] = ""
            if token:
                signal("Traveling")
        while not inbox.empty():
            source, data = inbox.get()
            if not token or source != token or token != opening():
                continue
            if data.get("delegating"):
                cues["child_started"](child_session_id="mac-desk")
            else:
                cues["child_stopped"](child_session_id="mac-desk")
            status["text"]=("SSH disconnected · retrying" if data.get("offline") else
                "Connected · waiting for gateway activity" if data.get("waiting") else
                "Mac desk   ·   "+str(len(data["letters"]))+" pending")
            if rows!=data.get("grants",[]):
                rows[:]=data.get("grants",[])
                box.delete(0,tk.END)
                for tag,scope in rows: box.insert(tk.END," "+tag+"    "+scope)
            state=data.get("state")
            if state and state.get("mood") not in (None,"Delegating"):
                if "backend" in state:
                    telemetry["text"]=f'{state["backend"]}   ·   {state["count"]} requested   ·   {state["elapsed_ms"]} ms   ·   {state["approval"]}'
                cue=(state["mood"],state.get("stamp"))
                if cue!=prior or data["running"] and time.monotonic()-sent>1.5:
                    if data["running"] or cue[0]=="Error":
                        signal(cue[0])
                    elif time.time_ns()-state["stamp"]<3000000000:
                        signal(state["activity"])
                    prior=cue
                    sent=time.monotonic()
            cards={c["id"]:c for c in data.get("letters",[])}
            shown.intersection_update(cards)
            if current:
                card,p=current
                if card["id"] not in cards:
                    if p.poll() is None: p.terminate()
                    current=None
                elif p.poll() is not None:
                    reply=p.stdout.read().rstrip(b"\r\n")
                    for choice in ("once","deny","session"):
                        if p.returncode==0 and reply==f'{card["id"]} {card["digest"]} {choice}'.encode():
                            outbox.put((token,dict(id=card["id"],digest=card["digest"],choice=choice)))
                    current=None
            if current is None:
                for key,card in cards.items():
                    if key not in shown:
                        shown.add(key)
                        try: current=(card,letter(card))
                        except OSError: status["text"]="Helper unavailable · review in Hermes"
                        break
        window.after(100,poll)
    threading.Thread(target=connect,args=(cmd,),daemon=True).start()
    poll()
    window.mainloop()
    stop.set()
    cues["child_stopped"](child_session_id="mac-desk")
    if current and current[1].poll() is None: current[1].terminate()

if __name__=="__main__":
    if len(sys.argv) not in (2, 3):
        sys.exit("Usage: python optional/MacDesk.py your-ssh-alias [identity-file]")
    run(command(*sys.argv[1:]))
