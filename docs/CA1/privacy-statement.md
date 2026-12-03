# Mino: Data-Use and Privacy Statement (1.0.0, versionCode 10)

Checked against the installed release build on 1 Dec 2026 (Galaxy S24 Ultra, Android 17) with `adb shell dumpsys package com.airidasbalkus.mino`. Every sentence below is true of versionCode 10.

Mino collects no personal data. It makes no network requests, contains no ads, analytics or third-party SDKs, and stores only game progress, settings and a local gameplay log on the phone.

## Data collected or shared
None. The app does not transmit or share any user or device data.

## Data stored on the device
Game progress and settings, stored with Unity `PlayerPrefs` (Android SharedPreferences, private to the app):

| Key | Type | Purpose |
|-----|------|---------|
| haptics | int (0/1) | Vibration on or off |
| textScale | float | UI text size (0.85 / 1.0 / 1.25) |
| highscore | int | Best score, shown on the Result screen |
| wallet.coins | int | Soft-currency balance earned in play |
| wallet.level | int | Lane-change upgrade level bought with coins |
| wallet.magnet | int | Coin magnet upgrade level bought with coins (0-5), added in 0.9.3 |
| perf_mode | int (0/1) | Balanced or High FPS setting |

Plus the quality tier override and sound setting from the Settings menu. None of these values identify the player or the device.

**Local gameplay log.** Gameplay events (session start, run start and end, 1,200 m checkpoint, upgrades) are appended to `telemetry.log` in `Application.persistentDataPath` (`/storage/emulated/0/Android/data/com.airidasbalkus.mino/files/`). Each line holds a timestamp, a random 8-character session id created at launch (not linked to the player or device identity), the app version and build ID (the same for every install of this APK), the device model and Android version, the quality tier, and game numbers (distance, time, coins, score). The file never leaves the phone; the developer reads it only over USB (`adb`) for balancing. See `docs/CA2/Economy_Telemetry_Map.md`.

**To delete all stored data:** uninstall the app, or Settings > Apps > Mino > Storage > Clear data.

## Network activity
None. No code uses UnityWebRequest, sockets or any online service (source searched for network APIs). The game behaves identically in airplane mode (`docs/QA/test-plan.md`, scenario 2). The About screen's "Give feedback" button opens an anonymous Microsoft Forms survey in the phone's browser; the app itself sends nothing.

## Third-party SDKs
None that collect data. The build uses Unity's Input System, Adaptive Performance (Samsung/Android provider, reads thermal state on the device only), Universal Render Pipeline and TextMeshPro; none of them collect or transmit data. No ads, analytics, crash reporting, in-app purchase or social SDKs (checked in Package Manager).

## In-app purchases
None. The "Buy 500 coins" test button (`FakePurchaseProvider`) is disabled in the release build; it never contacted a store or took payment.

## Permissions (from dumpsys on versionCode 10)

| Permission | Type | Why it is there |
|------------|------|-----------------|
| `android.permission.VIBRATE` | Install | One haptic pulse when the player hits an obstacle; can be turned off in Settings |
| `android.permission.INTERNET` | Install | Merged into the manifest by Unity even with Internet Access set to Auto. No Mino code makes a network request; the game is identical offline |
| `android.permission.ACCESS_LOCAL_NETWORK` | Runtime, granted automatically | Not requested by Mino. Android 17 grants it implicitly to apps that hold INTERNET and target an API level below 37 (Mino targets 36), so they keep their existing access. Mino never contacts the local network |

## Play Console Data safety answers (awareness only; Mino is sideloaded)

| Question | Answer for Mino 1.0.0 |
|----------|-----------------------|
| Is data collected or shared? | No. Play counts data as collected only when it leaves the device; progress, settings and the gameplay log stay on the phone |
| What type of data? | None collected. Stored locally: game progress, settings, gameplay log (no personal data) |
| Why? | Locally: to keep progress and settings between sessions and for developer balancing over USB |
| Optional or required? | Not applicable: nothing is collected. The feedback survey is voluntary and outside the app |
| Encrypted in transit? | Not applicable: nothing is transmitted |
| Can users delete it? | Yes: uninstall, or Clear data in Settings > Apps > Mino > Storage |

A public privacy policy URL would be required before release on the closed, open or production tracks; this statement would be published for that purpose.
