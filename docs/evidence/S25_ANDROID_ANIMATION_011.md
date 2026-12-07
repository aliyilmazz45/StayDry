# Android animation and grounding repair — 0.1.1

The installed 0.1.0 APK repeatedly logged `Non-Legacy animations cannot be sampled outside the Editor without an Animator`. The character remained in the authored pose. Generic clips require an Animator on the sampled object even though the shared run clock manually samples the clips.

CharacterVisualBindings now retains or creates that Animator once, disables its controller and root motion, and continues sampling from the shared clock. All eight outfit prefabs persist the component. BuildCharacter retains it when regenerating outfits. A regression test checks that sampling creates exactly one disabled Animator without root motion.

RepairRunnerVisuals samples 120 phases each of Idle and Run on temporary outfit instances, bakes the skinned geometry with imported scale compensation, and measures the lowest vertex. It does not save sampled bone poses into the prefabs. The measured minima were -0.029075075 m for sneakers and -0.03334348 m for boots. Authored visual offsets are 0.034075074 / 0.038343478 m, including 5 mm clearance. These offsets compose with visual lean/hop/fan lift. Running visual scale remains 1.50; physics root, colliders and lanes are unchanged. Rerun the repair script after changing the rig, clips or footwear.

## Verification

- Unity 6000.3.28f1: 358/358 EditMode and 136/136 PlayMode tests passed.
- Android release APK: BuildPipeline succeeded in 236.0 s, 0 errors, 971 pre-existing shader/build warnings.
- Package com.staydry.kurukal, version 0.1.1, versionCode 2, ARM64, IL2CPP, portrait, min API 25 / target 36.
- Unity rejected the attempted x86_64 target as deprecated Magic Leap support; final APK uses supported ARM64.
- APK signature v2 and 16 KiB native alignment checks passed.
- APK installed successfully over 0.1.0 in BlueStacks Pie64 (900×1600), retaining the profile.
- Native screenshots show alternating running legs at 10 m and 15 m, visible soles, successful right/left swipes and pause at 51 m. Home/preparation screens were inspected after installing the new APK.
- PID 4729 logcat after the run: 0 Non-Legacy animation errors, 0 `E Unity` entries and 0 fatal exceptions. Android 9 optional class/API probes remain in informational startup logs.
- Two short SurfaceFlinger presentation windows: 58.14 and 60.00 FPS; median/p95 16.67 ms; maximum 33.33 / 16.67 ms. These are short emulator presentation samples, not a sustained physical-phone performance guarantee. The older APK also had a short 60 FPS window, so no percentage improvement is claimed.
- A further new-preparation/boots manual check was queued but its screenshot was not retrieved before the connection ended. It is not counted as completed native verification. All eight outfits were measured in the Editor.

## Artifact

`Builds/KuruKal-Test-0.1.1.apk` — 46,236,588 bytes.

SHA-256: `b7e89fe18de7bdc57d779c69a881cd578be73e20837c515b8a5db207b35afc72`

Delivered as Library file `libfile_41939b429e0c8191a371154848346767`. Older 0.1.0 preserved separately.

Raw tests, logcat, ground measurements, APK verification and screenshots: `StayDry/Temp/AndroidFixReview`. Physical-phone and longer thermal/stress testing remain for the friends' test round.
