# AR_Smart_Textbook (Repository Skeleton)

**Selected options (default):**
- AR framework: **Vuforia (marker-based AR)**
- Demo model: **Human Heart (placeholder provided)**
- Interactions: **Rotate & Zoom (touch controls included)**

## What this ZIP contains
- `Assets/Scripts/ARController.cs` — C# script to attach to the ImageTarget prefab (spawns, rotates, and allows pinch zoom).
- `Assets/Models/Heart_Placeholder.txt` — placeholder file and instructions to replace with a real FBX/GLTF model.
- `Assets/Scenes/README_CreateScene.txt` — step-by-step instructions to create `MainScene.unity` in Unity (quick setup).
- `README_BUILD_STEPS.md` — exact steps to open in Unity, import Vuforia, and produce the APK (release-signed).
- `.gitignore` — recommended Unity gitignore entries.
- `LICENSE` — MIT license for the repository skeleton.

## How to use
1. Unzip this repository and open the folder in **Unity 2021.3 LTS** (or newer LTS).
2. Install the **Vuforia Engine** package (import via Package Manager or Vuforia download).
3. Create a new Scene (MainScene.unity) and follow `Assets/Scenes/README_CreateScene.txt` to set up ARCamera, ImageTarget, and attach the `ARController` script.
4. Replace the placeholder model in `Assets/Models/` with your `Heart.fbx` or `Heart.glb` file and assign it to the ImageTarget prefab in the scene.
5. Follow `README_BUILD_STEPS.md` to set Player Settings, create keystore, and build a release APK.

## Note
- This repository is a **Git-friendly skeleton** meant for rapid setup. It avoids large Unity binary files.
- If you want, I can next generate a full Unity project with actual `.unity` scene and exported model files (the archive will be larger).

Good luck — open an issue here or reply to this message if you want me to include the actual FBX model and a prebuilt `.unity` scene in the ZIP.
