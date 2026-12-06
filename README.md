# NeonGravityPlayground

An interactive neon physics sandbox built in Unity, targeting desktop browsers
and immersive WebXR experiences on Meta Quest 3.

## Overview & Live Quest 3 WebXR Link

**Quest Browser / GitHub Pages URL:**
[https://deb-ui.github.io/NeonGravityPlayground/](https://deb-ui.github.io/NeonGravityPlayground/)

**v0.2: Floating Archipelago** replaces the arena with an 80-by-80-meter central
island and three satellite biomes: Crystal Spire, Forest Grove, and Observatory.
Glowing, collidable energy bridges connect the islands. Faceted rocks, trees,
and lightweight floating particles surround three Energy Beacons that light
up and play a spatial chime when approached or touched with a tracked controller.

To try a deployed WebXR build on Quest 3:

1. Put on your headset and open **Meta Quest Browser**.
2. Navigate to the HTTPS URL above and wait for the Unity WebGL player to load.
3. Select **Enter VR** and allow any browser permission prompt.
4. Test in a clear play area and report bugs, frame-rate issues, or discomfort.

**Current status:** The scene includes De-Panther's WebXRCameraSet, head/controller
tracking, smooth locomotion, 45-degree snap turning, and desktop first-person
controls. Quest performance and comfort remain subject to in-headset review.
The URL is a deployment destination, not a guarantee of a successful release.
See [PROGRESS.md](./PROGRESS.md) for verification and deployment status.

## Tech Stack & Architecture

| Technology | Role |
| --- | --- |
| **Unity 6 LTS / URP** | Scene authoring, physics, lighting, emissive materials, and bloom; pinned to editor **6000.3.30f1**. |
| **De-Panther WebXR Export** | WebXR browser integration, with the companion interactions package and project WebGL templates. |
| **Unity Input System** | Desktop mouse/keyboard input through `Mouse.current` and `Keyboard.current`; VR thumbsticks use De-Panther's controller API. |
| **Local Unity + GitHub Actions** | Unity MCP builds locally; GitHub-hosted runners deploy prebuilt files from `gh-pages`. |
| **Human-in-the-loop orchestration** | [AGENTS.md](./AGENTS.md) defines the development/review gates; [PROGRESS.md](./PROGRESS.md) records build milestones and Quest feedback. |

### Project layout

- [MainPlayground.unity](./Assets/Scenes/MainPlayground.unity): four islands,
  bridge/terrain colliders, beacons, lighting, and WebXRCameraSet.
- [ArchipelagoLocomotion.cs](./Assets/Scripts/ArchipelagoLocomotion.cs):
  head-relative smooth movement, snap turning, desktop fallback, and fall recovery.
- [EnergyBeacon.cs](./Assets/Scripts/EnergyBeacon.cs): proximity/controller-touch
  activation, emissive state, and synthesized spatial audio.
- [FloatingArchipelagoBuilder.cs](./Assets/Scripts/Editor/FloatingArchipelagoBuilder.cs):
  deterministic scene authoring and scene/wiring validation.
- [GravityPlaygroundController.cs](./Assets/Scripts/GravityPlaygroundController.cs):
  spawning, orbital forces, scattering, and camera controls.
- [Materials](./Assets/Materials/): URP arena/core materials and the independent
  playground post-processing profile.
- [WebGLTemplates](./Assets/WebGLTemplates/): WebXR browser player templates.
- [XR](./Assets/XR/): WebXR loader and XR settings.
- [Packages](./Packages/) and [ProjectSettings](./ProjectSettings/): dependencies
  and reproducible editor/player configuration.

Locomotion uses a CharacterController with gravity and tracked-head capsule
alignment. Snap turning pivots around the headset and requires stick recentering
before another turn. Falling below the islands returns the player to spawn.
Materials and low-poly meshes are shared; beacon audio clips are released on
destruction. Camera post-processing is disabled to keep the initial Quest
rendering budget modest; emissive materials provide the energy highlights.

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
   configuration changes, and push to `origin main`. Unity MCP builds WebGL
   locally; GitHub-hosted runners deploy the prebuilt `gh-pages` branch, and
   github MCP checks the outcome.
4. **Quest Review:** after successful deployment, stop code changes and share
   the URL, changelog, and playtest checklist. A human tests **Enter VR**,
   interactions, performance, and comfort before the next iteration.

Browser automation does not replace an in-headset Quest comfort review. See
[AGENTS.md](./AGENTS.md) for the full orchestration policy.

## Controls

### Meta Quest 3 VR controls

| Input | Action |
| --- | --- |
| Left-controller thumbstick | Head-relative smooth movement at 3 m/s. |
| Right-controller thumbstick, left/right | Turn 45 degrees; recenter to turn again. |
| Approach within 2.5 m of a beacon, or touch its crystal with a controller | Light the beacon and play its chime once. |

Tracked controllers have simple emissive hand markers. Smooth movement can
cause discomfort; stop testing if uncomfortable. Hand-tracking locomotion is
not part of this sprint.

### Desktop browser controls

Click the Unity player to give it keyboard focus. These controls also work in
the Unity Editor's focused Game view.

| Input | Action |
| --- | --- |
| **WASD** | Walk around the islands. |
| **Hold right-click and drag** | Look around. |
| **Walk toward a beacon** | Light it and hear its chime. |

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
3. Select the native desktop build platform for Editor Play mode and open
   [Assets/Scenes/MainPlayground.unity](./Assets/Scenes/MainPlayground.unity).
4. Enter **Play** mode, focus the **Game** view, and use the desktop controls.

To regenerate the scene, use **Neon Gravity > Build Floating Archipelago** while
the scene is open outside Play mode. **Validate Floating Archipelago** checks
island dimensions, active colliders, rig references, and all three beacons.
Run the four tests in the `NeonGravityPlayground.Tests` assembly using Unity's
**Test Runner > PlayMode**. The Editor/Standalone and WebGL XR settings both
initialize the WebXR loader; immersive device APIs still require a browser.
Do not enter Editor Play mode with WebGL selected: De-Panther 0.25's WebGL
subsystem calls browser-native functions that are unavailable inside the Editor.
Switch to WebGL for browser builds, not for Editor simulation.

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

[WebGLBuilder.cs](./Assets/Editor/WebGLBuilder.cs) exposes `WebGLBuilder.Build()`
and **Neon Gravity > Build Compressed WebGL**. Copilot invokes it locally through
Unity MCP using Unity **6000.3.30f1**. It builds enabled scenes to `WebGLBuild/`,
uses Gzip with Decompression Fallback, fails on build errors, and checks that
every output file is below 50,000,000 bytes. Fallback lets Unity decompress files
in the browser without Content-Encoding headers from Pages.

Keep `WebGLBuild/` ignored on `main`. Publish its contents at the root of the
`gh-pages` branch from an isolated temporary publishing worktree/repository.
Include the same [deploy-webxr.yml](./.github/workflows/deploy-webxr.yml) on that
branch so its push event can run the deployment.

The workflow triggers on `gh-pages` pushes or manual dispatch, always checks
out `gh-pages`, uploads `.`, and deploys the artifact to GitHub Pages. Set Pages'
source to **GitHub Actions**. Artifact names include the run attempt so retries
cannot select duplicate artifacts. Every job uses GitHub-hosted **ubuntu-latest**:
there is **no self-hosted runner**, no GameCI/Unity execution, and no Unity
credentials in GitHub Actions. GitHub never initiates the local Unity build or
connects to the Mac; the local build is an explicit Copilot/Unity MCP operation.

The existing WebXR2020 template provides the browser's VR entry UI; allow audio
playback through a user gesture.
WebGL includes only the Mobile quality tier and its Forward renderer; the
desktop Forward+ tier is excluded to avoid invalid shadow-sampler bindings
and keep the Quest rendering budget modest.

Commit source/configuration under [Assets](./Assets/), [Packages](./Packages/),
and [ProjectSettings](./ProjectSettings/), together with documentation and
workflow files. **Do not commit `Library/`, `Temp/`, `Builds/`, or `WebGLBuild/` to `main`.**
