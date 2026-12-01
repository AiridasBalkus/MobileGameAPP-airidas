# Mino: ranked bug list

Updated 1 Dec 2026. Severity per Week 11 Lab B: S1 blocker, S2 major, S3 minor. Device unless noted: Samsung Galaxy S24 Ultra (SM-S928U1), Android 17.
**No open S1 or S2.** All 8 survey insights now have a change in a build (`survey.md`). 0 of 10 survey testers saw a crash, freeze or "not responding" (`survey.md`).

## Open (known issues for the final build)

| ID | Sev | Frequency | Repro steps | Device / versionCode | Status | Resolution or workaround |
|----|-----|-----------|-------------|----------------------|--------|--------------------------|
| BUG-02 | S3 (perf) | Every frame, all tiers | Play Mode, URP Rendering Debugger > Overdraw Mode Transparent: one full-screen transparent layer below the horizon | Editor / 0.9.1 (6) | Known issue | Not fixed: after BUG-01 the GPU has ~7.8 ms spare at 60 fps, so this is no longer worth the art risk. Candidate fix: switch the material to Opaque |
| BUG-04 | S3 | Rare: only if the app is backgrounded during the purchase stub's delay | Result screen, tap "Buy 500 coins", press Home at once | S24 Ultra / 6 | Open | LifecycleGuard exists only in the Game scene. Planned: remove the stub from the release build (Pack 1 decision: debug-only) |
| BUG-05 | S3 | 1 of 10 testers (S26 FE): "Unknown sources" | Sideload the APK on a phone that has never allowed installs from the browser or Files app | S26 FE / 6 | Open | Not a code bug. Workaround: Settings > Apps > (browser or Files) > Install unknown apps > Allow. Added to the share message next to the QR |
| BUG-14 | S3 (art) | Every run that passes ~1,300 m | Run past 1,300 m | S24 Ultra / 9 | Known issue | Side rocks and props are not recycled, so after the finish the track is seabed, lane lines, obstacles and coins only. Gameplay unaffected. Candidate fix: recycle scenery with the TrackFollower approach |

## Fixed

| ID | Sev | Frequency | Repro steps | Device / versionCode | Status | Resolution |
|----|-----|-----------|-------------|----------------------|--------|------------|
| BUG-01 | S3 (perf) | Every frame on tier High (6 of 10 testers on S24, which defaults to High) | Tier High, Balanced, play past 400 m; AGI System Profile 5 s | S24 Ultra / 0.9.0 dev | Fixed 1 Dec 2026 in 0.9.2 (8) | AGI: GPU 67.5% busy, ~11.8 ms/frame, ~21 render passes (mostly bloom) + 4x MSAA, render targets 113.9 MB (`../CA3/perf/agi-2026-11-12.md`). Bloom had no visible effect: HDR is off in URP-High and the bloom threshold was 1.0, so almost no pixel passed it. Removed bloom from the Game volume and set MSAA 4x to 2x on URP-High. **GPU 11.29 ms before, 8.82 ms after (-22%), build 8.** Target was under 8 ms: close, not met |
| BUG-03 | S3 | 2 of 10 testers (both 0.9.1): "the speed", "the pace at the beginning" | Start a run, first ~10 s | S24 Ultra / 6 | Fixed 1 Dec 2026 in 0.9.2 (8) | Start speed 7.5 to 8.5 units/s (LaneRunner in the Game scene; top speed 12 unchanged). Frame time unchanged: see table below |
| BUG-06 (KI-01) | S2 | ~1 in 2 runs: death at 19-25 m | Start or Retry, don't swipe, repeat 4x | S24 Ultra, XCover Pro / 4-5 | Fixed in 0.9.1 (6) | First chunk of every run is a PickupLine with coins in the middle lane, block in a side lane. 0 reports in 8 responses on 0.9.1 |
| BUG-07 (KI-03) | S2 | 1 of 2 testers on 0.8.0. Workaround: Android Back | Start a run, tap the HUD Pause | S25 FE / 5 | Fixed in 0.9.1 (6) | Pause button now calls `LifecycleGuard.SetPaused(true)`; taps on buttons are no longer read as swipes |
| BUG-08 | S2 | Every pause during a run | Pause mid-run (Home, shade, lock), wait, Resume | S24 Ultra / 0.9.1 dev | Fixed on `w11-resume`, in 0.9.2 (8) | Spawn loop kept running under pause; shake, red flash and hint froze on screen. ResumeGuard pattern on every timed Awaitable; resume matrix 6/6 pass (`../CA3/qa/resume-tests.md`) |
| BUG-09 (KI-02) | S3 | Whenever the nav bar is swiped in | Mid-run, swipe up from the bottom edge | S24 Ultra / 5 | Fixed in 0.9.1 (6) | Score lifted 48 dp above the safe area |
| BUG-10 | S3 | Every About screen open | Open About | S24 Ultra / 5 | Fixed in 0.9.1 (6) | "Feedback:" was on the same line as the Hz value; now on its own line |
| BUG-11 | S3 (UX) | 3 of 10 testers: "more upgrades" | Earn coins over several runs: nothing left to buy after lane-change upgrades | S24 Ultra / 8 | Fixed in 0.9.3 (9) | Coin magnet upgrade (Wallet.TryUpgradeMagnet, PlayerPrefs wallet.magnet, telemetry upgrade_id=magnet). Pull in Pickup.Update with a cached player transform, squared distance and Time.deltaTime (freezes on pause); 0 B GC/frame in the Profiler |
| BUG-12 | S3 (UX) | 1 of 10 testers: "make it infinite" | Reach 1,200 m: the run ends at the finish line | S24 Ultra / 8 | Fixed in 0.9.3 (9) | Finish is a checkpoint (level_complete logged once, 2 s banner, ResumeGuard-safe); spawn cap at z 1,180 removed; TrackFollower keeps the floor and lane lines ahead; death after 1,200 m = Won with the full score (endless_end telemetry). Tested to 1,500 m+. Side scenery: BUG-14 |
| BUG-13 | S3 (art) | 1 of 10 testers: "fix the character" | Look at the player in a run | S24 Ultra / 8 | Fixed in 0.9.3 (9) | Goggles and snorkel from 5 primitives (Editor script Mino > Build Diver Look), colliders removed, shadows off, 3 shared materials; player collider and scale unchanged |

## Before and after (FrameTimeSampler)

Development Build, Galaxy S24 Ultra, Android 17, tier High, Balanced (60 fps cap), heaviest section past 400 m, phone cooled 2 min with the screen off before each run. Each value is the mean of the 10 s windows logged by `Assets/Scripts/Debug/FrameTimeSampler.cs` (GPU time from FrameTimingManager, Frame Timing Stats on for both runs).

| Build (versionCode) | Change | Windows | Avg frame | p99 frame | GPU time |
|---------------------|--------|---------|-----------|-----------|----------|
| 0.9.1 dev (7) | Before: MSAA 4x, bloom on (high-quality filtering, 6 iterations), start speed 7.5 | 4 | 16.66 ms | 16.71 ms | **11.29 ms** (11.21-11.41) |
| 0.9.2 dev (8) | After: MSAA 2x, bloom removed, start speed 8.5 | 5 | 16.67 ms | 16.71 ms | **8.82 ms** (8.14-9.06) |

**Reading:** "GPU 11.29 ms before, 8.82 ms after, build 8." Frame time stays at the 16.7 ms cap in both runs because Balanced is vsync-limited at 60 fps; the saving shows up as GPU headroom (67% to about 53% of the 16.7 ms budget), which means less heat in long sessions and more margin in High FPS mode (8.3 ms budget). Both changes went into one build; the start-speed change does not touch rendering, so the GPU saving comes from MSAA and bloom. Raw logcat lines: 22:18:42-22:19:12 (before) and 22:41:34-22:42:14 (after), 1 Dec 2026.
