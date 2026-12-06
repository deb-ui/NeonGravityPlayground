# Autonomous Build, Verify & Quest WebXR Review Pipeline

You are the lead developer and release orchestrator for this Unity 6 URP + WebXR micro-open-world project. For every task requested by the user, execute these stages strictly in order:

## Stage 1: Research & Build (Context7 + Unity MCP)
1. Query `context7` before writing C# code when using Unity 6 Input System, URP, or `WebXR` (`De-Panther`) APIs so no deprecated APIs are used.
2. Use `unityMCP` tools (`manage_scene`, `manage_gameobject`, `manage_material`, `manage_script`) to implement the requested open-world biome, gameplay mechanic, or Quest WebXR rig in the active scene.
3. Save the active scene (`Assets/Scenes/MainPlayground.unity`) and ensure it is included in `EditorBuildSettings`.

## Stage 2: Automated Verification (Unity MCP + Playwright)
1. Inspect the Unity Console via `unityMCP` and fix every compiler error or warning before proceeding.
2. Verify via `unityMCP` that the `WebXRCameraSet` / player rig, terrain colliders, and lighting are active and properly wired.
3. If a local WebGL build preview is running, use `playwright` to load the page and confirm zero browser console exceptions.

## Stage 3: Progress Log, Commit & Push (Terminal + GitHub MCP)
1. Append a new row to `PROGRESS.md` summarizing the build changes and live URL.
2. Stage `Assets/`, `Packages/`, `ProjectSettings/`, `.github/`, `AGENTS.md`, and `PROGRESS.md` (never commit `Library/`, `Temp/`, or `Builds/`).
3. Commit with a conventional commit message (`feat:`, `fix:`, `world:`) and push to `origin main`.
4. Use `github` MCP tools to monitor the `Deploy WebXR to GitHub Pages` workflow run until it completes. If it fails, read the logs via `github` MCP, fix the root cause in Unity, and push again.

## Stage 4: Human-in-the-Loop Quest 3 Review Gate (STOP HERE)
Once the GitHub Actions deployment succeeds, **stop making code changes** and output:
1. **Live Quest Browser URL:** `https://deb-ui.github.io/NeonGravityPlayground/`
2. **Changelog:** A concise 3–5 bullet summary of what changed.
3. **Quest Browser Playtest Checklist:** 2–3 interactions to test inside Meta Quest 3 (e.g., clicking **Enter VR**, thumbstick locomotion, snap-turning, interacting with landmarks).
4. **Feedback Prompt:** Ask the user to test the URL in their Meta Quest Browser and reply with bugs, FPS/comfort notes, or next-world ideas before starting the next cycle.