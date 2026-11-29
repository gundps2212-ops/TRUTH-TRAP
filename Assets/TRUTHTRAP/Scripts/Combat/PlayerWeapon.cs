using UnityEngine;
namespace TruthTrap {
public class PlayerWeapon:MonoBehaviour {
[SerializeField] private Camera aimCamera; [SerializeField] private float damage=25f,range=100f,shotsPerSecond=5f; [SerializeField] private LayerMask hitMask=~0; private float nextShotTime;
private void Awake(){if(aimCamera==null)aimCamera=Camera.main;}
private void Update(){if(Input.GetMouseButton(0)&&Time.time>=nextShotTime){nextShotTime=Time.time+1f/Mathf.Max(.1f,shotsPerSecond);Fire();}}
public void Fire(){if(aimCamera==null)return; Ray ray=aimCamera.ViewportPointToRay(new Vector3(.5f,.5f,0)); if(Physics.Raycast(ray,out RaycastHit hit,range,hitMask,QueryTriggerInteraction.Ignore)){Health h=hit.collider.GetComponentInParent<Health>(); if(h!=null)h.TakeDamage(damage); Debug.DrawLine(ray.origin,hit.point,Color.cyan,.5f);}}
}}
