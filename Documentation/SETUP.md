# TRUTH//TRAP – Unity Setup
Recommended editor: Unity 2022.3 LTS, 3D Core. Copy Assets/TRUTHTRAP into a new Unity project. These are source scripts, not a complete packaged game.
## Player
Create Capsule Player; tag Player; add CharacterController, Health, PlayerMotor. Add child CameraPivot at local (0,1.5,0), put Camera below it, assign CameraPivot to PlayerMotor.
## Weapon
Add PlayerWeapon to player/weapon and assign the player camera. Add Health to enemies.
## Enemy
Create capsule AI_Scout; add NavMeshAgent, Health, EnemyAI. Bake a NavMesh on the floor. The enemy automatically finds the Player tag.
## Mission
Add MissionManager to an empty object. Set Required Enemies. Call RegisterEnemyDefeated() from an enemy death UnityEvent.
## Input
The scripts use classic Input Manager. Project Settings > Player > Active Input Handling should be Both or Input Manager (Old).
## Current status
The repo is an evolving source-code project. It does not yet contain final art, scenes, animation, sound, campaign levels, touch UI, APK or EXE. Validate in Unity Editor after import.
