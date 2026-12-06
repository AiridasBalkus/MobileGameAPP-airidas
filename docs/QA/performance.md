# Mino: performance

Target device: Samsung Galaxy S24 Ultra (SM-S928U1), Snapdragon 8 Gen 3, Adreno 750, Android 17, Vulkan. Default tier High; Balanced = 60 fps, High FPS = 120 fps at render scale 0.8.

## Devices tested

| Device | Android | Tier | Builds | What was measured |
|--------|---------|------|--------|-------------------|
| Galaxy S24 Ultra | 17 | High | 0.4.0 to 0.9.2 | Profiler, thermal soaks, Perfetto, AGI, FrameTimeSampler, cold start |
| Galaxy XCover Pro | 13 | Low/Mid | 0.3.1 | Cold start, APK size (Week 5) |
| Second phone (final build) | | | 1.0.0 | Cold start, session note |

## Frame time

| Build | Mode | Method | Average | p99 | Notes |
|-------|------|--------|---------|-----|-------|
| 0.4.0 | Balanced 60 fps | Profiler 2,000 frames, minute 10 of soak | 16.64 ms | 18.59 ms | Week 7; 2 frames > 20 ms |
| 0.9.1 | High FPS 120 fps | Perfetto 10 s, heaviest section | 8.32 ms | 10.29 ms | 1,189 frames, 0 missed 120 Hz frames, no throttling ([`../CA3/perf/perfetto-2026-11-23.md`](../CA3/perf/perfetto-2026-11-23.md)) |
| 0.9.1 dev | Balanced, tier High | FrameTimeSampler 4 x 10 s | 16.66 ms | 16.71 ms | GPU 11.29 ms |
| 0.9.2 dev (8) | Balanced, tier High | FrameTimeSampler 5 x 10 s | 16.67 ms | 16.71 ms | GPU 8.82 ms after the BUG-01 fix |

## GPU

AGI System Profile on 0.9.0 dev ([`../CA3/perf/agi-2026-11-12.md`](../CA3/perf/agi-2026-11-12.md), trace `../CA3/perf/agi-system-profile.perfetto`): GPU 67.5% busy (~11.8 ms of 16.7 ms), ~21 render passes per frame (mostly bloom), 4x MSAA, 59% of GPU stage events are GMEM loads/stores. 33 SetPass calls, 26.2k triangles. Overdraw low (max ~4 layers).

## Before and after per fix

| Fix | Build | Before | After | Source |
|-----|-------|--------|-------|--------|
| Debug log cleanup in release (Week 9) | 0.9.0 | 51 LogStringToConsole calls, GC ~99 B/frame (Week 7) | Release logs limited to [telemetry], [perf], build=, [Pause] | `../CA2/baseline/baseline-sheet.md` |
| BUG-01: bloom removed, MSAA 4x to 2x on tier High | 0.9.2 (8) | GPU 11.29 ms | GPU 8.82 ms (-22%), frame time unchanged at the 60 fps cap | [`bugs.md`](bugs.md) |

## Memory

| Build | Measure | Value | Notes |
|-------|---------|-------|-------|
| 0.9.0 dev | Render targets (AGI) | 113.9 MB | Budget 64 MB; 4x MSAA at 1080 x 2340 plus the bloom chain. Re-measure after BUG-01 |
| 1.0.0 | Total PSS (`adb shell dumpsys meminfo com.airidasbalkus.mino`) | | Final build, mid-run |
| 1.0.0 (10) | APK size | 34.9 MB | Release, IL2CPP, ARM64 (Builds/Final/Mino-1.0.0-arm64.apk); 0.3.1 was 31.2 MB before the art pass |

## GC allocations per frame

| Build | Value | Method |
|-------|-------|--------|
| 0.4.0 | ~99 B/frame, 2 GC.Collect ~1.3 ms in 2,000 frames | Profiler, Week 7 |
| 1.0.0 | | Profiler GC Alloc column, 30 s mid-run |

Gameplay scripts avoid per-frame garbage: obstacles and pickups are pooled, HUD text uses `TMP_Text.SetText` with format arguments and only updates when the value changes, FrameTimeSampler reuses its buffers.

## Thermal notes

10-minute soaks on the S24 Ultra, Week 7 ([`../CA2/baseline/thermal-soak/`](../CA2/baseline/thermal-soak/)), temperature from `adb shell dumpsys thermalservice`:
- **High FPS (120 fps):** +1.7 °C battery, Adaptive Performance NoWarning throughout, no throttling, average 8.32 ms, p99 at most 8.39 ms.
- **Balanced (60 fps):** +0.4 °C battery (+1.3 °C skin), NoWarning, no throttling, average 16.65 ms, one hitch (p99 24.93 ms in one window).
- Samsung throttles at about 38-40 °C skin; Mino stayed under 31 °C. Survey: heat 5.0/5 and battery 5.0/5 on 0.9.1 (8 testers).
- Mitigations in the build: Adaptive Performance thermal events, Balanced as the default mode, Low tier at 30 fps without ambient bubbles, and the BUG-01 GPU cut (about 2.5 ms less GPU work per frame).

## Cold start

| Build | Device | TotalTime (median of 3) |
|-------|--------|-------------------------|
| 0.3.1 | XCover Pro | 349 ms |
| 0.8.0 | S24 Ultra | 118 ms (warm 34 ms) |
| 1.0.0 (10) | S24 Ultra | 130 ms (126 / 130 / 130), release build, 6 Dec 2026 |
| 1.0.0 | second phone | |
