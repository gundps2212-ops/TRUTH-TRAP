using UnityEngine; using UnityEngine.AI;
namespace TruthTrap {
[RequireComponent(typeof(NavMeshAgent))]
public class EnemyAI:MonoBehaviour {
private enum State{Patrol,Chase,Attack,Dead}
[SerializeField] private Transform target; [SerializeField] private Health targetHealth,ownHealth;
[SerializeField] private float detectionRange=18f,attackRange=2f,attackDamage=10f,attackCooldown=1.5f,patrolRadius=8f;
private NavMeshAgent agent; private float nextAttack;
private void Awake(){agent=GetComponent<NavMeshAgent>(); if(ownHealth==null)ownHealth=GetComponent<Health>(); if(target==null){GameObject p=GameObject.FindGameObjectWithTag("Player");if(p!=null)target=p.transform;} if(target!=null&&targetHealth==null)targetHealth=target.GetComponent<Health>(); PickPatrolPoint();}
private void Update(){if(ownHealth!=null&&ownHealth.IsDead){agent.isStopped=true;return;} if(target==null)return; float dist=Vector3.Distance(transform.position,target.position); State state=dist<=attackRange?State.Attack:dist<=detectionRange?State.Chase:State.Patrol;
if(state==State.Patrol){agent.isStopped=false;if(!agent.pathPending&&(!agent.hasPath||agent.remainingDistance<.5f))PickPatrolPoint();}
else if(state==State.Chase){agent.isStopped=false;agent.SetDestination(target.position);}
else{agent.isStopped=true;Vector3 d=target.position-transform.position;d.y=0;if(d.sqrMagnitude>.01f)transform.rotation=Quaternion.Slerp(transform.rotation,Quaternion.LookRotation(d),8f*Time.deltaTime);if(Time.time>=nextAttack&&targetHealth!=null&&!targetHealth.IsDead){targetHealth.TakeDamage(attackDamage);nextAttack=Time.time+attackCooldown;}}
}
private void PickPatrolPoint(){Vector3 p=transform.position+Random.insideUnitSphere*patrolRadius;if(NavMesh.SamplePosition(p,out NavMeshHit hit,patrolRadius,NavMesh.AllAreas))agent.SetDestination(hit.position);}
}}
