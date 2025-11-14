# Build Steps — Produce Signed APK (Unity + Vuforia)

## Requirements
- Unity 2021.3 LTS or newer (with Android Build Support: SDK, NDK, OpenJDK).
- Vuforia Engine package (import via Package Manager or Vuforia download).
- A real Android device for testing (enable USB debugging).
- A keystore for signing the release APK (can be created from Unity).

## Quick Setup (in Unity)
1. Open Unity and open this project folder.
2. In Package Manager, import **Vuforia Engine** (or follow Vuforia Install docs).
3. Create a new Scene and save it as `Assets/Scenes/MainScene.unity`.
4. Follow `Assets/Scenes/README_CreateScene.txt` to add ARCamera, ImageTarget, and your model.

## Player Settings (important)
- File → Build Settings → Switch Platform → Android.
- Player Settings:
  - Company Name / Product Name: set as you like.
  - Bundle Identifier (Package Name): `com.yourcollege.ARSmartTextbook`
  - Version: `1.0.0`
  - Minimum API Level: API 24+ (Android 7.0)
  - Scripting Backend: IL2CPP
  - Target Architectures: ARM64 (and ARMv7 if needed)

## Signing & Build
1. File → Build Settings → Build System: Gradle (default).
2. Player Settings → Publishing Settings → Keystore Manager → Create New.
   - Create alias and passwords; keep the keystore file secure.
3. Uncheck "Development Build" for release build.
4. Build → choose filename `AR_Smart_Textbook_v1.0_release.apk`.
5. Test APK on device. If publishing to Google Play, create an AAB instead (Build App Bundle).

## Notes & Troubleshooting
- If ImageTarget doesn't detect: ensure your printed target has good contrast and quality; Vuforia database correctly imported.
- Camera permission: Unity/Vuforia usually requests `CAMERA` permission automatically — test on device.
- APK size: Reduce texture sizes and model complexity or use asset bundles.
