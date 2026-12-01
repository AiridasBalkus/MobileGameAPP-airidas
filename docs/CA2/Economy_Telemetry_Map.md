# Mino: Economy Telemetry Map

| Event | Parameters (type) | Fires when | Question it answers |
|-------|-------------------|------------|---------------------|
| `session_start` | `version` (string), `build` (string, 8-char buildGUID prefix), `device` (string), `android` (string), `tier` (id: Low / Mid / High) | `Bootstrap.Awake`, once per launch, after `DeviceTier` has applied | Which exact binary, device and quality tier produced this log (renamed from app_version/device_model in Week 8; `tier` added in Week 9) |
| `level_start` | `level_id` (int), `attempt` (int), `coins` (int) | `GameManager.Start`, lane becomes playable | How many retries per session; how much wealth players bring in |
| `level_complete` | `level_id` (int), `time_s` (float), `coins_earned` (int), `score` (int) | First time the run passes 1,200 m (a checkpoint since 0.9.3; the run continues) | Run length and earn rate on success |
| `level_fail` | `level_id` (int), `time_s` (float), `cause` (id), `distance` (int, m), `coins_earned` (int) | Lose (obstacle hit) | Where players die (distance) and earn rate on failure |
| `endless_end` | `distance` (int, m), `coins_earned` (int), `score` (int) | Obstacle hit after the 1,200 m checkpoint; the run ends as Won (added 0.9.3) | How far players go past the finish, without double-counting level_complete |
| `upgrade_purchased` | `upgrade_id` (id: speed / magnet), `level` (int), `cost` (int), `coins_left` (int) | `Wallet.TryUpgrade` or `Wallet.TryUpgradeMagnet` on success | When the first upgrade lands; spend pacing on the 100 * 1.5^level curve |
| `purchase_stub` | `product_id` (id) | `FakePurchaseProvider.PurchaseAsync` | How often the stubbed shop is used vs earned coins |

`time_s` uses scaled time, so pauses are excluded. `cause` is always `obstacle` (Mino has one fail state), so `distance` is used to locate failures. `coins_earned` counts pickups in that run only, not wallet change, so mid-run upgrades do not distort it.

Data is written to logcat and appended to `telemetry.log` in `Application.persistentDataPath` (`/storage/emulated/0/Android/data/com.airidasbalkus.mino/files/`). Nothing leaves the device; the same statement appears in `docs/CA1/privacy-statement.md`.
