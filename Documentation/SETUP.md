# TRUTH//TRAP – Prototype Setup
Use Unity 2022.3 LTS with the 3D Core template. This repository contains starter scripts, not a complete Unity project.
## Import
1. Create a Unity 2022.3 LTS 3D Core project.
2. Copy Assets/TRUTHTRAP into the new project's Assets folder.
3. Reopen Unity and wait for compilation.
4. Scripts use the classic Input Manager. Set Project Settings > Player > Active Input Handling to Both or Input Manager (Old), if needed.
## Player
Create a Capsule named Player, tag it Player, add CharacterController, Health and PlayerMotor. Add a child empty CameraPivot at local (0,1.5,0), put a Camera under it, and assign CameraPivot in PlayerMotor.
## Weapon
Add PlayerWeapon to Player or a weapon child and assign the player Camera. Add Health to enemy objects.
## Enemy
Create a Capsule named AI_Scout; add NavMeshAgent, Health and EnemyAI. Bake a NavMesh for the floor (AI Navigation/NavMeshSurface may be needed). EnemyAI finds the Player tag automatically.
## Mission
Add MissionManager to an empty object. Set Required Enemies. Call RegisterEnemyDefeated() when an enemy dies.
## Controls
WASD move; mouse look; left click fire; Space jump; Left Shift sprint; Escape unlock cursor.
## Limitations
No finished scene, art, animation, audio, HUD, mobile controls, campaign, APK or EXE is included. EnemyAI is a basic patrol/chase/attack prototype. Unity Editor compilation and play testing must be done locally.
