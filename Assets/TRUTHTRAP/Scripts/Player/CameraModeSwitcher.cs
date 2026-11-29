using UnityEngine;
namespace TruthTrap {
public class CameraModeSwitcher:MonoBehaviour {
[SerializeField] private Transform cameraTransform;[SerializeField] private Vector3 firstPersonLocalPosition=Vector3.zero;[SerializeField] private Vector3 thirdPersonLocalPosition=new Vector3(0f,0f,-4f);[SerializeField] private float transitionSpeed=10f;[SerializeField] private KeyCode switchKey=KeyCode.V;
public bool IsFirstPerson{get;private set;}=true;private void Awake(){if(cameraTransform==null&&Camera.main!=null)cameraTransform=Camera.main.transform;ApplyPosition(true);}
private void Update(){if(Input.GetKeyDown(switchKey)){IsFirstPerson=!IsFirstPerson;}ApplyPosition(false);}
private void ApplyPosition(bool instant){if(cameraTransform==null)return;Vector3 target=IsFirstPerson?firstPersonLocalPosition:thirdPersonLocalPosition;cameraTransform.localPosition=instant?target:Vector3.Lerp(cameraTransform.localPosition,target,Time.deltaTime*transitionSpeed);}
}}
