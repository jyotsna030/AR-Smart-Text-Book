QUICK SCENE CREATION STEPS (MainScene.unity)
-------------------------------------------
1. Create a new Scene and save as Assets/Scenes/MainScene.unity.
2. Delete the default Main Camera. (Vuforia provides ARCamera)
3. Add Vuforia ARCamera:
   - GameObject -> Vuforia Engine -> AR Camera (or use the Vuforia prefabs)
4. Add an ImageTarget:
   - GameObject -> Vuforia Engine -> Image Target
   - In ImageTarget GameObject, set Database and Image Target name (imported from Vuforia Target Manager)
5. Create an empty GameObject as a child of ImageTarget, name it "ModelRoot".
   - Drag your model prefab into ModelRoot.
   - Position/scale model so it appears correctly above the ImageTarget.
   - Add the script `Assets/Scripts/ARController.cs` to ModelRoot (or model root).
6. Add simple UI canvas if you want instructions or scan help messages.
7. Save scene and test using 'Build And Run' on device.
