# Mino: final release checklist (Week 12 Lab A)

Build: **Mino 1.0.0, versionCode 10**, `Builds/Final/Mino-1.0.0-arm64.apk`. Package `com.airidasbalkus.mino`. Date: 1 Dec 2026.
Checked in **Edit > Project Settings > Player > Android** and **File > Build Profiles > Android Release**.

| # | Item | Value seen | OK |
|---|------|------------|----|
| 1 | versionCode bumped past every installed build | versionCode 10 (highest before: 9, 0.9.3 dev); versionName 1.0.0 | Yes |
| 2 | Release keystore | Custom Keystore ticked, `mygame-release.keystore` (same as CA1), alias `mygame`, stored outside the repo with backups; passwords not committed | Yes |
| 3 | No Development Build | Development Build, Autoconnect Profiler, Deep Profiling, Script Debugging all off. FrameTimeSampler component removed from App (Boot), DebugShotButton removed, Frame Timing Stats off. "Buy 500 coins" stub disabled in Result (BUG-04) | Yes |
| 4 | No Quit or Exit button | None; no reachable `Application.Quit()`. Back pauses, closes panels and returns to the menu; the OS handles leaving | Yes |
| 5 | About / Build Info screen | Main menu > About: title, version, build ID, versionCode, build date (UTC), git hash, device, Android version (`BuildStamp` + `BuildInfo`, stamped by `Assets/Editor/BuildInfoStamper.cs` before every build) | Yes |
| 6 | Permissions minimal | VIBRATE, INTERNET (merged by Unity; no network code), ACCESS_LOCAL_NETWORK (implicit Android 17 grant for INTERNET apps targeting < 37). Explained in `docs/CA1/privacy-statement.md` | Yes |
| 7 | Target API current | Target API Level: highest installed; dumpsys targetSdk = 36; Minimum API 26. Play floor on the day (support.google.com/googleplay/android-developer/answer/11926878): API 36 for new apps and updates from 31 Aug 2026, so 36 meets it | Yes |
| 8 | Adaptive launcher icon | Foreground (diver) + background (water) layers set; home screen shows the Mino icon, not the Unity logo, nothing clipped (checked Week 10 Lab B) | Yes |

## What actually shipped (dumpsys on the installed APK)

| Check | Command | Result |
|-------|---------|--------|
| Version | `adb shell dumpsys package com.airidasbalkus.mino \| findstr version` | versionCode=10 minSdk=26 targetSdk=36, versionName=1.0.0, signature version 2 |
| Permissions | `adb shell dumpsys package com.airidasbalkus.mino \| findstr /C:"permission"` | requested: ACCESS_LOCAL_NETWORK, INTERNET, VIBRATE; install: INTERNET, VIBRATE granted; runtime: ACCESS_LOCAL_NETWORK granted |
| Debuggable | `adb shell dumpsys package com.airidasbalkus.mino \| findstr DEBUGGABLE` | No output: DEBUGGABLE absent |
| APK size | file properties | |
| Build log | Unity Console after Build | |

## Install on one phone

| Phone | Android | Install | About opens | Session, Home, return, Back | Cold start TotalTime |
|-------|---------|---------|-------------|-----------------------------|----------------------|
| Galaxy S24 Ultra (SM-S928U1) | 17 | Success (adb install -r) | Yes | Played one session (recorded in final-playthrough.mp4) | 130 ms median (126 / 130 / 130) |
| | | | | | |
