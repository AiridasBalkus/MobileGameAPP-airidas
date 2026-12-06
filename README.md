### This the README for my mobile game MINO
## Device Info
Device Model: Samsung Galaxy S24 Ultra (SM-S928U1)
Android Version: Android OS 17 / API-37
Graphics API: VULKAN
Previous: OPPO Find X5 Pro (broken Week 5), Samsung Galaxy XCover Pro (Weeks 5 to 7 Lab A)

## Key INFO
key name: mygame-release   Location: C:\\Users\\jeffe\\Documents\\keystore, alias name: mygame-release, validity period: 50 years

## Difference between the two build profiles
Android Dev
Development Build: ON
Autoconnect Profiler: ON
Used for everyday iteration this is what you use when you're testing code changes, watching Logcat, or capturing Profiler sessions It includes debugging hooks and a connection back to the Unity Editor, which makes it slower and larger, but lets the Profiler and Logcat actually see what's happening inside the app.

Android Release
Development Build: OFF
Signed with your custom release keystore (not the debug key)
Used to produce the real, distributable build what you'd actually sideload as a finished APK (Part B). No debug overhead, no Profiler connection, smaller and faster, and it's signed the way a real published app would be.

## Signing

Release builds are signed with a private release keystore that is **not** stored in this repository 
| Field | Value |
|-------|-------|
| Keystore location | Outside the repo: %USERPROFILE%\Documents\keystore\mygame-release.keystore|
| Backups | Password manager attachment + 2FA-protected cloud folder |
| Alias | mygame |
| Key | 2048-bit RSA |
| Valid from / until | 15 Sep 2026 / 02 Sep 2076 |
| SHA-256 fingerprint | 60:DB:B7:22:B7:FA:F3:F4:36:36:1D:56:BE:C3:85:7E:5D:94:73:08:4A:95:0B:3D:67:76:62:65:74:DF:5B:1B |

## Build steps (clone to phone)
1. git clone <https://github.com/AiridasBalkus/MobileGameAPP-airidas> and open the folder in **Unity 6.6 (6000.6.0f1)** with Android Build Support installed.
2. **File > Build Profiles**: select **Android Release** (switch platform to Android if asked).
3. Check **Edit > Project Settings > Player > Android > Other Settings**:
   - Package Name com.airidasbalkus.mino
   - Version 1.0.0, Bundle Version Code 10
   - Scripting Backend **IL2CPP**, Target Architectures **ARM64**
   - Minimum API Level 26, Target API Level Automatic (highest installed; 1.0.0 shipped with targetSdk 36)
   - Frame Timing Stats **on** (Adaptive Performance requires it)
4. **Publishing Settings**: select the release keystore (see Signing) and enter both passwords.
5. In the build profile, Development Build **off**, Build App Bundle **off**.
6. **Build** to Builds/Final/Mino-1.0.0-arm64.apk. The About screen's build date, git hash and versionCode are stamped automatically before every build (`Assets/Editor/BuildInfoStamper.cs`); commit before building so the hash matches.
7. With the phone connected (USB debugging on):
   `adb install -r Builds/Final/Mino-1.0.0-arm64.apk`
   `adb shell dumpsys package com.airidasbalkus.mino | findstr version` → expect `versionCode=10`, `versionName=1.0.0`. `findstr DEBUGGABLE` must print nothing.

Earlier development builds (versionCodes 1–4) were sideloaded for testing only; v0.2.0 / versionCode 2 is the first tagged release. If a phone still has one of those installed, run `adb uninstall com.airidasbalkus.mino` first.


## Device targets
- Minimum API: 26 (Android 8.0); target API: 36 (Automatic), which meets Google Play's API 36 floor from 31 Aug 2026
- Current Play target API policy: https://support.google.com/googleplay/android-developer/answer/11926878
- ABI: arm64-v8a only
- Tested: see docs/CA1/device-matrix.md (Galaxy S24 Ultra, Android 17: runs, current; XCover Pro, Android 13: runs; OPPO Find X5 Pro: ran until broken; x86_64 emulator: installs, does not run under ARM64 translation)

- Internet access: not required. The game makes no network requests; "Give feedback" on the About screen opens the phone's browser.

## Controls
- Swipe left / right: change lane (3 lanes, portrait, one thumb).
- Collect coins; tap the in-run upgrade buttons to buy **Faster lane change** or **Coin magnet** (pulls nearby coins in; 5 levels).
- Pass 1,200 m: a checkpoint banner shows and the run continues at top speed; a crash after it counts as a finish.
- Pause button (top right) or Android Back: pause. Resume continues in place.
- Home / app switch / notification shade: the game pauses itself and mutes audio.
- Settings (pause menu): haptics, sound, text size, Balanced / High FPS, quality tier (Auto / Low / Mid / High, applies on next launch).
- Back on the About panel closes it.

## Known Issues
Ranked bug list with known issues and workarounds: [docs/QA/bugs.md](docs/QA/bugs.md). QA evidence pack: [docs/QA/](docs/QA/) (test plan, performance, bugs, survey, release checklist). Journal: [docs/Journal/journal.md](docs/Journal/journal.md). Slides: [docs/Slides/](docs/Slides/).

## AI assistance
Claude (Anthropic) was used as a step-by-step guide through the lab sheets: explaining settings and error logs, which I reviewed and edited. All builds, installs and measurements were run by me on my own device.
- Week 6: I asked Claude to organise `Assets/scripts` into folders (Core, Player, Spawning, UI, Feedback, Debug, Economy). It moved the existing files with their `.meta` files; no script code was changed.
- Week 7 Lab B: Claude guided the thermal soak step by step, calculated the p99 values from my Profile Analyzer CSV exports and summarised my logcat files
- Week 8 Lab A: Claude guided the release build, build stamp, drafted the QA docs from my build outputs, which I reviewed and edited.
- Week 9 Lab A + showcase: Claude wrote the device tier code, the underwater art/audio wiring and the UI skin bake tool, and drafted the Week 9 docs. I reviewed the code, did the Editor setup, builds and device tests myself, and drafted the Reflective Journal and one-page Performance Baseline from my own logs and measurements, which I checked and edited.
- Week 11 Lab A: Claude guided the Perfetto/AGI captures and the ResumeGuard resume tests.
- Week 11 Lab B + Week 12 Lab A: Claude extended FrameTimeSampler with GPU time (FrameTimingManager), wrote the BuildInfo stamper and the About-screen title/build-date change, and drafted the QA pack, privacy statement and release checklist from my measurements. I ran every build, measurement, dumpsys check and cold start myself. Correction: Claude told me to untick Frame Timing Stats for release; Unity warned Adaptive Performance needs it, so it stays on.
- Survey fixes (0.9.3): Claude Code wrote the coin magnet, endless run past 1,200 m and diver look. It could not compile; I did the Editor wiring and ran its nine-step on-device test.
- CA3 slides and journal: Claude drafted both from my repo notes and data; I reviewed and edited them. Full statement in docs/Journal/journal.md, section 6.
