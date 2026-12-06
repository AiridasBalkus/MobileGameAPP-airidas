# Mino: test plan and results

Plan from Week 8 Lab B (six scenarios), re-run on later builds. Package `com.airidasbalkus.mino`. Logcat filter: `adb logcat -s Unity ActivityManager AndroidRuntime`.
Evidence: Week 8 full run in [`../CA3/qa/test-plan.md`](../CA3/qa/test-plan.md) (logcat `../CA3/qa/logcat-w08-testplan.zip`, screenshots `../CA3/qa/screens/`); Week 11 resume matrix in [`../CA3/qa/resume-tests.md`](../CA3/qa/resume-tests.md).

| # | Scenario | Trigger | Expected | Device | Build | Pass/Fail | Notes |
|---|----------|---------|----------|--------|-------|-----------|-------|
| 1 | Resume and background | Home, wait ~30 s, reopen (x11); force-stop and relaunch | Paused, audio silent, resumes in place; save intact | S24 Ultra, Android 17 | 0.8.0 (5) | Pass | 11 cycles, each `[Pause] True, timeScale 0` then `[Pause] False, timeScale 1`; wallet restored after force-stop (screens/01-resume.jpg) |
| 1b | Resume: call, notification shade, screen lock, `am kill` | See resume-tests.md | Pauses once, resumes once, no doubled spawn loop, coins kept | S24 Ultra, Android 17 | 0.9.1 dev, ResumeGuard | Pass (6/6) | Coins 412 before and after process death; notification shade pauses by design |
| 2 | No network | Airplane mode before launch, and toggled mid-run | No hang, no exception; game identical offline | S24 Ultra, Android 17 | 0.8.0 (5) | Pass | Mino makes no network requests; 16.6 ms NoWarning in airplane mode; "Give feedback" opens the browser's offline page (screens/02-no-network.jpg) |
| 3 | Rotation | Auto-rotate on and phone turned; then forced landscape (`user_rotation 1`) | Portrait lock holds, no restart, no UI drift | S24 Ultra, Android 17 | 0.8.0 (5); 0.9.1 dev | Pass | No new session_start during the test (screens/03-rotation.jpg) |
| 4 | Battery saver | Unplugged, Power saving tile on, play 2 min | Frame cap respected, playable, overlay shows the change | S24 Ultra, Android 17 | 0.8.0 (5) | Not run | Samsung would not enable Power saving while USB-charging at 100%. To re-run on the final build over wireless adb |
| 5 | Low RAM | `am send-trim-memory com.airidasbalkus.mino RUNNING_CRITICAL`, Home, camera + Chrome ~1 min, return | No black screen; if killed, save restored | S24 Ultra, Android 17 | 0.8.0 (5) | Pass | Process survived; returned paused at 25 m, 1,954 coins, 16.6 ms (screens/05-low-ram.jpg) |
| 6 | Cold start | Force-stop, `am start -W` x3 | TotalTime recorded, no hang | S24 Ultra, Android 17 | 0.8.0 (5) | Pass | Median 118 ms TotalTime; interactive ~2.29 s incl. splash |
| 7 | Warm start | Home, `am start -W` x3 | TotalTime recorded | S24 Ultra, Android 17 | 0.8.0 (5) | Pass | Median 34 ms (HOT) |

## Final build (1.0.0) re-run

| # | Scenario | Device | Build | Pass/Fail | Notes |
|---|----------|--------|-------|-----------|-------|
| 1 | Resume and background | S24 Ultra, Android 17 | 1.0.0 || Pass | |
| 2 | No network | S24 Ultra, Android 17 | 1.0.0 | Pass | Mino makes no network requests|
| 3 | Rotation | S24 Ultra, Android 17 | 1.0.0 | Pass | No new session_start during the test |
| 4 | Battery saver | S24 Ultra, Android 17 | 1.0.0 | N/A | same as the pervious build |
| 5 | Low RAM | S24 Ultra, Android 17 | 1.0.0 | Pass | Process survived |
| 6 | Cold start | S24 Ultra, Android 17 | 1.0.0 (10) | Pass | TotalTime 126 / 130 / 130 ms, median 130 ms (LaunchState COLD), 6 Dec 2026 |
| 7 | Warm start | S24 Ultra, Android 17 | 1.0.0 | Pass | Median 35 ms (HOT) |
