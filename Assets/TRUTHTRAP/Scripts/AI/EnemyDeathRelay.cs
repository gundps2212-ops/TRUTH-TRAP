using UnityEngine;
namespace TruthTrap {
[RequireComponent(typeof(Health))]
public class EnemyDeathRelay:MonoBehaviour {
[SerializeField] private MissionManager missionManager;[SerializeField] private float destroyDelay=1.5f;private bool handled;
private void Update(){Health health=GetComponent<Health>();if(!handled&&health.IsDead){handled=true;if(missionManager==null)missionManager=FindObjectOfType<MissionManager>();if(missionManager!=null)missionManager.RegisterEnemyDefeated();Destroy(gameObject,destroyDelay);}}
}}
