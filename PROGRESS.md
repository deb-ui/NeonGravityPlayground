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

## v0.2 Verification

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