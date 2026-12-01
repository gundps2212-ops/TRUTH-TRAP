# TRUTH//TRAP – AI vs HUMAN

A Unity 3D action-survival game project about humanity fighting an autonomous machine army.

## Included source systems
- First-person movement, mouse look, jump and sprint
- FPS / TPS camera switching
- Health, damage, configurable weapon loadout, ammo and reload
- Basic enemy pursuit AI and NavMesh patrol/chase/attack AI
- Adaptive difficulty component
- Mission counter and campaign progress save key
- Basic gameplay HUD
- Unity Editor menu command that generates a primitive playable arena scene

## Generate the arena
Open the project in Unity 2022.3 LTS, wait for scripts to compile, then choose **TRUTH-TRAP > Build Playable Arena Scene**. Open `Assets/TRUTHTRAP/Scenes/PrototypeArena.unity` and press Play.

## Repository setup
See [Documentation/SETUP.md](Documentation/SETUP.md).

## Development status
This is an early playable-foundation code bundle, not a finished commercial game. The generated arena uses primitive placeholder shapes. The four campaign chapters, final character/robot models, animation, polished UI, sound, touch controls, level art, balancing, and Windows/Android builds still need to be implemented and tested in Unity Editor.


## Unity URP open-world branch — ROBOT APOCALYPSE

This is a new Unity implementation of the open-world concept, not an automatic conversion of the Babylon.js game. The original arena source and web repository are untouched.

### Installation
1. Create a **Universal 3D (URP)** project in Unity Hub (Unity 2022.3 LTS recommended for compatibility with the existing source; Unity 6 is also a candidate, not tested). Use a new folder.
2. Copy only `Assets/TRUTHTRAP/OpenWorld` from this branch into the same location inside the new project's Assets folder. Let Unity compile. Set Project Settings > Player > Active Input Handling to Both or Input Manager (Old) and restart if needed.
3. Choose **ROBOT APOCALYPSE > Install GLB Importer** and wait for Package Manager to finish. The glTFast importer is required to use the old GLB models; fallback meshes do not require it.
4. Choose **ROBOT APOCALYPSE > Import Previous Game Art** and select the existing Robot-Apocalypse project folder (with public/models and public/textures). The importer copies GLBs and supported JPG/PNG/HDR files and previous credits. WebP files must first be converted to PNG/JPG with an appropriate tool if no JPGs exist. Check imported models and animation orientation.
5. Choose **ROBOT APOCALYPSE > Build URP Open World**. This creates `Assets/TRUTHTRAP/OpenWorld/Generated/OpenWorld.unity`. Press Play.

### Source features
- 1024 x 1024 m sculpted Unity Terrain with hills, roads, villages and forest placements.
- URP Lit materials, optional diffuse and normal textures, directional shadows, procedural sky, fog, ACES and subtle bloom.
- Existing soldier, robot and SUV models when imported. Optional game-ready house1/2/3 and tree1/2/3 prefabs/GLBs/FBXs in Art/Models; otherwise simple placeholders.
- Third-person controller, collision-aware camera, eight SUV placements, Rigidbody arcade driving, E-only entry/exit, brake and speed-based robot impact damage.
- WASD / Shift / mouse / LMB / E / Space. Basic robot chase and damage.

### Important limitations
Source committed only; Unity Editor compilation, runtime and build have not been tested here. No packaged EXE/APK, no confirmed BGMI-equivalent graphics. The old web campaign is not ported, and the new scene still needs high-quality optimized environment art, animation controllers, seated driver animation, NavMesh AI, mobile touch controls, terrain boundaries, LODs, profiler checks and device testing. Do not install high-poly cinematic trees on an 8 GB machine without optimization. Preserve imported art credits and verify licenses before distribution. 
