# Forest Adventure: recovered Unity project

Rebuilt from the 2015 ARMv7 APK (Unity 5.0.1) so it can be built for 64-bit (ARM64) phones.
For personal use. The game and its artwork belong to FurGoldGames.

## Build the APK

1. Install **Unity Hub** from unity.com and sign in with a free Personal licence.
2. Install **Unity 2022.3 LTS** (2022.3.62f2, or the newest 2022.3 the Hub offers). Tick
   **Android Build Support** and both items under it: **OpenJDK** and **Android SDK & NDK Tools**.
   Do not use Unity 6: it renames some of the physics API this project uses.
3. In the Hub choose **Add > Add project from disk** and pick this folder. The first open takes a while.
4. In the Unity menu bar choose **Forest Adventure > Check Project**. The Console should report 0 problems.
5. Optional: open `Assets/Scenes/Logo.unity` and press Play to try it on the PC (click = tap).
6. Choose **Forest Adventure > Build ARM64 APK**. The result is `Build/ForestAdventure-arm64.apk`.
7. Copy it to the phone, open it, and allow installing from this source.

If something goes wrong, the first red error in the Console is the useful one.

## What differs from the original

- Google Play Games, AdMob and Chartboost are removed. The leaderboard button does nothing now.
  The game no longer asks for internet access.
- The screen fade (`SceneFadeInOut.cs`) is redrawn with current API; the old component no longer exists.
- The two stock shaders were rewritten, because the APK only holds compiled versions.
- It has a new package name (`com.personal.forestadventure`). Scores from the old app do not carry over.
- It still runs at Unity's mobile default of 30 fps, like the original. To change that, set
  `Application.targetFrameRate` in a script.
