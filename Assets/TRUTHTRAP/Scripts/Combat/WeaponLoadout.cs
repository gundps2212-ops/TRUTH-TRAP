using System.Collections;
using System.Linq;
using UnityEngine;

namespace TruthTrap
{
    [System.Serializable]
    public class WeaponSlot
    {
        public string weaponName = "Assault Rifle";
        public float damage = 20f;
        public float range = 100f;
        public float fireRate = 8f;
        public int magazineSize = 30;
        public int reserveAmmo = 120;
    }

    public class WeaponLoadout : MonoBehaviour
    {
        [Header("References")]
        [SerializeField] private Camera aimCamera;

        [Header("Weapons")]
        [SerializeField] private WeaponSlot[] weapons;
        [SerializeField] private int startingWeapon;
        [SerializeField] private float reloadDuration = 1.4f;
        [SerializeField] private LayerMask hitMask = Physics.DefaultRaycastLayers;

        private int index;
        private int ammoInMagazine;
        private float nextShot;
        private bool reloading;

        public string CurrentWeaponName =>
            weapons != null && weapons.Length > 0 ? weapons[index].weaponName : "No Weapon";

        public int AmmoInMagazine => ammoInMagazine;
        public int ReserveAmmo =>
            weapons != null && weapons.Length > 0 ? weapons[index].reserveAmmo : 0;
        public bool IsReloading => reloading;

        private void Awake()
        {
            FindAimCamera();

            if (weapons == null || weapons.Length == 0)
                weapons = new[] { new WeaponSlot() };

            index = Mathf.Clamp(startingWeapon, 0, weapons.Length - 1);
            ammoInMagazine = Mathf.Max(0, weapons[index].magazineSize);
        }

        private void FindAimCamera()
        {
            if (aimCamera == null)
                aimCamera = GetComponentInChildren<Camera>(true);

            if (aimCamera == null)
                aimCamera = Camera.main;
        }

        private void Update()
        {
            if (Input.GetKeyDown(KeyCode.Alpha1)) SelectWeapon(0);
            if (Input.GetKeyDown(KeyCode.Alpha2)) SelectWeapon(1);
            if (Input.GetKeyDown(KeyCode.Alpha3)) SelectWeapon(2);
            if (Input.GetKeyDown(KeyCode.Alpha4)) SelectWeapon(3);
            if (Input.GetKeyDown(KeyCode.Alpha5)) SelectWeapon(4);

            if (Input.GetKeyDown(KeyCode.R))
                StartReload();

            if (Input.GetMouseButton(0) && !reloading && Time.time >= nextShot)
                Shoot();
        }

        public void SelectWeapon(int slot)
        {
            if (weapons == null || slot < 0 || slot >= weapons.Length)
                return;

            index = slot;
            ammoInMagazine = Mathf.Clamp(ammoInMagazine, 0, weapons[index].magazineSize);
            reloading = false;
        }

        // Public so UI/mobile controls can call the same shooting logic later.
        public void FireOnce()
        {
            if (!reloading && Time.time >= nextShot)
                Shoot();
        }

        private void Shoot()
        {
            if (weapons == null || weapons.Length == 0)
                return;

            FindAimCamera();
            if (aimCamera == null)
            {
                Debug.LogError("TRUTH-TRAP: WeaponLoadout cannot shoot because no Aim Camera is assigned or tagged MainCamera.", this);
                return;
            }

            WeaponSlot weapon = weapons[index];

            if (ammoInMagazine <= 0)
            {
                StartReload();
                return;
            }

            nextShot = Time.time + 1f / Mathf.Max(0.1f, weapon.fireRate);
            ammoInMagazine--;

            Ray ray = aimCamera.ViewportPointToRay(new Vector3(0.5f, 0.5f, 0f));
            RaycastHit[] hits = Physics.RaycastAll(
                ray,
                weapon.range,
                hitMask,
                QueryTriggerInteraction.Ignore
            );

            // RaycastAll is used so the player's own CharacterController/colliders
            // cannot consume the shot before it reaches an enemy.
            System.Array.Sort(hits, (a, b) => a.distance.CompareTo(b.distance));

            foreach (RaycastHit hit in hits)
            {
                if (hit.collider == null)
                    continue;

                Transform hitTransform = hit.collider.transform;
                if (hitTransform == transform || hitTransform.IsChildOf(transform))
                    continue;

                Debug.DrawLine(ray.origin, hit.point, Color.cyan, 0.35f);

                Health health = hit.collider.GetComponentInParent<Health>();
                if (health != null && health.transform != transform && !health.IsDead)
                {
                    health.TakeDamage(weapon.damage);
                    Debug.Log($"TRUTH-TRAP: Hit {health.name} for {weapon.damage} damage. HP: {health.CurrentHealth}/{health.MaxHealth}", health);
                }

                // The first non-player collider blocks the shot, whether it is
                // an enemy or arena geometry.
                break;
            }
        }

        public void StartReload()
        {
            if (weapons == null || weapons.Length == 0 || reloading)
                return;

            WeaponSlot weapon = weapons[index];
            if (ammoInMagazine < weapon.magazineSize && weapon.reserveAmmo > 0)
                StartCoroutine(ReloadRoutine());
        }

        private IEnumerator ReloadRoutine()
        {
            reloading = true;
            yield return new WaitForSeconds(reloadDuration);

            WeaponSlot weapon = weapons[index];
            int needed = weapon.magazineSize - ammoInMagazine;
            int loaded = Mathf.Min(needed, weapon.reserveAmmo);
            ammoInMagazine += loaded;
            weapon.reserveAmmo -= loaded;
            reloading = false;
        }
    }
}