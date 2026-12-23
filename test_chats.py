"""Synthetic local chat fixture for test.cs. Only writes a new test file."""
from pathlib import Path
import sqlite3
import sys

if __name__ == "__main__":
    path = Path(sys.argv[1])
    path.touch(exist_ok=False)
    with sqlite3.connect(path) as db:
        db.executescript("""
            CREATE TABLE sessions (id, source, title, model, display_name, parent_session_id,
                hidden, archived, started_at, last_activity_at);
            CREATE TABLE messages (id INTEGER PRIMARY KEY, session_id, role, content,
                tool_calls, active, _compressed_summary, compacted);
        """)
        for i, key in enumerate(("first", "second'chat", "hidden", "archive", "tool", "oneshot", "child")):
            db.execute("""INSERT INTO sessions VALUES(?, ?, 'Moonleaf', NULL, NULL, ?, ?, ?, 1, ?)""",
                       (key, key if key in ("tool", "oneshot") else "gui",
                        "first" if key == "child" else None, key == "hidden", key == "archive", 50-i))
            db.execute("INSERT INTO messages VALUES(NULL, ?, 'assistant', ?, NULL, 1, 0, 0)", (key, key))
            db.execute("INSERT INTO messages VALUES(NULL, ?, 'assistant','summary', NULL, 1, 1, 0)", (key,))
            db.execute("INSERT INTO messages VALUES(NULL, ?, 'assistant','tool', '[{}]', 1, 0, 0)", (key,))
            db.execute("INSERT INTO messages VALUES(NULL, ?, 'user','new prompt', NULL, 1, 0, 0)", (key,))
