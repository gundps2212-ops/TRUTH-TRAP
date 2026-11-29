using System.Collections;using UnityEngine;
namespace TruthTrap {
[System.Serializable] public class WeaponSlot {public string weaponName="Assault Rifle";public float damage=20f,range=100f,fireRate=8f;public int magazineSize=30,reserveAmmo=120;}
public class WeaponLoadout:MonoBehaviour {
[SerializeField] private Camera aimCamera;[SerializeField] private WeaponSlot[] weapons;[SerializeField] private int startingWeapon;[SerializeField] private float reloadDuration=1.4f;private int index,ammoInMagazine;private float nextShot;private bool reloading;
public string CurrentWeaponName=>weapons!=null&&weapons.Length>0?weapons[index].weaponName:"No Weapon";public int AmmoInMagazine=>ammoInMagazine;public int ReserveAmmo=>weapons!=null&&weapons.Length>0?weapons[index].reserveAmmo:0;
private void Awake(){if(aimCamera==null)aimCamera=Camera.main;if(weapons==null||weapons.Length==0){weapons=new[]{new WeaponSlot()};}index=Mathf.Clamp(startingWeapon,0,weapons.Length-1);ammoInMagazine=weapons[index].magazineSize;}
private void Update(){if(Input.GetKeyDown(KeyCode.Alpha1))SelectWeapon(0);if(Input.GetKeyDown(KeyCode.Alpha2))SelectWeapon(1);if(Input.GetKeyDown(KeyCode.Alpha3))SelectWeapon(2);if(Input.GetKeyDown(KeyCode.Alpha4))SelectWeapon(3);if(Input.GetKeyDown(KeyCode.Alpha5))SelectWeapon(4);if(Input.GetKeyDown(KeyCode.R))StartReload();if(Input.GetMouseButton(0)&&!reloading&&Time.time>=nextShot)Shoot();}
public void SelectWeapon(int slot){if(slot<0||slot>=weapons.Length)return;index=slot;ammoInMagazine=Mathf.Min(ammoInMagazine,weapons[index].magazineSize);reloading=false;}
private void Shoot(){WeaponSlot w=weapons[index];if(ammoInMagazine<=0){StartReload();return;}if(aimCamera==null)return;nextShot=Time.time+1f/Mathf.Max(.1f,w.fireRate);ammoInMagazine--;Ray ray=aimCamera.ViewportPointToRay(new Vector3(.5f,.5f,0));if(Physics.Raycast(ray,out RaycastHit hit,w.range,~0,QueryTriggerInteraction.Ignore)){Health h=hit.collider.GetComponentInParent<Health>();if(h!=null)h.TakeDamage(w.damage);}}
public void StartReload(){if(!reloading&&ammoInMagazine<weapons[index].magazineSize&&weapons[index].reserveAmmo>0)StartCoroutine(ReloadRoutine());}
private IEnumerator ReloadRoutine(){reloading=true;yield return new WaitForSeconds(reloadDuration);WeaponSlot w=weapons[index];int needed=w.magazineSize-ammoInMagazine;int loaded=Mathf.Min(needed,w.reserveAmmo);ammoInMagazine+=loaded;w.reserveAmmo-=loaded;reloading=false;}
}}
