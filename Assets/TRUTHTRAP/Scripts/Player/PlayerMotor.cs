using UnityEngine;
namespace TruthTrap {
[RequireComponent(typeof(CharacterController))]
public class PlayerMotor : MonoBehaviour {
[SerializeField] private Transform cameraPivot;
[SerializeField] private float walkSpeed=5f, sprintSpeed=8f, jumpHeight=1.3f, gravity=-20f, mouseSensitivity=2f, maxLookAngle=80f;
private CharacterController controller; private Vector3 verticalVelocity; private float pitch;
private void Awake(){controller=GetComponent<CharacterController>(); if(cameraPivot==null&&Camera.main!=null)cameraPivot=Camera.main.transform; Cursor.lockState=CursorLockMode.Locked; Cursor.visible=false;}
private void Update(){if(Input.GetKeyDown(KeyCode.Escape)){Cursor.lockState=CursorLockMode.None;Cursor.visible=true;} if(Input.GetMouseButtonDown(0)&&Cursor.lockState!=CursorLockMode.Locked){Cursor.lockState=CursorLockMode.Locked;Cursor.visible=false;} Look(); Move();}
private void Look(){if(cameraPivot==null||Cursor.lockState!=CursorLockMode.Locked)return; transform.Rotate(Vector3.up*(Input.GetAxis("Mouse X")*mouseSensitivity)); pitch=Mathf.Clamp(pitch-Input.GetAxis("Mouse Y")*mouseSensitivity,-maxLookAngle,maxLookAngle); cameraPivot.localRotation=Quaternion.Euler(pitch,0,0);}
private void Move(){Vector3 d=(transform.right*Input.GetAxisRaw("Horizontal")+transform.forward*Input.GetAxisRaw("Vertical")).normalized; float s=Input.GetKey(KeyCode.LeftShift)?sprintSpeed:walkSpeed; controller.Move(d*s*Time.deltaTime); if(controller.isGrounded&&verticalVelocity.y<0)verticalVelocity.y=-2f; if(controller.isGrounded&&Input.GetButtonDown("Jump"))verticalVelocity.y=Mathf.Sqrt(jumpHeight*-2f*gravity); verticalVelocity.y+=gravity*Time.deltaTime; controller.Move(verticalVelocity*Time.deltaTime);}
}}
