using UnityEngine;
namespace TruthTrap.OpenWorld {
[RequireComponent(typeof(CharacterController))]
public sealed class WorldRobot:MonoBehaviour{
 public WorldPlayer player;public float health=100,speed=3.1f,damage=7,range=12;public Transform visual;
 CharacterController cc;Animator animationDriver;float attack,vertical;
 void Awake(){cc=GetComponent<CharacterController>();}
 void Start(){if(visual)animationDriver=visual.GetComponentInChildren<Animator>();}
 void Update(){
  if(!player||!player.Alive)return;float dt=Time.deltaTime;Vector3 delta=player.transform.position-transform.position;delta.y=0;float d=delta.magnitude;if(d<.01f)return;
  Vector3 dir=delta/d;transform.rotation=Quaternion.Slerp(transform.rotation,Quaternion.LookRotation(dir),dt*8);
  bool clear=true;RaycastHit[] hits=Physics.RaycastAll(transform.position+Vector3.up*.4f,dir,d,~0,QueryTriggerInteraction.Ignore);
  foreach(var hit in hits){if(hit.transform.IsChildOf(transform)||hit.transform.IsChildOf(player.transform)||(player.Vehicle&&hit.transform.IsChildOf(player.Vehicle.transform)))continue;clear=false;break;}
  if(cc.isGrounded)vertical=-2;else vertical-=20*dt;
  Vector3 movement=d>range*.7f||!clear?dir*speed:Vector3.zero;
  if(movement!=Vector3.zero&&Physics.Raycast(transform.position,dir,1.4f,~0,QueryTriggerInteraction.Ignore)){Vector3 side=Vector3.Cross(Vector3.up,dir);if(Physics.Raycast(transform.position,side,1.5f))side=-side;movement=side*speed;}
  if(animationDriver&&animationDriver.runtimeAnimatorController){foreach(var parameter in animationDriver.parameters)if(parameter.name=="Moving"&&parameter.type==AnimatorControllerParameterType.Bool){animationDriver.SetBool("Moving",movement.sqrMagnitude>.01f);break;}}
  cc.Move((movement+Vector3.up*vertical)*dt);
  attack-=dt;if(clear&&d<range&&attack<=0){attack=1.7f;player.Hurt(damage);}
 }
 public void Damage(float amount){health-=amount;if(health<=0)Destroy(gameObject);}
}
}