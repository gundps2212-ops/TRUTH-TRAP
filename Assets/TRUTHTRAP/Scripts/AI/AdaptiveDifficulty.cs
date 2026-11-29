using UnityEngine;
namespace TruthTrap {
public class AdaptiveDifficulty:MonoBehaviour {
[SerializeField] private Health playerHealth;[SerializeField] private float updateInterval=8f;[SerializeField] private float minMultiplier=.8f,maxMultiplier=1.35f;private float timer;private EnemyAI[] enemies;
private void Start(){if(playerHealth==null){GameObject p=GameObject.FindGameObjectWithTag("Player");if(p!=null)playerHealth=p.GetComponent<Health>();}enemies=FindObjectsOfType<EnemyAI>();}
private void Update(){timer+=Time.deltaTime;if(timer<updateInterval)return;timer=0;if(playerHealth==null||playerHealth.MaxHealth<=0)return;float healthRatio=playerHealth.CurrentHealth/playerHealth.MaxHealth;float multiplier=Mathf.Lerp(maxMultiplier,minMultiplier,healthRatio);foreach(EnemyAI enemy in enemies)if(enemy!=null)enemy.SetDifficulty(multiplier);}
}}
