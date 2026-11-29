using UnityEngine;
namespace TruthTrap {
[RequireComponent(typeof(Health))] public class EnemyDeathRelay:MonoBehaviour {
[SerializeField] private MissionManager missionManager;[SerializeField] private float destroyDelay=2f;private bool handled;
private void Awake(){GetComponent<Health>().SendMessage("Unused",SendMessageOptions.DontRequireReceiver);}
public void OnEnemyDeath(){if(handled)return;handled=true;if(missionManager==null)missionManager=FindObjectOfType<MissionManager>();if(missionManager!=null)missionManager.RegisterEnemyDefeated();Destroy(gameObject,destroyDelay);}
}}
