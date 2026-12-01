using UnityEngine;
using System.Collections.Generic;
namespace TruthTrap.OpenWorld {
[RequireComponent(typeof(CharacterController))]
public sealed class WorldRobot:MonoBehaviour{
 public static readonly List<WorldRobot> Active=new List<WorldRobot>();
 void OnEnable(){Active.Add(this);}void OnDisable(){Active.Remove(this);}
 public WorldPlayer player;public float health=100,speed=3.1f,damage=7,range=12;public Transform visual;
 CharacterController cc;Animator animationDriver;WorldLocomotion locomotion;float attack,vertical;
 void Awake(){cc=GetComponent<CharacterController>();}
 void Start(){attack=Random.Range(.8f,2.5f);if(visual){animationDriver=visual.GetComponentInChildren<Animator>();locomotion=visual.GetComponent<WorldLocomotion>();}}
 void Update(){
  if(!player||!player.Alive){if(locomotion)locomotion.SetMoving(false);return;}float dt=Time.deltaTime;Vector3 delta=player.transform.position-transform.position;delta.y=0;float d=delta.magnitude;if(d<.01f)return;
  if(d>48){if(locomotion)locomotion.SetMoving(false);if(cc.isGrounded)vertical=-2;else vertical-=20*dt;cc.Move(Vector3.up*vertical*dt);return;}
  Vector3 dir=delta/d;transform.rotation=Quaternion.Slerp(transform.rotation,Quaternion.LookRotation(dir),dt*8);
  bool clear=true;RaycastHit[] hits=Physics.RaycastAll(transform.position+Vector3.up*.4f,dir,d,~0,QueryTriggerInteraction.Ignore);
  foreach(var hit in hits){if(hit.transform.IsChildOf(transform)||hit.transform.IsChildOf(player.transform)||(player.Vehicle&&hit.transform.IsChildOf(player.Vehicle.transform)))continue;clear=false;break;}
  if(cc.isGrounded)vertical=-2;else vertical-=20*dt;
  Vector3 movement=d>range*.7f||!clear?dir*speed:Vector3.zero;
  if(movement!=Vector3.zero){Vector3 best=Vector3.zero;float bestScore=-100;foreach(float angle in new[]{0f,35f,-35f,70f,-70f,110f,-110f}){Vector3 test=Quaternion.Euler(0,angle,0)*dir;bool blocked=false;foreach(var hit in Physics.SphereCastAll(transform.position,.30f,test,1.35f,~0,QueryTriggerInteraction.Ignore)){if(hit.transform.IsChildOf(transform))continue;blocked=true;break;}if(blocked)continue;float score=Vector3.Dot(test,dir);if(score>bestScore){bestScore=score;best=test;}}movement=best*speed;}
  if(locomotion)locomotion.SetMoving(movement.sqrMagnitude>.01f);else if(animationDriver&&animationDriver.runtimeAnimatorController){foreach(var parameter in animationDriver.parameters)if(parameter.name=="Moving"&&parameter.type==AnimatorControllerParameterType.Bool){animationDriver.SetBool("Moving",movement.sqrMagnitude>.01f);break;}}
  cc.Move((movement+Vector3.up*vertical)*dt);
  attack-=dt;if(clear&&d<range&&attack<=0){attack=Random.Range(2.0f,3.0f);player.Hurt(damage);}
 }
 public void Damage(float amount){if(health<=0)return;health-=amount;if(health<=0){if(player)player.RegisterKill();Destroy(gameObject);}}
}
}