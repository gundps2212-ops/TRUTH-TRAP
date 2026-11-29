#if UNITY_EDITOR
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

namespace TruthTrap.EditorTools {
public static class DemoSceneBuilder {
[MenuItem("TRUTH-TRAP/Build Playable Arena Scene")]
public static void BuildArena(){
if(!AssetDatabase.IsValidFolder("Assets/TRUTHTRAP/Scenes"))AssetDatabase.CreateFolder("Assets/TRUTHTRAP","Scenes");
EditorSceneManager.NewScene(NewSceneSetup.EmptyScene,NewSceneMode.Single);
RenderSettings.ambientLight=new Color(.32f,.38f,.48f);
GameObject light=new GameObject("Directional Light");var sun=light.AddComponent<Light>();sun.type=LightType.Directional;sun.intensity=1.25f;light.transform.rotation=Quaternion.Euler(50,-30,0);
Material floorMat=MakeMaterial(new Color(.12f,.17f,.22f));Material wallMat=MakeMaterial(new Color(.2f,.27f,.34f));Material playerMat=MakeMaterial(new Color(.1f,.65f,.9f));Material botMat=MakeMaterial(new Color(.8f,.18f,.16f));
GameObject floor=GameObject.CreatePrimitive(PrimitiveType.Plane);floor.name="Arena Floor";floor.transform.localScale=new Vector3(5,1,5);floor.GetComponent<Renderer>().sharedMaterial=floorMat;
CreateBlock("Cover A",new Vector3(3,1,2),new Vector3(2,2,1),wallMat);CreateBlock("Cover B",new Vector3(-3,1,-2),new Vector3(2,2,1),wallMat);
CreateBlock("Wall North",new Vector3(0,1,24),new Vector3(50,3,1),wallMat);CreateBlock("Wall South",new Vector3(0,1,-24),new Vector3(50,3,1),wallMat);CreateBlock("Wall East",new Vector3(24,1,0),new Vector3(1,3,50),wallMat);CreateBlock("Wall West",new Vector3(-24,1,0),new Vector3(1,3,50),wallMat);
GameObject player=GameObject.CreatePrimitive(PrimitiveType.Capsule);player.name="Player";player.tag="Player";player.transform.position=new Vector3(0,1,0);Object.DestroyImmediate(player.GetComponent<CapsuleCollider>());player.AddComponent<CharacterController>();player.AddComponent<TruthTrap.Health>();var motor=player.AddComponent<TruthTrap.PlayerMotor>();var pivot=new GameObject("CameraPivot").transform;pivot.SetParent(player.transform);pivot.localPosition=new Vector3(0,.55f,0);GameObject cam=new GameObject("Main Camera");cam.tag="MainCamera";cam.transform.SetParent(pivot);cam.transform.localPosition=Vector3.zero;cam.AddComponent<Camera>();cam.AddComponent<AudioListener>();SerializedObject motorSO=new SerializedObject(motor);motorSO.FindProperty("cameraPivot").objectReferenceValue=pivot;motorSO.ApplyModifiedProperties();var switcher=player.AddComponent<TruthTrap.CameraModeSwitcher>();SerializedObject switchSO=new SerializedObject(switcher);switchSO.FindProperty("cameraTransform").objectReferenceValue=cam.transform;switchSO.ApplyModifiedProperties();
var loadout=player.AddComponent<TruthTrap.WeaponLoadout>();SerializedObject loadSO=new SerializedObject(loadout);loadSO.FindProperty("aimCamera").objectReferenceValue=cam.GetComponent<Camera>();loadSO.ApplyModifiedProperties();
GameObject missionGO=new GameObject("Mission Manager");var mission=missionGO.AddComponent<TruthTrap.MissionManager>();SerializedObject missionSO=new SerializedObject(mission);missionSO.FindProperty("requiredEnemies").intValue=3;missionSO.ApplyModifiedProperties();
for(int i=0;i<3;i++){GameObject bot=GameObject.CreatePrimitive(PrimitiveType.Capsule);bot.name="AI Scout "+(i+1);bot.transform.position=new Vector3((i-1)*5,1,10+i*2);bot.GetComponent<Renderer>().sharedMaterial=botMat;bot.AddComponent<TruthTrap.Health>();bot.AddComponent<TruthTrap.SimpleArenaBotAI>();var relay=bot.AddComponent<TruthTrap.EnemyDeathRelay>();SerializedObject relaySO=new SerializedObject(relay);relaySO.FindProperty("missionManager").objectReferenceValue=mission;relaySO.ApplyModifiedProperties();}
BuildHUD();
EditorSceneManager.SaveScene(SceneManager.GetActiveScene(),"Assets/TRUTHTRAP/Scenes/PrototypeArena.unity");AssetDatabase.SaveAssets();EditorUtility.DisplayDialog("TRUTH-TRAP","Prototype Arena created. Open Assets/TRUTHTRAP/Scenes/PrototypeArena.unity and press Play.","OK");
}
private static void CreateBlock(string n,Vector3 p,Vector3 s,Material m){GameObject g=GameObject.CreatePrimitive(PrimitiveType.Cube);g.name=n;g.transform.position=p;g.transform.localScale=s;g.GetComponent<Renderer>().sharedMaterial=m;}
private static Material MakeMaterial(Color c){Shader sh=Shader.Find("Standard");if(sh==null)sh=Shader.Find("Universal Render Pipeline/Lit");Material m=new Material(sh);m.color=c;return m;}
private static void BuildHUD(){GameObject canvasGO=new GameObject("Gameplay HUD",typeof(Canvas),typeof(CanvasScaler),typeof(GraphicRaycaster));Canvas canvas=canvasGO.GetComponent<Canvas>();canvas.renderMode=RenderMode.ScreenSpaceOverlay;var scaler=canvasGO.GetComponent<CanvasScaler>();scaler.uiScaleMode=CanvasScaler.ScaleMode.ScaleWithScreenSize;scaler.referenceResolution=new Vector2(1920,1080);AddText(canvasGO.transform,"TRUTH // TRAP",new Vector2(30,-25),new Vector2(400,50),24,TextAnchor.UpperLeft);AddText(canvasGO.transform,"WASD Move   |   Mouse Aim   |   LMB Fire   |   V Camera   |   R Reload",new Vector2(30,30),new Vector2(900,40),18,TextAnchor.LowerLeft);}
private static void AddText(Transform parent,string value,Vector2 pos,Vector2 size,int fontSize,TextAnchor anchor){GameObject go=new GameObject(value,typeof(RectTransform),typeof(Text));go.transform.SetParent(parent,false);RectTransform rt=go.GetComponent<RectTransform>();rt.anchorMin=new Vector2(0,1);rt.anchorMax=new Vector2(0,1);rt.pivot=new Vector2(0,1);rt.anchoredPosition=pos;rt.sizeDelta=size;Text t=go.GetComponent<Text>();t.text=value;t.font=Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");t.fontSize=fontSize;t.color=Color.white;t.alignment=anchor;}
}
}
#endif
