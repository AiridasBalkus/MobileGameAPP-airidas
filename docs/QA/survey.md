# Mino: player survey (Async Pack 3)

**Responses:** 10, collected 5 to 29 Nov 2026 with an anonymous Microsoft Forms survey linked from the About screen (no names or emails recorded; every respondent ticked the consent box).
**Raw data:** [`../CA3/qa/survey/responses-2026-11-29.csv`](../CA3/qa/survey/responses-2026-11-29.csv) (untouched export). Working notes: [`../CA3/qa/survey/insights.md`](../CA3/qa/survey/insights.md).
**Builds:** 0.8.0 (08279012) n = 2, 0.9.1 (3ea667d3) n = 8. **Devices:** Galaxy S24 Ultra n = 6, S25 FE, S26 FE, S23 FE, A15 (low tier) n = 1 each. Median session 8 min (5 to 15).

| Scale (1-5) | All | 0.8.0 (n=2) | 0.9.1 (n=8) |
|-------------|-----|-------------|-------------|
| Smoothness | 3.7 | 2.5 | 4.0 |
| Heat / battery (5 = cool, barely drained) | 4.8 / 4.8 | 4.0 / 4.0 | 5.0 / 5.0 |
| Control / responsiveness | 3.8 / 4.2 | 2.5 / 4.0 | 4.1 / 4.3 |
| Understood the goal | 4.5 | 3.5 | 4.75 |
| Wanted one more go | 3.8 | 2.5 | 4.1 |
| Difficulty felt fair | 4.3 | 4.0 | 4.4 |

**Comment tags** (all free text, tagged bug / UX / difficulty / performance / wish): wish 4 (more upgrades x3, make it infinite), difficulty 3 (run faster, the speed, the pace at the beginning), UX 2 (what does upgrade do, fix the character), bug 1 ("Pause doesn't pause", written in the keep field), performance 0. "One thing to keep": audio 6, visuals 2. Install help needed: 1 (Unknown sources).

## Insights and changes

| # | Insight | Evidence | Change | Landed in |
|---|---------|----------|--------|-----------|
| 1 | Stability is solid | 0 of 10 saw a crash, freeze or "not responding"; 9 of 10 installs worked first time | Install-unknown-apps step added to the share message next to the QR (bugs.md BUG-05) | Share message for the final build |
| 2 | The Week 9 changes moved the scores | 0.8.0 to 0.9.1: control 2.5 to 4.1, one more go 2.5 to 4.1, understood the goal 3.5 to 4.75 (faster start, upgrade label, swipe hint, HUD pause fix) | None: keep them. Small 0.8.0 sample, so direction, not proof | 0.9.1 (6) |
| 3 | The start still feels slow | 2 of 10, both on 0.9.1: "the speed", "the pace at the beginning" | Start speed 7.5 to 8.5 units/s (bugs.md BUG-03) | 0.9.2 (8) |
| 4 | Smoothness is the lowest score on 0.9.1 (4.0) | Ratings of 3 from S24 Ultra and S23 FE testers, though Perfetto shows no missed frames at 120 fps | GPU cost cut on tier High: bloom removed, MSAA 4x to 2x; GPU 11.29 to 8.82 ms (bugs.md BUG-01) | 0.9.2 (8) |
| 5 | Players want more to spend coins on | "More upgrades" 3 of 10, the most common fix; only one upgrade existed, so coins piled up (1,157 seen mid-run) | Second upgrade "Coin magnet" (5 levels, radius 1.5 + 1.0 per level, same 100 x 1.5^level cost curve), saved as wallet.magnet (bugs.md BUG-11) | 0.9.3 (9) |
| 6 | Audio is the most-liked feature | 6 of 10 named sounds or audio as the thing to keep; 2 named the visuals | Protected: sound toggle kept, audio not cut on the Low tier | 0.9.1 (6) |
| 7 | The run ending surprises some players | "Make it infinite" (1 of 10): a 1,200 m finish breaks the endless-runner expectation | 1,200 m is now a checkpoint: banner and sound, the run continues at top speed; a death after it counts as a win with the full distance (bugs.md BUG-12) | 0.9.3 (9) |
| 8 | One complaint needs more detail | "Fix the character" (1 of 10), no detail; the orange capsule was the least art-passed asset | Diver look matching the store icon: goggles (strap and two lenses) and a yellow snorkel from primitives, 3 shared URP materials, no colliders (bugs.md BUG-13). Ask again in the next survey round | 0.9.3 (9) |

## Bias
Some Galaxy S24 Ultra responses come from friends who played on my own phone because they don't have Android phones that can sideload the APK. Their ratings are their own, but the device data is not independent: 6 of 10 responses share one phone model, 9 of 10 are Samsung mid/high tier and only one is low tier (A15). Most respondents are from my course group and friends, who are likely to be kinder than strangers. The results say little about low-end or non-Samsung phones.
