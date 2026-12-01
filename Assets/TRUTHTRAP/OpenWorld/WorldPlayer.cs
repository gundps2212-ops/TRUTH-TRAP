using UnityEngine;

namespace TruthTrap.OpenWorld {
[RequireComponent(typeof(CharacterController))]
public sealed class WorldPlayer : MonoBehaviour {
 public Camera view; public Transform visual; public float health=100;
 public float walk=5, run=8; public float sensitivity=2.2f;
 CharacterController cc; Animator animationDriver; WorldLocomotion locomotion; public Transform weaponVisual; public int ammo=30,reserve=180; int zoomIndex=0; bool aiming,firstPerson; float reloadTime; Vector3 planar; readonly int[] zooms={2,4,8}; float yaw,pitch=6,vertical,cooldown; WorldVehicle vehicle;
 public bool Alive=>health>0;
 public WorldVehicle Vehicle=>vehicle;
 void Awake(){cc=GetComponent<CharacterController>();yaw=transform.eulerAngles.y;}
 void Start(){if(visual){animationDriver=visual.GetComponentInChildren<Animator>();locomotion=visual.GetComponent<WorldLocomotion>();}Cursor.lockState=CursorLockMode.Locked;Cursor.visible=false;}
 void Update(){
  if(Input.GetKeyDown(KeyCode.Escape)){Cursor.lockState=CursorLockMode.None;Cursor.visible=true;}
  if(Input.GetMouseButtonDown(0)&&Cursor.lockState!=CursorLockMode.Locked){Cursor.lockState=CursorLockMode.Locked;Cursor.visible=false;return;}
  if(!Alive){if(vehicle){vehicle.Driver=null;}return;}
  if(Input.GetKeyDown(KeyCode.E)){if(vehicle)Exit();else EnterNearest();}
  if(!vehicle){if(Input.GetMouseButtonDown(1)||Input.GetKeyDown(KeyCode.Q))aiming=!aiming;if(Input.GetKeyDown(KeyCode.Z))zoomIndex=(zoomIndex+1)%zooms.Length;if(Input.GetKeyDown(KeyCode.V))firstPerson=!firstPerson;if(Input.GetKeyDown(KeyCode.R)&&ammo<30&&reserve>0&&reloadTime<=0)reloadTime=1.6f;}
  if(visual&&!vehicle)visual.gameObject.SetActive(!aiming&&!firstPerson);
  if(reloadTime>0){reloadTime-=Time.deltaTime;if(reloadTime<=0){int n=Mathf.Min(30-ammo,reserve);ammo+=n;reserve-=n;}}
  if(vehicle){transform.position=vehicle.transform.position+Vector3.up;return;}
  if(Cursor.lockState==CursorLockMode.Locked){yaw+=Input.GetAxis("Mouse X")*sensitivity*(aiming?1f/zooms[zoomIndex]:1f);pitch=Mathf.Clamp(pitch-Input.GetAxis("Mouse Y")*sensitivity*(aiming?1f/zooms[zoomIndex]:1f),-20,55);}
  transform.rotation=Quaternion.Euler(0,yaw,0);
  Vector3 motion=transform.forward*Input.GetAxisRaw("Vertical")+transform.right*Input.GetAxisRaw("Horizontal");
  if(cc.isGrounded){vertical=-2;if(Input.GetKeyDown(KeyCode.Space))vertical=5;}else vertical-=20*Time.deltaTime;
  float speed=aiming?walk*.55f:Input.GetKey(KeyCode.LeftShift)?run:walk;
  planar=Vector3.MoveTowards(planar,motion.normalized*speed,24*Time.deltaTime);
  Vector3 before=transform.position;cc.Move((planar+Vector3.up*vertical)*Time.deltaTime);
  Vector3 moved=transform.position-before;moved.y=0;bool moving=moved.sqrMagnitude>.000001f;
  if(locomotion)locomotion.SetMoving(moving);
  else if(animationDriver&&animationDriver.runtimeAnimatorController){foreach(var parameter in animationDriver.parameters)if(parameter.name=="Moving"&&parameter.type==AnimatorControllerParameterType.Bool){animationDriver.SetBool("Moving",moving);break;}}
  cooldown-=Time.deltaTime;
  if(Input.GetMouseButton(0)&&cooldown<=0&&Cursor.lockState==CursorLockMode.Locked){if(ammo>0&&reloadTime<=0){ammo--;cooldown=.14f;Fire();}else if(ammo==0&&reserve>0&&reloadTime<=0)reloadTime=1.6f;}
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
  vehicle=nearest;vehicle.Driver=this;aiming=false;firstPerson=false;planar=Vector3.zero;cc.enabled=false;if(visual)visual.gameObject.SetActive(false);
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
  else {focus=transform.position+Vector3.up*.65f;goal=aiming||firstPerson?focus:focus+Quaternion.Euler(pitch,yaw,0)*new Vector3(.7f,.25f,-3.4f);}
  view.fieldOfView=Mathf.Lerp(view.fieldOfView,aiming&&!vehicle?2*Mathf.Atan(Mathf.Tan(65*Mathf.Deg2Rad/2)/zooms[zoomIndex])*Mathf.Rad2Deg:65,1-Mathf.Exp(-Time.deltaTime*15));
  Vector3 delta=goal-focus;
  foreach(var hit in delta.sqrMagnitude>.001f?Sorted(Physics.SphereCastAll(focus,.25f,delta.normalized,delta.magnitude,~0,QueryTriggerInteraction.Ignore)):System.Array.Empty<RaycastHit>()){
   if(hit.transform.IsChildOf(transform)||(vehicle&&hit.transform.IsChildOf(vehicle.transform)))continue;
   goal=focus+delta.normalized*Mathf.Max(.25f,hit.distance-.15f);break;
  }
  view.transform.position=Vector3.Lerp(view.transform.position,goal,1-Mathf.Exp(-Time.deltaTime*12));
  view.transform.rotation=vehicle?Quaternion.LookRotation(focus+vehicle.transform.forward*4-view.transform.position):Quaternion.Euler(pitch,yaw,0);
 }
 void OnGUI(){
  GUI.Box(new Rect(18,18,220,72),"ROBOT APOCALYPSE • URP\nHEALTH "+Mathf.CeilToInt(health));
  if(!Alive){GUI.Box(new Rect(Screen.width/2-110,Screen.height/2-30,220,60),"MISSION FAILED");return;}
  if(aiming&&!vehicle){float r=Mathf.Min(Screen.width,Screen.height)*.40f;float x=Screen.width/2f,y=Screen.height/2f;var old=GUI.color;GUI.color=new Color(0,0,0,.92f);GUI.DrawTexture(new Rect(0,0,x-r,Screen.height),Texture2D.whiteTexture);GUI.DrawTexture(new Rect(x+r,0,Screen.width-x-r,Screen.height),Texture2D.whiteTexture);GUI.DrawTexture(new Rect(x-r,0,2*r,y-r),Texture2D.whiteTexture);GUI.DrawTexture(new Rect(x-r,y+r,2*r,Screen.height-y-r),Texture2D.whiteTexture);GUI.color=Color.black;GUI.DrawTexture(new Rect(x-r,y,2*r,2),Texture2D.whiteTexture);GUI.DrawTexture(new Rect(x,y-r,2,2*r),Texture2D.whiteTexture);GUI.color=old;GUI.Label(new Rect(x+12,y+10,100,24),zooms[zoomIndex]+"x");}else GUI.Label(new Rect(Screen.width/2-7,Screen.height/2-12,20,24),"+");
  GUI.Box(new Rect(Screen.width-205,18,187,62),reloadTime>0?"RELOADING":"AR  "+ammo+" / "+reserve+"\\nR reload • Z zoom");
  GUI.Box(new Rect(18,Screen.height-76,Mathf.Min(600,Screen.width-36),54),vehicle?"WASD drive | Space brake | E exit • "+Mathf.RoundToInt(vehicle.Speed*3.6f)+" km/h":"WASD | LMB fire | RMB/Q scope | Z zoom | V view | E SUV");
 }
}
}
