using UnityEngine;using UnityEngine.Events;
namespace TruthTrap {public class Health:MonoBehaviour {
[SerializeField] private float maxHealth=100f;[SerializeField] private UnityEvent onDeath;public float CurrentHealth{get;private set;}public float MaxHealth=>maxHealth;public bool IsDead=>CurrentHealth<=0f;
private void Awake(){CurrentHealth=maxHealth;}public void TakeDamage(float amount){if(IsDead||amount<=0)return;CurrentHealth=Mathf.Max(0,CurrentHealth-amount);if(IsDead)onDeath?.Invoke();}public void Heal(float amount){if(!IsDead&&amount>0)CurrentHealth=Mathf.Min(maxHealth,CurrentHealth+amount);}
}}
