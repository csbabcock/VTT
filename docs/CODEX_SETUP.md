# Codex setup for VTT

Open Codex in this repository's root so it discovers `AGENTS.md` and `.agents/skills/`.
The root instructions link to the project's existing architecture and delivery plan.

## Unity 7 beta on Windows

Use the Editor in [ProjectVersion.txt](../ProjectSettings/ProjectVersion.txt).
The Windows player uses CoreCLR. For multiplayer checks use separate standalone
processes while testing this beta. Multiplayer Play Mode clones can cause
MSBuild to resolve Entities under `C:\PackageCache` on the next Editor launch.

If that happens, check the first line of `Assets/Assembly-CSharp.gen.csproj`
for a path through `Library\VP`. Close the project and its clones, then move
the project's `Library\VP` and `Library\MSBuild` directories intact to a
backup outside the project. The clone folders contain junctions to real
assets. Reopen the project and let Unity regenerate its build files.

## Blender and Unity on Windows

From the VTT root, ask Codex to use [Blender.ps1](../tools/Blender.ps1).
Run `Status` first. If disconnected, use `Open` to start a dedicated window.
An ordinary Blender window stays independent. Set `BLENDER_EXE` to override
automatic discovery under Program Files.

```powershell
./tools/Blender.ps1 Status
./tools/Blender.ps1 Open -File (Get-ChildItem Assets/Animations -Recurse -Filter UAL2.blend).FullName
./tools/Blender.ps1 Run -Code 'print(bpy.data.actions.keys())'
unity status --format json
```

Omit `-File` for a fresh scene. Use `Inspect -File <path>` for a separate
background read of a saved file. The [live script](../tools/BlenderLive.py)
accepts trusted Python through `%LOCALAPPDATA%\VTT\BlenderLive` with your
account's permissions. It stays active across file changes until you close
that window. Check the current file before editing. Embedded scripts are
disabled at launch. No network listener or permanent add-on is needed.

Live edits stay in Blender until saved or exported. For UAL2, Unity imports
the individual clips from the companion `Unity/UAL2.fbx`. Saving the source
does not update that FBX. Verify exports with Unity CLI using
`--project-path C:\VTT` and preserve existing asset metadata.

## Official Unity plugin

Install once per machine/account from a terminal:

```powershell
codex plugin marketplace add Unity-Technologies/unity-agent-plugin
codex plugin add unity@unity-agent-plugin
codex plugin list --marketplace unity-agent-plugin --json
```

Source: https://github.com/Unity-Technologies/unity-agent-plugin

The plugin supplies `using-unity`, an index of Unity's maintained skills for UI,
multiplayer, rendering, packages, builds, and other Unity work. Read its relevant
guidance while preserving VTT's architecture and task scope. Installation is personal;
cloning this repository does not install the plugin on a teammate's machine.
Start a new Codex session if a running session does not show the installed plugin.

## Repository skills

- `unity-cli`: existing Unity CLI workflows.
- `unity-pipeline`: existing connected Editor workflows.
- `vtt-check-in`: VTT progress, architecture, and next-task review.

Example prompt: `Use $vtt-check-in to review this project and recommend the next small first-playable task.`

Keep custom VTT guidance separate from upstream Unity skills so upstream updates do
not overwrite project rules. The existing CLI/Pipeline skill copies are preserved;
the plugin also contains CLI guidance, so avoid loading both copies unnecessarily.
No general-purpose skill catalog is required for this project.

## Editor connection and tests

Run these commands from the repository root:

```powershell
unity --version
unity status --format json
```

`Packages/manifest.json` already includes `com.unity.pipeline`. Open this project
in the editor version recorded in `ProjectSettings/ProjectVersion.txt`, allow
imports/compilation to finish, and check status again. A missing connection is not
proof that the package is absent; inspect compile errors and Pipeline status before
changing packages. Target this project's absolute path on live Editor commands.

With the project closed in Unity, run EditMode tests using:

```powershell
New-Item -ItemType Directory -Force -Path Logs | Out-Null
unity test . --mode EditMode --output ./Logs/editmode-results.xml --timeout 600 --format json
```

The CLI reads the pinned editor version from the project. Do not add `--allow-install`
or change versions merely to make a test command run. With the project already open,
use **Window > General > Test Runner > Edit Mode**, or the available connected test
tooling. Inspect the actual report: launch/compile failures are not failed assertions,
and successful EditMode tests do not prove host/client synchronization or UI behavior.

## Setup verification (2026-12-09)

- Official Unity plugin installed: `unity@unity-agent-plugin`, version `0.1.10-beta`.
- Unity CLI updated from `1.1.0` to `1.3.0`; project editor/packages unchanged by this setup.
- No connected Pipeline Editor instance was detected during setup.
- Gameplay tests/builds were not run for these instruction and skill changes.
