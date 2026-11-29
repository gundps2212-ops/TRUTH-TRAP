using UnityEngine;using UnityEngine.Events;
namespace TruthTrap {public class MissionManager:MonoBehaviour {
[SerializeField] private int requiredEnemies=3;[SerializeField] private UnityEvent onMissionComplete;private int defeated;private bool completed;public int DefeatedEnemies=>defeated;public int RequiredEnemies=>requiredEnemies;public bool IsComplete=>completed;
public void RegisterEnemyDefeated(){if(completed)return;defeated++;if(defeated>=requiredEnemies){completed=true;onMissionComplete?.Invoke();Debug.Log("MISSION COMPLETE");}}
}}
