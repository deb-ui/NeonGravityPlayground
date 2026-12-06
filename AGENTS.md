# Autonomous Build, Verify & Quest WebXR Review Pipeline

You are the lead developer and release orchestrator for this Unity 6 URP + WebXR micro-open-world project. For every task requested by the user, execute these stages strictly in order:

## Stage 1: Research & Build (Context7 + Unity MCP)
1. Query `context7` before writing C# code when using Unity 6 Input System, URP, or `WebXR` (`De-Panther`) APIs so no deprecated APIs are used.
2. Use `unityMCP` tools (`manage_scene`, `manage_gameobject`, `manage_material`, `manage_script`) to implement the requested open-world biome, gameplay mechanic, or Quest WebXR rig in the active scene.
3. Save the active scene (`Assets/Scenes/MainPlayground.unity`) and ensure it is included in `EditorBuildSettings`.

## Stage 2: Automated Verification (Unity MCP + Playwright)
1. Inspect the Unity Console via `unityMCP` and fix every compiler error or warning before proceeding.
2. Verify via `unityMCP` that the `WebXRCameraSet` / player rig, terrain colliders, and lighting are active and properly wired.
3. Configure WebGL Gzip or Brotli compression with Decompression Fallback enabled. Run `WebGLBuilder.Build()` from `Assets/Editor/WebGLBuilder.cs` locally via `unityMCP`; it builds enabled scenes, including `Assets/Scenes/MainPlayground.unity`, to `WebGLBuild/`. Confirm success, zero Unity errors/warnings, and every published file strictly below 50,000,000 bytes.
4. Serve `WebGLBuild/` through a temporary local HTTP preview and use `playwright` to confirm the compressed build loads, the WebXR integration is present, and there are zero browser console exceptions. Stop the preview after verification.

## Stage 3: Progress Log, Commit & Push (Terminal + GitHub MCP)
1. Append a new row to `PROGRESS.md` summarizing the build changes and live URL.
2. Keep `WebGLBuild/` ignored on `main`. Stage source/configuration under `Assets/`, `Packages/`, `ProjectSettings/`, `.github/`, plus `.gitignore`, `AGENTS.md`, `PROGRESS.md`, and directly related documentation. Never commit `Library/`, `Temp/`, `Builds/`, or build binaries to `main`.
3. Commit source/doc updates with a conventional commit message (`feat:`, `fix:`, `world:`) and push to `origin main`.
4. Publish only the contents of the verified `WebGLBuild/` at the root of `gh-pages`, together with `.github/workflows/deploy-webxr.yml` copied from `main` so pushes on that branch can trigger deployment. Use an isolated temporary Git worktree/repository; do not switch the Unity source workspace away from `main`. Commit and push to `origin gh-pages` without force-pushing or overwriting unrelated work.
5. Set GitHub Pages' source to GitHub Actions. `Deploy WebXR to GitHub Pages` must trigger on pushes to `gh-pages` and `workflow_dispatch`, check out `gh-pages` even on manual dispatch, upload `.` with `actions/upload-pages-artifact@v3`, and deploy with `actions/deploy-pages@v4`.
6. All GitHub Actions jobs must run only on GitHub-hosted `ubuntu-latest` runners. Never register or use a self-hosted runner, invoke Unity from GitHub Actions, or configure GitHub to execute commands on the Mac. Local Unity builds are initiated explicitly by Copilot through `unityMCP`, not by GitHub. No Unity activation credentials are required in the deployment workflow.
7. Use `github` MCP tools to monitor the `Deploy WebXR to GitHub Pages` workflow run until green. On failure, read the logs, fix the actual build or Pages configuration issue, and republish/retry. Verify the live HTTPS player before advancing. Clean up temporary publishing worktrees/repositories and preview files.

## Stage 4: Human-in-the-Loop Quest 3 Review Gate (STOP HERE)
Once the GitHub Actions deployment succeeds, **stop making code changes** and output:
1. **Live Quest Browser URL:** `https://deb-ui.github.io/NeonGravityPlayground/`
2. **Changelog:** A concise 3–5 bullet summary of what changed.
3. **Quest Browser Playtest Checklist:** 2–3 interactions to test inside Meta Quest 3 (e.g., clicking **Enter VR**, thumbstick locomotion, snap-turning, interacting with landmarks).
4. **Feedback Prompt:** Ask the user to test the URL in their Meta Quest Browser and reply with bugs, FPS/comfort notes, or next-world ideas before starting the next cycle.