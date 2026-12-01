using UnityEngine;
using UnityEngine.SceneManagement;

namespace TruthTrap.OpenWorld {
[RequireComponent(typeof(CharacterController))]
public sealed class WorldPlayer : MonoBehaviour {
 public Camera view; public Transform visual; public float health=100;
 public float walk=5, run=8; public float sensitivity=2.2f;
 CharacterController cc; Animator animationDriver; WorldLocomotion locomotion; public Transform weaponVisual; public int ammo=30,reserve=180; int zoomIndex=0; bool aiming,firstPerson; float reloadTime; Vector3 planar; readonly int[] zooms={2,4,8}; float yaw,pitch=6,vertical,cooldown; WorldVehicle vehicle;
 public bool Alive=>health>0;
 public bool PracticeMode{get;private set;} public int Kills{get;private set;}
 float protectedUntil,nextDamage; bool fullMap,restarting;
 public void RegisterKill(){Kills++;}
 void RestartMission(){if(restarting)return;var current=SceneManager.GetActiveScene();if(current.buildIndex>=0){restarting=true;SceneManager.LoadScene(current.buildIndex);}else Debug.LogWarning("Add OpenWorld to the active Build Profile scene list before restarting.");}
 public WorldVehicle Vehicle=>vehicle;
 void Awake(){cc=GetComponent<CharacterController>();yaw=transform.eulerAngles.y;}
 void Start(){protectedUntil=Time.time+15;health=100;if(visual){animationDriver=visual.GetComponentInChildren<Animator>();locomotion=visual.GetComponent<WorldLocomotion>();}Cursor.lockState=CursorLockMode.Locked;Cursor.visible=false;}
 void Update(){
  if(Input.GetKeyDown(KeyCode.Escape)){Cursor.lockState=CursorLockMode.None;Cursor.visible=true;}
  if(Input.GetMouseButtonDown(0)&&Cursor.lockState!=CursorLockMode.Locked){Cursor.lockState=CursorLockMode.Locked;Cursor.visible=false;return;}
  if(!Alive){if(vehicle){vehicle.Driver=null;}if(locomotion)locomotion.SetMoving(false);if(Input.GetKeyDown(KeyCode.Return))RestartMission();return;}
  if(Input.GetKeyDown(KeyCode.F6))PracticeMode=!PracticeMode;
  if(Input.GetKeyDown(KeyCode.M))fullMap=!fullMap;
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
 public void Hurt(float amount){if(!Alive||PracticeMode||Time.time<protectedUntil||Time.time<nextDamage)return;nextDamage=Time.time+.65f;health=Mathf.Max(0,health-amount);if(!Alive){aiming=false;Cursor.lockState=CursorLockMode.None;Cursor.visible=true;}}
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
 void RectFill(Rect r,Color color){var old=GUI.color;GUI.color=color;GUI.DrawTexture(r,Texture2D.whiteTexture);GUI.color=old;}
 void DrawMap(Rect r,float radius,bool entire){
  RectFill(r,new Color(.045f,.09f,.12f,.91f));
  float scale=r.width/(2*radius);Vector3 center=entire?Vector3.zero:transform.position;
  Vector2 Point(Vector3 p){return new Vector2(r.center.x+(p.x-center.x)*scale,r.center.y-(p.z-center.z)*scale);}
  foreach(float road in new[]{-180f,0f,180f}){
   var v=Point(new Vector3(road,0,0));var h=Point(new Vector3(0,0,road));
   if(v.x>=r.x&&v.x<=r.xMax)RectFill(new Rect(v.x-1,r.y,2,r.height),new Color(.52f,.58f,.61f,.5f));
   if(h.y>=r.y&&h.y<=r.yMax)RectFill(new Rect(r.x,h.y-1,r.width,2),new Color(.52f,.58f,.61f,.5f));
  }
  foreach(var bot in WorldRobot.Active){if(!bot)continue;Vector2 q=Point(bot.transform.position);if(r.Contains(q))RectFill(new Rect(q.x-2,q.y-2,4,4),new Color(1,.25f,.19f));}
  foreach(var car in WorldVehicle.Active){if(!car)continue;Vector2 q=Point(car.transform.position);if(r.Contains(q))RectFill(new Rect(q.x-3,q.y-3,6,6),new Color(.26f,.79f,1));}
  var p=Point(transform.position);if(r.Contains(p))RectFill(new Rect(p.x-4,p.y-4,8,8),new Color(1,.86f,.25f));
  GUI.Label(new Rect(r.x+6,r.y+3,r.width-12,25),entire?"OPEN WORLD / M":"RADAR / M");
 }
 void OnGUI(){
  RectFill(new Rect(18,18,235,82),new Color(.04f,.08f,.11f,.86f));
  GUI.Label(new Rect(28,23,225,24),"ROBOT APOCALYPSE  /  KILLS "+Kills);
  GUI.Label(new Rect(28,47,225,22),"HEALTH "+Mathf.CeilToInt(health)+" / 100");
  RectFill(new Rect(28,74,215,12),new Color(.20f,.24f,.27f));RectFill(new Rect(28,74,215*Mathf.Clamp01(health/100),12),new Color(.38f,.8f,.28f));
  if(!Alive){RectFill(new Rect(0,0,Screen.width,Screen.height),new Color(0,0,0,.45f));GUI.Box(new Rect(Screen.width/2-150,Screen.height/2-65,300,130),"MISSION FAILED");if(GUI.Button(new Rect(Screen.width/2-100,Screen.height/2,200,38),"RESTART / ENTER"))RestartMission();return;}
  if(PracticeMode||Time.time<protectedUntil)GUI.Label(new Rect(28,105,300,26),PracticeMode?"PRACTICE MODE / F6":"SPAWN PROTECTION "+Mathf.CeilToInt(protectedUntil-Time.time)+"s");
  if(!aiming&&!fullMap)DrawMap(new Rect(Screen.width-162,88,144,144),80,false);
  if(aiming&&!vehicle){float r=Mathf.Min(Screen.width,Screen.height)*.40f;float x=Screen.width/2f,y=Screen.height/2f;var old=GUI.color;GUI.color=new Color(0,0,0,.92f);GUI.DrawTexture(new Rect(0,0,x-r,Screen.height),Texture2D.whiteTexture);GUI.DrawTexture(new Rect(x+r,0,Screen.width-x-r,Screen.height),Texture2D.whiteTexture);GUI.DrawTexture(new Rect(x-r,0,2*r,y-r),Texture2D.whiteTexture);GUI.DrawTexture(new Rect(x-r,y+r,2*r,Screen.height-y-r),Texture2D.whiteTexture);GUI.color=Color.black;GUI.DrawTexture(new Rect(x-r,y,2*r,2),Texture2D.whiteTexture);GUI.DrawTexture(new Rect(x,y-r,2,2*r),Texture2D.whiteTexture);GUI.color=old;GUI.Label(new Rect(x+12,y+10,100,24),zooms[zoomIndex]+"x");}else GUI.Label(new Rect(Screen.width/2-7,Screen.height/2-12,20,24),"+");
  GUI.Box(new Rect(Screen.width-205,18,187,62),reloadTime>0?"RELOADING":"AR  "+ammo+" / "+reserve+"\nR reload • Z zoom");
  if(fullMap){float size=Mathf.Min(Screen.width,Screen.height)*.72f;DrawMap(new Rect((Screen.width-size)/2,(Screen.height-size)/2,size,size),512,true);}
  GUI.Box(new Rect(18,Screen.height-76,Mathf.Min(720,Screen.width-36),54),vehicle?"WASD drive | Space brake | E exit • "+Mathf.RoundToInt(vehicle.Speed*3.6f)+" km/h":"WASD | LMB fire | RMB/Q scope | Z zoom | V view | E SUV | F6 practice");
 }
}
}
