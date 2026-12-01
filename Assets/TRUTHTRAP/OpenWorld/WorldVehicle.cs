using System.Collections.Generic;
using UnityEngine;
namespace TruthTrap.OpenWorld {
[RequireComponent(typeof(Rigidbody),typeof(BoxCollider))]
public sealed class WorldVehicle:MonoBehaviour {
 public static readonly List<WorldVehicle> Active=new List<WorldVehicle>();
 public WorldPlayer Driver{get;set;}
 Rigidbody rb; readonly Dictionary<WorldRobot,float> impactTimes=new Dictionary<WorldRobot,float>(); public float topSpeed=23; public float Speed=>rb?new Vector3(rb.velocity.x,0,rb.velocity.z).magnitude:0;
 void Awake(){rb=GetComponent<Rigidbody>();rb.mass=1350;rb.drag=.25f;rb.angularDrag=3;rb.interpolation=RigidbodyInterpolation.Interpolate;rb.collisionDetectionMode=CollisionDetectionMode.ContinuousDynamic;rb.constraints=RigidbodyConstraints.FreezeRotationX|RigidbodyConstraints.FreezeRotationZ;rb.centerOfMass=new Vector3(0,.25f,0);}
 void OnEnable(){Active.Add(this);}void OnDisable(){Active.Remove(this);}
 void FixedUpdate(){
  float f=Driver&&Driver.Alive?Input.GetAxisRaw("Vertical"):0, steer=Driver&&Driver.Alive?Input.GetAxisRaw("Horizontal"):0;
  Vector3 flat=new Vector3(rb.velocity.x,0,rb.velocity.z);
  if(Driver&&flat.magnitude>4){Vector3 end=transform.position+Vector3.up*.85f+flat.normalized*1.9f;foreach(var c in Physics.OverlapSphere(end,1.25f,~0,QueryTriggerInteraction.Ignore)){var bot=c.GetComponentInParent<WorldRobot>();if(bot)Impact(bot,flat.magnitude);}}
  float signed=Vector3.Dot(flat,transform.forward),target=f>=0?f*topSpeed:f*8;
  if(Driver&&Input.GetKey(KeyCode.Space))target=0;
  float speed=Mathf.MoveTowards(signed,target,Time.fixedDeltaTime*(Mathf.Abs(f)>.01f?9:14));
  if(Driver&&Input.GetKey(KeyCode.Space))speed=Mathf.MoveTowards(speed,0,Time.fixedDeltaTime*25);
  if(Mathf.Abs(speed)>.3f)rb.MoveRotation(rb.rotation*Quaternion.Euler(0,steer*Mathf.Sign(speed)*Mathf.Min(1,Mathf.Abs(speed)/4)*80*Time.fixedDeltaTime,0));
  // Set desired planar motion only when grounded, leaving gravity to physics.
  if(Physics.Raycast(transform.position+Vector3.up*.4f,Vector3.down,1.6f,~0,QueryTriggerInteraction.Ignore)){
   Vector3 desired=transform.forward*speed;rb.velocity=new Vector3(desired.x,rb.velocity.y,desired.z);
  }
 }
 void OnCollisionEnter(Collision c){
  if(!Driver)return;var bot=c.collider.GetComponentInParent<WorldRobot>();
  if(bot&&c.relativeVelocity.magnitude>3)Impact(bot,c.relativeVelocity.magnitude);
 }
 void Impact(WorldRobot bot,float speed){if(!bot)return;if(impactTimes.TryGetValue(bot,out float last)&&Time.time-last<.65f)return;impactTimes[bot]=Time.time;bot.Damage(Mathf.Min(150,speed*9));}
}
}