# Pack 3: player survey insights (closed 29 Nov 2026)

**Sample:** 10 responses, 5 to 29 Nov 2026, anonymous Microsoft Forms (`responses-2026-11-29.csv`). Builds: 0.8.0 (08279012) n = 2, 0.9.1 (3ea667d3) n = 8. Devices: Galaxy S24 Ultra n = 6, S25 FE, S26 FE, S23 FE, A15 (low tier) n = 1 each. Median session 8 min (5 to 15).
**Bias:** 6 of 10 on the same model as my test phone and 9 of 10 on Samsung mid/high-tier; only one low-tier device. Results say little about low-end or non-Samsung phones.

| Scale (1-5) | All | 0.8.0 (n=2) | 0.9.1 (n=8) |
|-------------|-----|-------------|-------------|
| Smoothness | 3.7 | 2.5 | 4.0 |
| Heat / battery (5 = cool, barely drained) | 4.8 / 4.8 | 4.0 / 4.0 | 5.0 / 5.0 |
| Control / responsiveness | 3.8 / 4.2 | 2.5 / 4.0 | 4.1 / 4.3 |
| Understood the goal | 4.5 | 3.5 | 4.75 |
| Wanted one more go | 3.8 | 2.5 | 4.1 |
| Difficulty felt fair | 4.3 | 4.0 | 4.4 |

## Insights and immediate fixes

1. **Stability is solid.** 0 of 10 saw a crash, freeze or "not responding"; 9 of 10 installs worked first time. The one "needed help" was the *Unknown sources* prompt. **Fix:** add the Install-unknown-apps step, with a screenshot, to the share message next to the QR.
2. **The Week 9 changes moved the scores.** From 0.8.0 to 0.9.1: control 2.5 → 4.1, "one more go" 2.5 → 4.1, understood the goal 3.5 → 4.75, after the faster start, the upgrade label and the swipe hint. **Fix:** none; keep them. (Small n for 0.8.0, so treat this as direction, not proof.)
3. **Players want more to spend coins on.** "More upgrades" was the most common fix (3 of 10). There is one upgrade (lane-change speed), so coins pile up with nothing to buy (1,157 coins seen mid-run in testing). **Fix:** add a second upgrade, a coin magnet or a short shield, on the same 100 × 1.5^level curve (the MDA cut list already named a shield).
4. **Pacing at the start is still the main feel complaint.** "The speed" and "the pace at the beginning" (2 of 10, both on 0.9.1, after the 5 → 7.5 start-speed change). **Fix:** raise the start speed to about 8.5 or shorten the ramp, and test with the onboarding hint still readable.
5. **Audio is the most-liked feature.** 6 of 10 named the sounds or audio as the one thing to keep, and 2 named the art or visuals. **Fix:** protect it: keep the sound toggle, and don't cut audio for performance on the Low tier.
6. **Smoothness is the lowest score on 0.9.1 (4.0)** even though Perfetto shows 120 fps with no missed frames on the S24. Ratings of 3 came from the S24 Ultra and S23 FE testers. **Fix:** run the Lab B GPU fix (MSAA 4x → 2x and fewer bloom passes on High), then compare smoothness ratings and GPU time before and after.
7. **The run ending surprises some players.** "Make it infinite" (1 of 10): the 1,200 m finish line breaks the endless-runner promise. **Fix:** after the finish, continue in an endless mode at top speed, or say "1,200 m run" on the menu so it isn't a surprise.
8. **One complaint needs more detail.** "Fix the character" (1 of 10) doesn't say what. The orange capsule is the least art-passed asset. **Fix:** give the player the store icon's goggles and snorkel so the store art matches the game, then ask again in the next survey round.

## Immediate fixes list (priority order)
1. Second upgrade (coin magnet or shield).
2. Start speed about 8.5, or a shorter ramp.
3. GPU fix on High (MSAA 2x, fewer bloom passes), then re-measure smoothness.
4. Diver goggles and snorkel on the player model.
5. Endless mode after 1,200 m, or label the run length.
6. Install-unknown-apps instructions in the share message.

**Bias:** some of the Galaxy S24 Ultra responses are from friends who played on my phone (my own test device), because they don't have Android phones that can sideload the APK. Those testers are independent, but their device data is not: 6 of 10 responses share the same phone model, 9 of 10 are Samsung mid/high-tier, and only one is low-tier (A15). Ratings for feel and controls are still each tester's own; results say little about low-end or non-Samsung phones.