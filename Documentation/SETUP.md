# TRUTH//TRAP – Unity Setup
Recommended editor: Unity 2022.3 LTS, 3D Core. Copy Assets/TRUTHTRAP into a new Unity project. These are source files; Unity must generate/import the scene locally.
## Generate a playable test arena
1. Open the project in Unity and wait for scripts to compile.
2. In the Unity top menu choose **TRUTH-TRAP > Build Playable Arena Scene**.
3. Open Assets/TRUTHTRAP/Scenes/PrototypeArena.unity and press Play.
4. The generated arena uses primitive placeholder characters and geometry; replace them with final models and animations later.
## Controls
WASD move; mouse look; left mouse fire; Space jump; Left Shift sprint; V switch FPS/TPS; R reload; number keys 1–5 select weapon slots; Escape unlock cursor.
## Project settings
Scripts use classic Input Manager. Project Settings > Player > Active Input Handling should be Both or Input Manager (Old).
## Included systems
Player movement, health, camera mode switch, configurable weapon loadout with magazines/reload, enemy pursuit prototype, adaptive difficulty component, mission counter, HUD text, campaign progress storage and editor arena builder.
## Important
This is not yet the finished commercial game. Final chapters, art assets, animation, audio, touch controls, polished UI, balancing, save flow and Android/Windows builds still need implementation and Unity testing.
