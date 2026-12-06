# NeonGravityPlayground

An interactive neon physics sandbox built in Unity, targeting desktop browsers
and immersive WebXR experiences on Meta Quest 3.

## Overview & Live Quest 3 WebXR Link

**Quest Browser / GitHub Pages URL:**
[https://deb-ui.github.io/NeonGravityPlayground/](https://deb-ui.github.io/NeonGravityPlayground/)

The playground features a dark 16-by-16 arena, glowing cyan boundaries, and a
central GravityCore. Spawn neon orbs, pull them into an orbital gravity vortex,
and scatter them with an explosion impulse. URP emission, bloom, and trails make
the physics easy to follow.

To try a deployed WebXR build on Quest 3:

1. Put on your headset and open **Meta Quest Browser**.
2. Navigate to the HTTPS URL above and wait for the Unity WebGL player to load.
3. Select **Enter VR** and allow any browser permission prompt.
4. Test in a clear play area and report bugs, frame-rate issues, or discomfort.

**Current status:** The desktop sandbox is implemented. WebXR packages, XR
settings, and WebGL templates are configured, but the checked-in scene does not
yet contain a WebXR player rig or VR locomotion/controller bindings. The URL is
the deployment destination; availability and immersive functionality depend on
the deployed build. If **Enter VR** is unavailable, check the browser's WebXR
support and whether the deployed build includes the rig.

## Tech Stack & Architecture

| Technology | Role |
| --- | --- |
| **Unity 6 LTS / URP** | Scene authoring, physics, lighting, emissive materials, and bloom; pinned to editor **6000.3.30f1**. |
| **De-Panther WebXR Export** | WebXR browser integration, with the companion interactions package and project WebGL templates. |
| **Unity Input System** | Desktop mouse/keyboard input through `Mouse.current` and `Keyboard.current`; intended foundation for VR input integration. |
| **GitHub Actions + GameCI** | Intended automated Unity WebGL build and deployment to GitHub Pages. No Actions workflow is currently checked into this repository. |
| **Human-in-the-loop orchestration** | [AGENTS.md](./AGENTS.md) defines the development/review gates; [PROGRESS.md](./PROGRESS.md) records build milestones and Quest feedback. |

### Project layout

- [MainPlayground.unity](./Assets/Scenes/MainPlayground.unity): arena, colliders,
  GravityCore and its point light, camera, global volume, and GameManager.
- [GravityPlaygroundController.cs](./Assets/Scripts/GravityPlaygroundController.cs):
  spawning, orbital forces, scattering, and camera controls.
- [Materials](./Assets/Materials/): URP arena/core materials and the independent
  playground post-processing profile.
- [WebGLTemplates](./Assets/WebGLTemplates/): WebXR browser player templates.
- [XR](./Assets/XR/): WebXR loader and XR settings.
- [Packages](./Packages/) and [ProjectSettings](./ProjectSettings/): dependencies
  and reproducible editor/player configuration.

Input is read in `Update`; continuous vortex forces are applied in
`FixedUpdate`. Spawned orbs have a Rigidbody, SphereCollider, TrailRenderer, and
random neon emissive material. Runtime materials are shared and released on
controller destruction; orbs that fall below the arena are removed.

## MCP Development Pipeline

The Model Context Protocol (MCP) servers connect an AI-assisted development
workflow to real tools:

| MCP server | Responsibility |
| --- | --- |
| **context7** | Consult current Unity Input System, URP, and WebXR API documentation before implementing integrations. |
| **unityMCP** | Create and inspect scene objects, materials, scripts, colliders, lighting, and player rigs; save scenes and inspect the Unity Console. |
| **github** | Inspect repository and deployment state and monitor GitHub Actions runs/logs; Git staging, commits, and pushes run through the terminal. |
| **playwright** | Load a running WebGL preview, exercise browser interactions, and inspect browser console exceptions. |

The intended loop is **Build -> Verify -> Commit & Push -> Quest Review**:

1. **Build:** research APIs with context7, implement with unityMCP, save
   [MainPlayground.unity](./Assets/Scenes/MainPlayground.unity), and include it in
   the build scene list.
2. **Verify:** resolve Unity compiler errors/warnings, check rig references,
   colliders, and lighting, then test a running browser preview with playwright.
3. **Commit & Push:** update [PROGRESS.md](./PROGRESS.md), commit source and
   configuration changes, and push to `origin main`. Once configured, GameCI
   builds WebGL and deploys it to GitHub Pages; github MCP checks the outcome.
4. **Quest Review:** after successful deployment, stop code changes and share
   the URL, changelog, and playtest checklist. A human tests **Enter VR**,
   interactions, performance, and comfort before the next iteration.

Browser automation does not replace an in-headset Quest comfort review. See
[AGENTS.md](./AGENTS.md) for the full orchestration policy.

## Controls

### Meta Quest 3 VR controls

The following are the **planned VR interaction model**, not currently implemented
bindings in the checked-in scene:

| Input | Intended action |
| --- | --- |
| Left-controller thumbstick | Move around the arena. |
| Right-controller thumbstick, left/right | Snap-turn for comfortable rotation. |
| Controller pointing and trigger/grip interaction | Select or interact with playground objects. |

Exact controller bindings and snap-turn increments must be implemented and
verified with the WebXR rig before these controls can be used.

### Desktop browser controls

Click the Unity player to give it keyboard focus. These controls also work in
the Unity Editor's focused Game view.

| Input | Action |
| --- | --- |
| **Left-click the arena floor** | Spawn a glowing physics orb slightly above the click point. |
| **Hold Spacebar** | Pull active orbs toward the GravityCore with an orbital vortex. |
| **R** | Scatter active orbs with an outward explosion impulse. |
| **Hold right-click and drag** | Orbit the camera around the arena. |
| **Scroll** | Zoom in or out, with a bounded camera distance. |

## Local Setup

### Prerequisites

- **Unity Hub** and **Unity 6000.3.30f1**, with **Web Build Support (WebGL)**.
- **Git** to clone the repository and resolve Git-based Unity packages.
- **uv / uvx** for MCP server tooling that uses a Python runner.
- **Node.js** with npm/npx for Node-based MCP servers such as browser tooling.
- An MCP-capable editor/client, such as VS Code with the appropriate agent
  integration.
- A **Meta Quest 3** with Meta Quest Browser for immersive testing.

### Open and run the project

```sh
git clone https://github.com/deb-ui/NeonGravityPlayground.git
cd NeonGravityPlayground
```

1. In Unity Hub, add the cloned repository root and open it with **6000.3.30f1**.
2. Allow Unity to import assets and resolve packages. The manifest includes
   MCP for Unity, De-Panther WebXR Export/interactions, URP, and the Input System.
3. Open [Assets/Scenes/MainPlayground.unity](./Assets/Scenes/MainPlayground.unity).
4. Enter **Play** mode, focus the **Game** view, and use the desktop controls.

### Connect MCP for Unity

1. Open **Window > MCP for Unity** in the Unity Editor.
2. Use the package's setup/configuration UI to configure your MCP client and
   start/connect the Unity bridge. Ensure any required `uvx` runner is available
   on the client's PATH.
3. Configure the **unityMCP**, **github**, **context7**, and **playwright** servers
   in your MCP client using their respective setup instructions. Keep credentials
   in the client's secure configuration, not in repository files.
4. Keep Unity open and verify the connection with a read-only request such as
   listing the active scene hierarchy.

If no Unity instance is found, check that the project is open, the bridge is
connected, and Unity has finished compilation/domain reload.

### WebGL and deployment

Use **File > Build Profiles** to select Web/WebGL, include
[MainPlayground.unity](./Assets/Scenes/MainPlayground.unity) in the scene list,
and confirm the configured **WebXR2020** player template. Serve a local build
through an HTTP server rather than opening its HTML with `file://`. Immersive
WebXR on Quest requires a secure HTTPS origin.

Automated deployment still requires a GitHub Actions GameCI workflow, suitable
Unity licensing credentials stored as GitHub secrets, and GitHub Pages
configuration. Never put licensing secrets or access tokens in source control.

Commit source/configuration under [Assets](./Assets/), [Packages](./Packages/),
and [ProjectSettings](./ProjectSettings/), together with documentation and
workflow files. **Do not commit `Library/`, `Temp/`, or `Builds/`.**
