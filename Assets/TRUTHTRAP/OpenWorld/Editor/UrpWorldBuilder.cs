#if UNITY_EDITOR
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEditor.Animations;
using System.Linq;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;
using System.IO;
using System.Collections.Generic;

namespace TruthTrap.OpenWorld.EditorTools {
public static class UrpWorldBuilder {
 const string Root="Assets/TRUTHTRAP/OpenWorld";
 const string Art=Root+"/Art";
 const string Gen=Root+"/Generated";
 const int Size=1024;
 static Terrain ground;
 static System.Random rng;
 static Material plaster,roof,wood,glass,asphalt,stone,steel,rubber;
 static float R(float a,float b)=>(float)(a+(b-a)*rng.NextDouble());
 static float H(float x,float z)=>ground.SampleHeight(new Vector3(x,0,z))+ground.transform.position.y;
 [MenuItem("ROBOT APOCALYPSE/Build URP Open World")]
 public static void Build(){
  if(!(GraphicsSettings.currentRenderPipeline is UniversalRenderPipelineAsset)){if(Application.isBatchMode)throw new System.InvalidOperationException("URP project required");EditorUtility.DisplayDialog("URP required","Open this source in a Universal 3D (URP) project before building.","OK");return;}
  if(!Application.isBatchMode&&!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo())return;
  rng=new System.Random(405);Directory.CreateDirectory(Gen);AssetDatabase.Refresh();
  var scene=EditorSceneManager.NewScene(NewSceneSetup.EmptyScene,NewSceneMode.Single);
  plaster=Mat("Plaster",new Color(.69f,.65f,.55f),0,.35f,"wall");
  roof=Mat("Roof",new Color(.38f,.20f,.13f),0,.28f,"brick");
  wood=Mat("Wood",new Color(.31f,.23f,.15f),0,.2f,null);
  glass=Mat("Glass",new Color(.12f,.19f,.24f),.25f,.82f,null);
  asphalt=Mat("Asphalt",new Color(.73f,.72f,.68f),0,.18f,"road");
  stone=Mat("Stone",new Color(.57f,.56f,.53f),0,.25f,"wall");
  steel=Mat("Vehicle paint",new Color(.25f,.32f,.20f),.55f,.55f,null);
  rubber=Mat("Rubber",new Color(.045f,.045f,.04f),0,.17f,null);
  CreateTerrain();CreateLight();
  Road(Vector3.zero,Vector3.forward,1000,8);Road(Vector3.zero,Vector3.right,1000,7);
  Road(new Vector3(180,0,0),Vector3.forward,850,5);Road(new Vector3(-180,0,0),Vector3.forward,850,5);
  Road(new Vector3(0,0,180),Vector3.right,850,5);Road(new Vector3(0,0,-180),Vector3.right,850,5);
  for(int i=0;i<30;i++){float x=(i%2==0?1:-1)*(20+(i/14)*27),z=-117+(i/2%14)*18;House(x,z,i);}
  for(int i=0;i<24;i++){float x=(i%2==0?1:-1)*(202+(i/12)*28),z=-118+(i/2%12)*21;House(x,z,i+5);}
  for(int i=0;i<320;i++){
   float x=R(-465,465),z=R(-465,465);
   if(RoadDistance(x,z)<12||Mathf.Abs(x)<78&&Mathf.Abs(z)<155||Mathf.Abs(Mathf.Abs(x)-220)<65&&Mathf.Abs(z)<150)continue;
   if(Mathf.Abs(x)<150&&Mathf.Abs(z)<150&&Mathf.Abs(x)<80)continue;
   Nature(x,z,i);
  }
  for(int i=0;i<45;i++){float x=R(-455,455),z=R(-455,455);if(RoadDistance(x,z)<10||Mathf.Abs(x)<90&&Mathf.Abs(z)<160)continue;var prop=ArtModel("rock",null,new Vector3(x,H(x,z),z),R(1,3),false);if(prop)prop.transform.rotation=Quaternion.Euler(0,R(0,360),0);}
  var player=new GameObject("Human Player");player.transform.position=new Vector3(0,H(0,0)+1.05f,0);player.tag="Player";
  var cc=player.AddComponent<CharacterController>();cc.height=1.85f;cc.radius=.43f;cc.center=Vector3.zero;cc.stepOffset=.3f;
  var human=player.AddComponent<WorldPlayer>();human.visual=Visual("soldier",player.transform,1.84f,PrimitiveType.Capsule,steel).transform;
  var hand=human.visual.GetComponentsInChildren<Transform>(true).FirstOrDefault(t=>{string n=t.name.ToLowerInvariant().Replace("_","").Replace(" ","");return n.EndsWith("righthand")||n.EndsWith("handr");});
  if(hand){var gun=ArtModel("ar",hand,Vector3.zero,.85f,false);if(gun){gun.transform.localRotation=Quaternion.Euler(0,90,0);human.weaponVisual=gun.transform;}}
  var cam=new GameObject("Third Person Camera");cam.tag="MainCamera";cam.transform.position=new Vector3(0,4,-6);
  human.view=cam.AddComponent<Camera>();human.view.farClipPlane=1100;human.view.fieldOfView=65;cam.AddComponent<AudioListener>();cam.AddComponent<UniversalAdditionalCameraData>().renderPostProcessing=true;
  for(int i=0;i<8;i++){float x=(i%2==0?1:-1)*(7+(i/4)*180),z=24+(i/2%2)*40+(i/4)*90;Car(x,z,i);}
  string[] kinds={"robot","scout","heavy","gunner","drone","boss"};
  for(int i=0;i<18;i++){float a=i*Mathf.PI*2/18,r=44+(i%3)*30;float x=Mathf.Sin(a)*r,z=Mathf.Cos(a)*r;
   if(Mathf.Abs(x)>14&&Mathf.Abs(x)<75&&Mathf.Abs(z)<145)x=Mathf.Sign(x)*88;
   var bot=new GameObject("AI "+kinds[i%6]);bot.transform.position=new Vector3(x,H(x,z)+1.05f,z);
   var c=bot.AddComponent<CharacterController>();c.height=1.9f;c.radius=.44f;
   var ai=bot.AddComponent<WorldRobot>();ai.player=human;ai.health=i%6==5?250:100;ai.speed=i%6==1?4.2f:2.8f;ai.visual=Visual(kinds[i%6],bot.transform,i%6==5?2.9f:1.9f,PrimitiveType.Capsule,stone).transform;
  }
  if(!EditorSceneManager.SaveScene(scene,Gen+"/OpenWorld.unity"))throw new System.InvalidOperationException("Scene save failed");AssetDatabase.SaveAssets();
  var scenes=new List<EditorBuildSettingsScene>(EditorBuildSettings.scenes);if(!scenes.Exists(x=>x.path==Gen+"/OpenWorld.unity")){scenes.Add(new EditorBuildSettingsScene(Gen+"/OpenWorld.unity",true));EditorBuildSettings.scenes=scenes.ToArray();}
  Selection.activeGameObject=player;Debug.Log("RA_WORLD_BUILD_COMPLETE");if(!Application.isBatchMode)EditorUtility.DisplayDialog("ROBOT APOCALYPSE","OpenWorld scene saved. Press Play. Imported art is used when present; missing models use placeholders.","OK");
 }
 static float RoadDistance(float x,float z)=>Mathf.Min(Mathf.Abs(x),Mathf.Abs(z),Mathf.Abs(Mathf.Abs(x)-180),Mathf.Abs(Mathf.Abs(z)-180));
 static Texture2D Tex(string name,string kind){
  foreach(string ext in new[]{".jpg",".png",".webp"})foreach(string prefix in new[]{"real-",""}){var t=AssetDatabase.LoadAssetAtPath<Texture2D>(Art+"/Textures/"+prefix+name+"-"+kind+ext);if(t)return t;}
  return null;
 }
 static Material Mat(string name,Color color,float metallic,float smooth,string tex){
  string path=Gen+"/"+name+".mat";var m=AssetDatabase.LoadAssetAtPath<Material>(path);
  if(!m){m=new Material(Shader.Find("Universal Render Pipeline/Lit"));AssetDatabase.CreateAsset(m,path);}
  m.SetColor("_BaseColor",color);m.SetFloat("_Metallic",metallic);m.SetFloat("_Smoothness",smooth);
  if(tex!=null){var t=Tex(tex,"diff");if(t){m.SetTexture("_BaseMap",t);m.SetTextureScale("_BaseMap",new Vector2(2,2));}var n=Tex(tex,"normal");if(n){m.SetTexture("_BumpMap",n);m.EnableKeyword("_NORMALMAP");}}
  EditorUtility.SetDirty(m);return m;
 }
 static TerrainLayer Layer(string name,Color color,string texture,float tile){
  string p=Gen+"/"+name+".terrainlayer";var l=AssetDatabase.LoadAssetAtPath<TerrainLayer>(p);
  if(!l){l=new TerrainLayer();AssetDatabase.CreateAsset(l,p);}
  var tex=Tex(texture,"diff");if(!tex){string tp=Gen+"/"+name+".asset";tex=AssetDatabase.LoadAssetAtPath<Texture2D>(tp);if(!tex){tex=new Texture2D(4,4);var px=new Color[16];for(int i=0;i<16;i++)px[i]=color*R(.8f,1.1f);tex.SetPixels(px);tex.Apply();AssetDatabase.CreateAsset(tex,tp);}}
  l.diffuseTexture=tex;l.normalMapTexture=Tex(texture,"normal");l.tileSize=new Vector2(tile,tile);EditorUtility.SetDirty(l);return l;
 }
 static void CreateTerrain(){
  string path=Gen+"/Terrain.asset";var data=AssetDatabase.LoadAssetAtPath<TerrainData>(path);if(!data){data=new TerrainData();AssetDatabase.CreateAsset(data,path);}
  data.heightmapResolution=513;data.size=new Vector3(Size,90,Size);var h=new float[513,513];
  for(int z=0;z<513;z++)for(int x=0;x<513;x++){
   float wx=x*2-512,wz=z*2-512;
   float noise=Mathf.PerlinNoise(x*.013f+17,z*.013f+5)*.23f+Mathf.PerlinNoise(x*.047f+42,z*.047f)*.035f;
   float town=Mathf.SmoothStep(0,1,Mathf.Clamp01((Mathf.Max(Mathf.Abs(wx),Mathf.Abs(wz))-150)/200));
   float road=Mathf.SmoothStep(0,1,Mathf.Clamp01((RoadDistance(wx,wz)-5)/25));
   h[z,x]=.025f+noise*town*road;
  }
  data.SetHeights(0,0,h);data.terrainLayers=new[]{Layer("Grass",new Color(.30f,.43f,.23f),"forest",5),Layer("Soil",new Color(.45f,.38f,.27f),"wall",5),Layer("Road",new Color(.35f,.35f,.32f),"road",6)};
  data.alphamapResolution=256;var mix=new float[256,256,3];
  for(int z=0;z<256;z++)for(int x=0;x<256;x++){float wx=x*4-512,wz=z*4-512;float r=1-Mathf.SmoothStep(0,1,Mathf.Clamp01((RoadDistance(wx,wz)-3)/5));float dirt=(1-r)*Mathf.PerlinNoise(x*.09f,z*.09f)*.55f;mix[z,x,0]=1-r-dirt;mix[z,x,1]=dirt;mix[z,x,2]=r;}
  data.SetAlphamaps(0,0,mix);EditorUtility.SetDirty(data);
  ground=Terrain.CreateTerrainGameObject(data).GetComponent<Terrain>();ground.name="1024m open terrain";ground.transform.position=new Vector3(-512,0,-512);
  ground.heightmapPixelError=10;ground.basemapDistance=140;ground.detailObjectDistance=65;string terrainMatPath=Gen+"/TerrainMaterial.mat";var terrainMat=AssetDatabase.LoadAssetAtPath<Material>(terrainMatPath);if(!terrainMat){terrainMat=new Material(Shader.Find("Universal Render Pipeline/Terrain/Lit"));AssetDatabase.CreateAsset(terrainMat,terrainMatPath);}ground.materialTemplate=terrainMat;
 }
 static void CreateLight(){
  var sun=new GameObject("Sun").AddComponent<Light>();sun.type=LightType.Directional;sun.color=new Color(1,.93f,.82f);sun.intensity=1.65f;sun.shadowStrength=.72f;sun.shadows=LightShadows.Soft;sun.transform.rotation=Quaternion.Euler(48,-34,0);RenderSettings.sun=sun;
  RenderSettings.ambientMode=AmbientMode.Flat;RenderSettings.ambientLight=new Color(.62f,.65f,.69f);
  var fill=new GameObject("Soft daylight fill").AddComponent<Light>();fill.type=LightType.Directional;fill.color=new Color(.72f,.83f,1);fill.intensity=.38f;fill.shadows=LightShadows.None;fill.transform.rotation=Quaternion.Euler(36,145,0);
  var skyShader=Shader.Find("Skybox/Procedural");if(skyShader){var sky=AssetDatabase.LoadAssetAtPath<Material>(Gen+"/Sky.mat");if(!sky){sky=new Material(skyShader);AssetDatabase.CreateAsset(sky,Gen+"/Sky.mat");}sky.SetFloat("_AtmosphereThickness",1.1f);RenderSettings.skybox=sky;EditorUtility.SetDirty(sky);}
  RenderSettings.fog=true;RenderSettings.fogColor=new Color(.62f,.72f,.79f);RenderSettings.fogMode=FogMode.ExponentialSquared;RenderSettings.fogDensity=.0015f;
  string p=Gen+"/WorldVolume.asset";var profile=AssetDatabase.LoadAssetAtPath<VolumeProfile>(p);
  if(!profile){profile=ScriptableObject.CreateInstance<VolumeProfile>();AssetDatabase.CreateAsset(profile,p);}
  if(!profile.TryGet<Tonemapping>(out var tone))tone=profile.Add<Tonemapping>(true);tone.mode.Override(TonemappingMode.ACES);
  if(!profile.TryGet<ColorAdjustments>(out var colors))colors=profile.Add<ColorAdjustments>(true);colors.postExposure.Override(.35f);colors.contrast.Override(4);colors.saturation.Override(8);
  if(!profile.TryGet<Bloom>(out var bloom))bloom=profile.Add<Bloom>(true);bloom.intensity.Override(.12f);bloom.threshold.Override(1.2f);
  foreach(var component in profile.components){if(!AssetDatabase.Contains(component))AssetDatabase.AddObjectToAsset(component,profile);EditorUtility.SetDirty(component);}
  var volume=new GameObject("Global color grading").AddComponent<Volume>();volume.isGlobal=true;volume.sharedProfile=profile;EditorUtility.SetDirty(profile);
  QualitySettings.shadowDistance=90;QualitySettings.vSyncCount=0;
 }
 static GameObject Piece(string name,Transform parent,Vector3 pos,Vector3 scale,Material m,PrimitiveType type=PrimitiveType.Cube,bool collider=true){
  var g=GameObject.CreatePrimitive(type);g.name=name;g.transform.SetParent(parent,false);g.transform.localPosition=pos;g.transform.localScale=scale;g.GetComponent<Renderer>().sharedMaterial=m;if(!collider)Object.DestroyImmediate(g.GetComponent<Collider>());return g;
 }
 static void Road(Vector3 center,Vector3 axis,int length,float width){
  // Conforming strip with metre-based UVs, not a stretched solid cube.
  var v=new List<Vector3>();var uv=new List<Vector2>();var tri=new List<int>();Vector3 right=Vector3.Cross(Vector3.up,axis);
  int n=length/4;for(int i=0;i<=n;i++){var p=center+axis*(-length/2f+i*4);for(int j=0;j<2;j++){var q=p+right*((j-.5f)*width);q.y=H(q.x,q.z)+.055f;v.Add(q);uv.Add(new Vector2(j*width/5,i*4/5f));}if(i<n){int k=i*2;tri.AddRange(new[]{k,k+2,k+1,k+1,k+2,k+3});}}
  var mesh=new Mesh();mesh.SetVertices(v);mesh.SetUVs(0,uv);mesh.SetTriangles(tri,0);mesh.RecalculateNormals();var go=new GameObject("Conforming road");go.AddComponent<MeshFilter>().sharedMesh=mesh;go.AddComponent<MeshRenderer>().sharedMaterial=asphalt;
  string roadAssetPath=AssetDatabase.GenerateUniqueAssetPath(Gen+"/Road.asset");AssetDatabase.CreateAsset(mesh,roadAssetPath);
 }
 static GameObject ArtModel(string key,Transform parent,Vector3 position,float size,bool height){
  GameObject asset=null;foreach(string ext in new[]{".prefab",".glb",".fbx"}){asset=AssetDatabase.LoadAssetAtPath<GameObject>(Art+"/Models/"+key+ext);if(asset)break;}if(!asset)return null;
  var wrapper=new GameObject(key+" Art");wrapper.transform.SetParent(parent,false);wrapper.transform.localPosition=position;var child=Object.Instantiate(asset,wrapper.transform);child.transform.localPosition=Vector3.zero;
  foreach(var col in child.GetComponentsInChildren<Collider>())Object.DestroyImmediate(col);
  var rr=child.GetComponentsInChildren<Renderer>();if(rr.Length==0){Object.DestroyImmediate(wrapper);return null;}Bounds b=rr[0].bounds;foreach(var r in rr)b.Encapsulate(r.bounds);
  float d=height?b.size.y:Mathf.Max(b.size.x,b.size.z);if(d<.001f){Object.DestroyImmediate(wrapper);return null;}
  float scale=size/d;child.transform.localScale*=scale;rr=child.GetComponentsInChildren<Renderer>();b=rr[0].bounds;foreach(var r in rr)b.Encapsulate(r.bounds);
  child.transform.position+=wrapper.transform.position-new Vector3(b.center.x,b.min.y,b.center.z);return wrapper;
 }
 static GameObject Visual(string key,Transform p,float h,PrimitiveType fallback,Material m){
  var art=ArtModel(key,p,new Vector3(0,-.95f,0),h,true);if(art){ConfigureAnimation(key,art);return art;}
  return Piece("PLACEHOLDER "+key,p,Vector3.zero,new Vector3(.65f,h/2,.65f),m,fallback,false);
 }
 static void ConfigureAnimation(string key,GameObject art){
  string path=Art+"/Models/"+key+".glb";if(!File.Exists(path))return;
  var clips=AssetDatabase.LoadAllAssetsAtPath(path).OfType<AnimationClip>().Where(c=>!c.name.StartsWith("__preview__")).ToArray();
  var idle=clips.FirstOrDefault(c=>c.name.ToLowerInvariant().Contains("aim_idle"))??clips.FirstOrDefault(c=>c.name.ToLowerInvariant().Contains("idle")||c.name.ToLowerInvariant().Contains("sentinel"));
  var walk=clips.FirstOrDefault(c=>c.name.ToLowerInvariant().Contains("aim_run"))??clips.FirstOrDefault(c=>c.name.ToLowerInvariant().Contains("walk")||c.name.ToLowerInvariant().Contains("run"));
  if(!idle&&!walk){Debug.LogWarning("No recognised animation clips for "+key);return;}
  idle=idle?idle:walk;walk=walk?walk:idle;
  var driver=art.AddComponent<WorldLocomotion>();
  if(idle.legacy&&walk.legacy){var legacy=art.GetComponentInChildren<Animation>();if(!legacy&&art.transform.childCount>0)legacy=art.transform.GetChild(0).gameObject.AddComponent<Animation>();if(legacy){legacy.AddClip(idle,"RA_Idle");legacy.AddClip(walk,"RA_Move");legacy["RA_Idle"].wrapMode=WrapMode.Loop;legacy["RA_Move"].wrapMode=WrapMode.Loop;legacy.playAutomatically=false;driver.legacy=legacy;driver.idleName="RA_Idle";driver.moveName="RA_Move";}return;}
  if(idle.legacy||walk.legacy){Debug.LogWarning("Mixed animation import modes: "+key);return;}
  string cp=Gen+"/"+key+"-Locomotion.controller";
  var controller=AssetDatabase.LoadAssetAtPath<AnimatorController>(cp);
  if(!controller){
   controller=AnimatorController.CreateAnimatorControllerAtPath(cp);controller.AddParameter("Moving",AnimatorControllerParameterType.Bool);
   var sm=controller.layers[0].stateMachine;var a=sm.AddState("Idle");a.motion=idle;var m=sm.AddState("Move");m.motion=walk;sm.defaultState=a;
   var t=a.AddTransition(m);t.hasExitTime=false;t.duration=.12f;t.AddCondition(AnimatorConditionMode.If,0,"Moving");
   var back=m.AddTransition(a);back.hasExitTime=false;back.duration=.12f;back.AddCondition(AnimatorConditionMode.IfNot,0,"Moving");
  }
  var animator=art.GetComponentInChildren<Animator>();if(!animator&&art.transform.childCount>0)animator=art.transform.GetChild(0).gameObject.AddComponent<Animator>();
  if(animator){animator.runtimeAnimatorController=controller;animator.applyRootMotion=false;driver.animator=animator;}
 }
 static void House(float x,float z,int index){
  var g=new GameObject("Village house "+index);g.transform.position=new Vector3(x,H(x,z),z);float w=7+index%3,d=8,h=index%3==0?5.5f:3.3f;
  var imported=ArtModel("house"+(index%3+1),g.transform,Vector3.zero,w,false);
  if(imported){var c=g.AddComponent<BoxCollider>();c.size=new Vector3(w,h,d);c.center=new Vector3(0,h/2,0);return;}
  Piece("Walls",g.transform,new Vector3(0,h/2,0),new Vector3(w,h,d),plaster);
  foreach(int sign in new[]{-1,1}){var r=Piece("Sloping roof",g.transform,new Vector3(sign*w/4,h+.65f,0),new Vector3(w*.55f,.15f,d+.5f),roof);r.transform.localRotation=Quaternion.Euler(0,0,-sign*19);}
  Piece("Door",g.transform,new Vector3(0,1.1f,-d/2-.03f),new Vector3(1.05f,2.2f,.08f),wood,PrimitiveType.Cube,false);
  for(float y=1.65f;y<h-.3f;y+=2.65f)foreach(int sign in new[]{-1,1}){Piece("Window",g.transform,new Vector3(sign*w*.27f,y,-d/2-.04f),new Vector3(1.25f,1.3f,.08f),glass,PrimitiveType.Cube,false);Piece("Sill",g.transform,new Vector3(sign*w*.27f,y-.7f,-d/2-.1f),new Vector3(1.4f,.14f,.22f),stone,PrimitiveType.Cube,false);}
  g.isStatic=true;
 }
 static void Nature(float x,float z,int i){
  var pos=new Vector3(x,H(x,z),z);float h=R(5,9);
  var tree=ArtModel("tree"+(i%3+1),null,pos,h,true);
  if(tree){var c=tree.AddComponent<CapsuleCollider>();c.height=h*.65f;c.radius=.35f;c.center=new Vector3(0,c.height/2,0);tree.isStatic=true;return;}
  var trunk=Piece("Tree trunk",null,pos+Vector3.up*h*.3f,new Vector3(.42f,h*.3f,.42f),wood,PrimitiveType.Cylinder);
  var green=AssetDatabase.LoadAssetAtPath<Material>(Gen+"/Foliage.mat");if(!green)green=Mat("Foliage",new Color(.20f,.36f,.13f),0,.15f,null);
  Piece("Tree crown",null,pos+Vector3.up*h*.7f,new Vector3(h*.6f,h*.75f,h*.6f),green,PrimitiveType.Sphere,false);trunk.isStatic=true;
 }
 static void Car(float x,float z,int index){
  var g=new GameObject("Driveable SUV "+index);g.transform.position=new Vector3(x,H(x,z)+.12f,z);
  var b=g.AddComponent<BoxCollider>();b.center=new Vector3(0,1,0);b.size=new Vector3(2,1.85f,4.4f);
  var rb=g.AddComponent<Rigidbody>();rb.mass=1350;g.AddComponent<WorldVehicle>();
  var art=ArtModel("suv",g.transform,Vector3.zero,4.4f,false);if(art){var bounds=art.GetComponentInChildren<Renderer>().bounds;if(bounds.size.x>bounds.size.z)art.transform.localRotation=Quaternion.Euler(0,90,0);return;}
  Piece("Body",g.transform,new Vector3(0,.85f,0),new Vector3(1.9f,.7f,4.3f),steel,PrimitiveType.Cube,false);
  Piece("Cabin",g.transform,new Vector3(0,1.52f,-.4f),new Vector3(1.65f,.7f,2.2f),glass,PrimitiveType.Cube,false);
  foreach(int side in new[]{-1,1})foreach(int front in new[]{-1,1}){var wheel=Piece("Wheel",g.transform,new Vector3(side*.95f,.4f,front*1.3f),new Vector3(.8f,.16f,.8f),rubber,PrimitiveType.Cylinder,false);wheel.transform.localRotation=Quaternion.Euler(0,0,90);}
 }
}
}
#endif
