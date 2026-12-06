# Mino: Reflective Development Journal (CA3)

Airidas Balkus, 20107228. Mobile Game Development (A12581). Final build: Mino 1.0.0, versionCode 10, Unity 6.6, Android (sideloaded), tested on a Samsung Galaxy S24 Ultra (Android 17).

## 1. Timeline of decisions

Mino is a one-thumb lane runner: the player swipes between three lanes, dodges obstacles and collects coins to buy upgrades. The core decisions, in order:

**Weeks 1-3: foundations before content.** I created the release keystore in Week 1 and kept the same key all semester, which meant every peer could update in place instead of uninstalling and losing their save. Portrait, one thumb and three lanes were fixed early. Before adding content I recorded a profiling baseline (Week 3), so later changes had something to be compared against.

**Week 5: risk, the test phone died.** My OPPO Find X5 Pro broke and could not be repaired, so I moved to a Samsung XCover Pro mid-project. Because the build pipeline and signing were already in place, only the device-specific notes had to be redone. The same week I moved to a Boot/Menu/Game/Result scene flow, pooled obstacles and pickups, and an Awaitable spawn loop.

**Weeks 6-8: economy, telemetry and the first peer build.** Coins and one upgrade (faster lane changes, cost 100 × 1.5^level) gave the loop a reason to replay. Telemetry stayed local-only (logcat and a file), a privacy decision that made the Data safety answer "no data collected" true. Week 8 shipped 0.8.0 to peers with a QR code and an anonymous survey.

**Week 9: pivot to an underwater art and audio pass,** with device tiers (Low/Mid/High). In the same build I fixed three issues: the first chunk could block the starting lane (about one run in two died at 19-25 m), the navigation bar covered the score, and the HUD pause button did not pause.

**Weeks 11-12: evidence and survey fixes.** Perfetto and Android GPU Inspector traces named the GPU as the main cost, the survey closed at 10 responses, and I acted on all eight insights before the 1.0.0 release.

**Scope cuts.** I never built real in-app purchases or cosmetics; the "Buy 500 coins" stub is disabled in the release build, as decided in Async Pack 1. A shield upgrade was cut in favour of a coin magnet. Side scenery is not recycled after ~1,300 m, and the transparent seabed layer was not made opaque: both are listed as known issues with reasons. The battery saver scenario was never run, because Samsung refused to enable Power saving while the phone charged over USB. That is a gap in my testing, not a pass.

**The biggest pivot came last.** The 1,200 m finish line was the end state of the vertical slice. When a tester asked to "make it infinite", the first plan was to mark it "won't fix" to protect stability. I decided to implement it instead, because the change was small and could be tested on device in one evening: 1,200 m became a checkpoint and the run continues at top speed.

## 2. Technical deep dive 1: pause and resume with Awaitables

The bug that taught me most was reported by a peer in one line: "Pause doesn't pause." The HUD button's OnClick only showed the pause panel; it never called `LifecycleGuard.SetPaused(true)`, so `Time.timeScale` stayed at 1. My Week 8 test plan had passed eleven Home-and-return cycles, because those tests used the Home key, which did pause the game. **The test was real, but it tested the wrong path.**

Fixing the button exposed a deeper problem. Unity's `Awaitable` methods (Unity Technologies, 2026b) resume on the main thread whether or not the game is paused, so `await Awaitable.WaitForSecondsAsync` inside my spawn loop kept counting while the pause menu was open. On resume, obstacles had been scheduled during the pause. The camera shake and red hit flash froze half-way under the menu, and the onboarding hint stayed stuck on screen.

The fix was one pattern for every timed Awaitable (the spawn loop, the delay before the Result screen, the onboarding hint, the store-screenshot helper and the purchase stub). Each one listens to `LifecycleGuard.PausedChanged`, filters on its own `_paused` flag, and uses a linked cancellation token so a scene change also stops it. Effects that must finish visually (shake and flash) moved to real time. The wallet is now saved on every pause, so a process kill after Home loses nothing.

I re-ran a six-case resume matrix on device: Home and Recents after 30 s, a real phone call, the notification shade, a one-minute screen lock, forced rotation, and `adb shell am kill` followed by relaunch (Android Developers, 2026a). All six passed, and the coin balance was 412 before and after process death. One gap remains: LifecycleGuard exists only in the Game scene, so the Result-scene purchase stub got no pause events. Disabling the stub in release removed that risk rather than solving it.

## 3. Technical deep dive 2: measuring a GPU cost the frame time hid

My `FrameTimeSampler` logged the average and 99th-percentile frame time from `Time.unscaledDeltaTime` (Unity Technologies, 2026c). In Balanced mode the game is capped at 60 fps, so every window read about 16.7 ms whether the GPU needed 6 ms or 15 ms. **A rendering fix would have looked like it did nothing.**

Android GPU Inspector (Android Developers, 2026b) showed the real picture: the GPU was 67.5% busy (~11.8 ms per frame), with ~21 render passes per frame, mostly the bloom chain, plus 4x MSAA. 59% of GPU stage events were tile memory loads and stores. I extended the sampler to log GPU time from `FrameTimingManager` (Unity Technologies, 2026a), reusing a one-element array so it adds no per-frame allocation.

The investigation also found something I had missed for weeks. HDR was off in the High-tier pipeline asset, and the bloom threshold was 1.0, so almost no pixel was bright enough to bloom. I was paying for the passes and getting almost nothing on screen for them. I removed bloom from the Game volume and set MSAA to 2x on tier High.

Same phone, same section past 400 m, cooled for two minutes between runs: **GPU time went from 11.29 ms to 8.82 ms (-22%)**, while average and p99 frame time stayed at 16.7 ms because of the cap. My target had been under 8 ms, so I improved the cost without meeting the goal. One thing I learned the hard way: Adaptive Performance requires Frame Timing Stats, so that setting must stay on in the release build.

## 4. Performance story

| When | Measured | Changed | Result |
|------|----------|---------|--------|
| Week 5, XCover Pro | Cold start, APK size | - | 349 ms median, 31.2 MB |
| Week 7, S24 Ultra, 10-min soaks | Frame time, temperature (`dumpsys thermalservice`), GC | Debug logs flagged (51 calls, ~99 B/frame) | Balanced +0.4 °C battery, High FPS +1.7 °C; no throttling, Adaptive Performance never warned |
| Week 9 | Same capture | Release logs limited to dev builds | p99 18.72 to 18.59 ms: no measurable change |
| Week 11, Perfetto (Perfetto, 2026) (0.9.1, 120 fps) | Frame pacing on the heaviest section | - | 1,189 frames, avg 8.32 ms, p99 10.29 ms, 0 missed frames; CPU cores reached max clock, so no thermal throttling |
| Week 12 | GPU time (FrameTimingManager) | Bloom removed, MSAA 4x to 2x | 11.29 to 8.82 ms GPU |
| 1.0.0 release | Cold start, APK | - | 130 ms median (126/130/130), 34.9 MB |

The honest reading is that Mino was never in trouble on my target phone. The value of the measuring was knowing *which* change mattered. The Week 9 log clean-up was good practice but made no measurable difference to frame time. The GPU change was the first optimisation I can prove, and it buys headroom for longer sessions and High FPS mode. The weakness is coverage: 9 of my 10 survey testers used mid- or high-tier Samsung phones, and the one low-tier phone (Galaxy A15) was never soaked, so I can't claim graceful scaling on weak devices from evidence.

## 5. Survey to changes

Ten responses produced eight insights, and every one led to a change in a build:
- **Faster start:** start speed 7.5 to 8.5.
- **GPU fix,** for the lowest-rated score, smoothness (4.0).
- **Coin magnet** as a second upgrade ("more upgrades" was the top request, 3 of 10).
- **Endless run** after 1,200 m.
- **Diver look:** goggles and snorkel to match the store icon.
- **Install instructions** next to the QR.
- **Audio protected,** because 6 of 10 named it as the thing to keep.

The sample is biased: some testers used my own phone, so six responses share one device model, and most testers are classmates and friends.

## 6. AI-assisted coding statement

I used **Claude (Anthropic, 2026)** in chat as a step-by-step guide through the lab sheets, and **Claude Code** for one feature batch. Substantive uses:
- Week 6: reorganised `Assets/scripts` into folders (no code changed).
- Week 7: calculated p99 values from my Profile Analyzer exports.
- Week 9: wrote the device-tier code, underwater art and audio wiring, and the UI skin bake tool.
- Week 12, code: extended FrameTimeSampler with GPU time, wrote the BuildInfo stamper and About-screen change.
- Week 12, documents: drafted the QA pack, privacy statement and slides from my data.
- Week 12, Claude Code: wrote the coin magnet, the endless run past 1,200 m and the diver look.
- **This journal:** Claude drafted the text from my repository notes, test results and decisions, and I reviewed and edited it.

**Where I corrected or checked it:**
- Claude told me to untick Frame Timing Stats for release. Unity warned that Adaptive Performance requires it, so I kept it on.
- Claude's bloom instructions named settings I could not find; they were hidden under "Show Additional Properties".
- Claude Code had no Unity install and could not compile. I compiled the code, did the Editor wiring and ran its nine-step test on my phone: magnet pull and persistence, the finish banner, pause after the finish, layout at 1080×2340, 0 B GC per frame in the Profiler, and the telemetry lines.
- Claude initially recommended marking three survey wishes "won't fix"; I chose to implement them after weighing the risk.
- Claude's plans were advice. **Every build, install and measurement in this journal was run by me on my phone**, and I'm accountable for the code that shipped.

## 7. Lessons learned

**Measure before changing:** one of my optimisations did nothing and one saved 22%, and only the numbers told them apart. **Test what players touch:** my pause tests passed eleven times while the pause button was broken. **Keep the slice narrow and stable:** 1.0.0 has no open blocker or major bug, and its known issues are written down with workarounds. **Commit before switching branches:** in the final week I lost uncommitted work by discarding changes during a branch switch, and had to rebuild it. Next time I would also test on a low-tier phone much earlier, because my performance story covers only phones that never struggled.

## References

Android Developers (2026a) *Android Debug Bridge (adb)*. Available at: https://developer.android.com/tools/adb (Accessed: 6 December 2026).

Android Developers (2026b) *Android GPU Inspector*. Available at: https://developer.android.com/agi (Accessed: 6 December 2026).

Anthropic (2026) *Claude* [AI assistant]. Available at: https://claude.ai (Accessed: 6 December 2026).

Perfetto (2026) *Perfetto documentation*. Available at: https://perfetto.dev/docs/ (Accessed: 6 December 2026).

Unity Technologies (2026a) *FrameTimingManager*, Unity 6.6 Scripting API. Available at: https://docs.unity3d.com/6000.6/Documentation/ScriptReference/FrameTimingManager.html (Accessed: 6 December 2026).

Unity Technologies (2026b) *Awaitable*, Unity 6.6 Scripting API. Available at: https://docs.unity3d.com/6000.6/Documentation/ScriptReference/Awaitable.html (Accessed: 6 December 2026).

Unity Technologies (2026c) *Time.unscaledDeltaTime*, Unity 6.6 Scripting API. Available at: https://docs.unity3d.com/6000.6/Documentation/ScriptReference/Time-unscaledDeltaTime.html (Accessed: 6 December 2026).
