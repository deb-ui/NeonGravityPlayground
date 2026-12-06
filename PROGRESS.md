# NeonGravityPlayground — Build & Quest WebXR Review Log

## Current Status
- **Active Scene:** `Assets/Scenes/MainPlayground.unity`
- **Target Platform:** WebGL + WebXR (Meta Quest Browser)
- **Live URL:** `https://deb-ui.github.io/NeonGravityPlayground/`

## Build History
| Build | Date | Summary | Quest Browser Review Notes |
| :--- | :--- | :--- | :--- |
| `v0.1` | 2026-12-06 | Base Neon Gravity Playground arena & physics controller | Ready for WebXR open-world upgrade |
| `v0.2` | 2026-12-06 | Floating Archipelago: 80x80m hub, Crystal Spire/Forest Grove/Observatory, 3 energy bridges, low-poly scenery/particles, WebXR locomotion and 45-degree turns, 3 chiming beacons; cached GameCI WebGL + Pages pipeline. Destination: https://deb-ui.github.io/NeonGravityPlayground/ | Local build and browser verified. [CI run failed at license validation](https://github.com/deb-ui/NeonGravityPlayground/actions/runs/47630423684); Pages deployment skipped. Quest review blocked. |
| `v0.2` hosted Pages | 2026-12-06 | Replaced GameCI with an explicit local Unity MCP build and GitHub-hosted `ubuntu-latest` artifact deployment from `gh-pages`. Gzip + Decompression Fallback: 16,813,555 bytes total; largest file 11,923,851 bytes. Source/build separation enforced. URL: https://deb-ui.github.io/NeonGravityPlayground/ | Compressed browser load and WebXR integration verified; zero Unity errors/warnings and browser exceptions. Quest headset review pending. |

## v0.2 Initial Verification (Before Hosted-Only Migration)

- Unity **6000.3.30f1**, retained by explicit version-alignment decision.
- Four PlayMode tests passed: snap-turn threshold/recentering/head pivot,
  WASD/fall recovery, beacon proximity/tracked touch, and head-relative VR
  movement/deadzone/normalized diagonal speed.
- Scene validation passed: 80x80m central island, four islands, three bridges,
  three fully referenced beacons, active rig/colliders/lighting, and enabled
  build scene. 183 downward-ray samples found no gaps along bridge routes.
- Strict release WebGL build succeeded: **58.12 MB**, zero errors/warnings.
  Unity Console also reported zero errors/warnings after verification.
- Local browser loaded v0.2 with the WebXR integration present; WASD and
  right-mouse look exercised. **Zero browser console errors/exceptions**.
  Six Chromium `getInternalformatParameter` capability-query warnings remain.
  Excluding desktop Forward+ from WebGL fixed invalid shadow-sampler bindings
  that initially prevented the island meshes from rendering.
- Desktop Editor simulation uses the native desktop target and configured WebXR
  loader. WebGL-selected Editor Play mode is unsupported by De-Panther 0.25's
  browser-native event registration; test actual WebGL in a browser.
- CI intentionally supplies only `UNITY_EMAIL` and `UNITY_PASSWORD`.
  [GameCI documents a license secret for Personal activation](https://game.ci/docs/github/activation/);
  deployment must not be reported successful until the workflow actually passes.
  If activation fails, a licensing decision is required before the Quest gate.
- Observed CI outcome for sprint commit `29a4741`: **failed before Unity build**,
  with `Missing Unity License File and no Serial was found`. The email and password
  secrets were supplied, but GameCI rejected the missing license/serial.
  The Pages job was skipped. Per the explicit decision to attempt and report
  this failure, no license secret or alternative activation method was added.
  This status-only follow-up skips CI to avoid repeating the same known failure;
  it does not mark the deployment successful or advance the Quest review gate.

## v0.2 Hosted-Only Deployment

- `WebGLBuilder.Build()` built enabled scenes to ignored `WebGLBuild/` through
  Unity MCP, with Gzip compression and browser Decompression Fallback.
- All 15 output files are strictly below 50,000,000 bytes. The largest is
  `Build/WebGLBuild.wasm.unityweb` at 11,923,851 bytes; the site totals
  16,813,555 bytes.
- Verified the compressed player loads without Content-Encoding headers,
  renders the archipelago, and exposes the WebXR integration. Unity reported
  zero errors/warnings; browser console errors/exceptions were zero. The same
  six Chromium capability-query warnings remain.
- The replacement workflow uses only GitHub-hosted `ubuntu-latest`, checks out
  `gh-pages`, uploads `.`, and deploys through the official Pages actions.
  It does not run Unity or use activation secrets, self-hosted runners, or
  commands on the Mac. Local builds are explicit Copilot/Unity MCP operations.
- Pages is configured for GitHub Actions. Added `gh-pages` to the existing
  Pages environment branch allowlist while retaining `main`.
- `main` contains source/configuration/docs only. The deployment branch contains
  the prebuilt site and the workflow needed to trigger its own push deployment.
- The initial hosted deployment uploaded correctly but Pages returned
  `deployment_failed`. Rerunning the single job exposed duplicate artifact names
  within the same run; upload and deploy now use matching attempt-specific
  names so retries select exactly one artifact.