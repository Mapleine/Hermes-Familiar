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
        db.executescript("""
            ALTER TABLE sessions ADD COLUMN model_config;
            ALTER TABLE sessions ADD COLUMN cache_read_tokens;
            ALTER TABLE sessions ADD COLUMN input_tokens;
            ALTER TABLE sessions ADD COLUMN output_tokens;
            UPDATE sessions SET model='deepseek-v4.1-flash', model_config='{"_usage_anchor":{"prompt_tokens":192934},"_context_route":{"context_length":1000000}}',
                cache_read_tokens=61295616,input_tokens=2020021,output_tokens=441341 WHERE id='first';
        """)
