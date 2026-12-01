using UnityEngine;

namespace TruthTrap.OpenWorld {
[RequireComponent(typeof(CharacterController))]
public sealed class WorldPlayer : MonoBehaviour {
 public Camera view; public Transform visual; public float health=100;
 public float walk=5, run=8; public float sensitivity=2.2f;
 CharacterController cc; Animator animationDriver; float yaw,pitch=6,vertical,cooldown; WorldVehicle vehicle;
 public bool Alive=>health>0;
 public WorldVehicle Vehicle=>vehicle;
 void Awake(){cc=GetComponent<CharacterController>();yaw=transform.eulerAngles.y;}
 void Start(){if(visual)animationDriver=visual.GetComponentInChildren<Animator>();Cursor.lockState=CursorLockMode.Locked;Cursor.visible=false;}
 void Update(){
  if(Input.GetKeyDown(KeyCode.Escape)){Cursor.lockState=CursorLockMode.None;Cursor.visible=true;}
  if(Input.GetMouseButtonDown(0)&&Cursor.lockState!=CursorLockMode.Locked){Cursor.lockState=CursorLockMode.Locked;Cursor.visible=false;return;}
  if(!Alive){if(vehicle){vehicle.Driver=null;}return;}
  if(Input.GetKeyDown(KeyCode.E)){if(vehicle)Exit();else EnterNearest();}
  if(vehicle){transform.position=vehicle.transform.position+Vector3.up;return;}
  if(Cursor.lockState==CursorLockMode.Locked){yaw+=Input.GetAxis("Mouse X")*sensitivity;pitch=Mathf.Clamp(pitch-Input.GetAxis("Mouse Y")*sensitivity,-20,55);}
  transform.rotation=Quaternion.Euler(0,yaw,0);
  Vector3 motion=transform.forward*Input.GetAxisRaw("Vertical")+transform.right*Input.GetAxisRaw("Horizontal");
  if(cc.isGrounded){vertical=-2;if(Input.GetKeyDown(KeyCode.Space))vertical=5;}else vertical-=20*Time.deltaTime;
  if(animationDriver&&animationDriver.runtimeAnimatorController){foreach(var parameter in animationDriver.parameters)if(parameter.name=="Moving"&&parameter.type==AnimatorControllerParameterType.Bool){animationDriver.SetBool("Moving",motion.sqrMagnitude>.01f);break;}}
  cc.Move((motion.normalized*(Input.GetKey(KeyCode.LeftShift)?run:walk)+Vector3.up*vertical)*Time.deltaTime);
  cooldown-=Time.deltaTime;
  if(Input.GetMouseButton(0)&&cooldown<=0&&Cursor.lockState==CursorLockMode.Locked){cooldown=.14f;Fire();}
 }
 void Fire(){
  Ray ray=view.ViewportPointToRay(new Vector3(.5f,.5f,0));
  foreach(var hit in Sorted(Physics.RaycastAll(ray,150,~0,QueryTriggerInteraction.Ignore))){
   if(hit.transform.IsChildOf(transform))continue;
   var bot=hit.collider.GetComponentInParent<WorldRobot>();if(bot)bot.Damage(28);break;
  }
 }
 static RaycastHit[] Sorted(RaycastHit[] hits){System.Array.Sort(hits,(a,b)=>a.distance.CompareTo(b.distance));return hits;}
 void EnterNearest(){
  WorldVehicle nearest=null;float best=3.6f;
  foreach(var car in WorldVehicle.Active){if(!car||car.Driver)continue;float d=Vector3.Distance(transform.position,car.transform.position);if(d<best){best=d;nearest=car;}}
  if(!nearest)return;
  vehicle=nearest;vehicle.Driver=this;cc.enabled=false;if(visual)visual.gameObject.SetActive(false);
 }
 void Exit(){
  if(vehicle.Speed>2)return;
  var car=vehicle;
  for(int i=0;i<8;i++){
   Vector3 dir=Quaternion.Euler(0,i*45,0)*car.transform.right;Vector3 p=car.transform.position+dir*3.2f+Vector3.up*3;
   if(!Physics.Raycast(p,Vector3.down,out RaycastHit hit,8,~0,QueryTriggerInteraction.Ignore)||hit.collider.GetComponentInParent<WorldVehicle>())continue;
   p=hit.point+Vector3.up*1.05f;
   if(Physics.CheckCapsule(p-Vector3.up*.48f,p+Vector3.up*.48f,.43f,~0,QueryTriggerInteraction.Ignore))continue;
   car.Driver=null;vehicle=null;transform.position=p;yaw=car.transform.eulerAngles.y;transform.rotation=Quaternion.Euler(0,yaw,0);cc.enabled=true;if(visual)visual.gameObject.SetActive(true);return;
  }
 }
 public void Hurt(float amount){health=Mathf.Max(0,health-amount);}
 void LateUpdate(){
  if(!view)return;
  Vector3 focus,goal;
  if(vehicle){Transform t=vehicle.transform;focus=t.position+Vector3.up*1.6f;goal=focus-t.forward*7+Vector3.up*2.6f;}
  else {focus=transform.position+Vector3.up*.65f;goal=focus+Quaternion.Euler(pitch,yaw,0)*new Vector3(.7f,.25f,-3.4f);}
  Vector3 delta=goal-focus;
  foreach(var hit in Sorted(Physics.SphereCastAll(focus,.25f,delta.normalized,delta.magnitude,~0,QueryTriggerInteraction.Ignore))){
   if(hit.transform.IsChildOf(transform)||(vehicle&&hit.transform.IsChildOf(vehicle.transform)))continue;
   goal=focus+delta.normalized*Mathf.Max(.25f,hit.distance-.15f);break;
  }
  view.transform.position=Vector3.Lerp(view.transform.position,goal,1-Mathf.Exp(-Time.deltaTime*12));
  view.transform.rotation=vehicle?Quaternion.LookRotation(focus+vehicle.transform.forward*4-view.transform.position):Quaternion.Euler(pitch,yaw,0);
 }
 void OnGUI(){
  GUI.Box(new Rect(18,18,220,72),"ROBOT APOCALYPSE • URP\nHEALTH "+Mathf.CeilToInt(health));
  if(!Alive){GUI.Box(new Rect(Screen.width/2-110,Screen.height/2-30,220,60),"MISSION FAILED");return;}
  GUI.Label(new Rect(Screen.width/2-7,Screen.height/2-12,20,24),"+");
  GUI.Box(new Rect(18,Screen.height-76,Mathf.Min(600,Screen.width-36),54),vehicle?"WASD drive | Space brake | E exit • "+Mathf.RoundToInt(vehicle.Speed*3.6f)+" km/h":"WASD move | Shift sprint | LMB fire | E enter SUV");
 }
}
}
