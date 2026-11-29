using UnityEngine;
namespace TruthTrap {
[RequireComponent(typeof(Health))]
public class SimpleArenaBotAI:MonoBehaviour {
[SerializeField] private Transform target;[SerializeField] private float moveSpeed=2.4f,attackRange=1.8f,damage=8f,attackCooldown=1.3f;
private Health ownHealth,targetHealth;private float nextAttack;
private void Awake(){ownHealth=GetComponent<Health>();if(target==null){GameObject p=GameObject.FindGameObjectWithTag("Player");if(p!=null)target=p.transform;}if(target!=null)targetHealth=target.GetComponent<Health>();}
private void Update(){if(ownHealth.IsDead){enabled=false;return;}if(target==null)return;Vector3 delta=target.position-transform.position;delta.y=0;float dist=delta.magnitude;if(dist>attackRange){transform.position+=delta.normalized*moveSpeed*Time.deltaTime;if(delta.sqrMagnitude>.01f)transform.rotation=Quaternion.Slerp(transform.rotation,Quaternion.LookRotation(delta),6f*Time.deltaTime);}else if(Time.time>=nextAttack&&targetHealth!=null&&!targetHealth.IsDead){targetHealth.TakeDamage(damage);nextAttack=Time.time+attackCooldown;}}
}}
