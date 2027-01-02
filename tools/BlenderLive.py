"""Session-only Blender bridge. Run via Blender.ps1 Open."""
import contextlib
import io
import json
import os
from pathlib import Path
import sys
import traceback

import bpy


def describe():
    scene = bpy.context.scene
    return dict(version=bpy.app.version_string, file=bpy.data.filepath,
                scene=scene.name, frame=scene.frame_current,
                objects=len(scene.objects), actions=len(bpy.data.actions),
                selected=[o.name for o in bpy.context.selected_objects])


def start(folder):
    def poll():
        for request in folder.glob("*.request"):
            running = request.with_suffix(".running")
            try:
                request.rename(running)
            except FileNotFoundError:
                continue
            stream = io.StringIO()
            try:
                code = running.read_text(encoding="utf-8-sig")
                with contextlib.redirect_stdout(stream):
                    exec(compile(code, "<Codex>", "exec"), {"bpy": bpy, "describe": describe})
                result = dict(output=stream.getvalue(), state=describe())
            except BaseException:
                result = dict(output=stream.getvalue(), error=traceback.format_exc())
            finally:
                running.unlink(missing_ok=True)
            temp = request.with_suffix(".tmp")
            temp.write_text(json.dumps(result), encoding="utf-8")
            temp.replace(request.with_suffix(".reply"))
            break
        return 0.2

    bpy.app.timers.register(poll, persistent=True)
    (folder / "pid").write_text(str(os.getpid()), encoding="ascii")


start(Path(sys.argv[sys.argv.index("--") + 1]))
