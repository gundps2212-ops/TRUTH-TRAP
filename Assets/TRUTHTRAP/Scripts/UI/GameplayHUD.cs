using UnityEngine;using UnityEngine.UI;
namespace TruthTrap {
public class GameplayHUD:MonoBehaviour {
[SerializeField] private Health playerHealth;[SerializeField] private Text healthText,ammoText,objectiveText;[SerializeField] private WeaponLoadout loadout;[SerializeField] private MissionManager mission;
private void Update(){if(playerHealth!=null&&healthText!=null)healthText.text="HEALTH  "+Mathf.CeilToInt(playerHealth.CurrentHealth)+" / "+Mathf.CeilToInt(playerHealth.MaxHealth);if(loadout!=null&&ammoText!=null)ammoText.text=loadout.CurrentWeaponName+"   "+loadout.AmmoInMagazine+" / "+loadout.ReserveAmmo;if(mission!=null&&objectiveText!=null)objectiveText.text="AI UNITS  "+mission.DefeatedEnemies+" / "+mission.RequiredEnemies;}
}}
