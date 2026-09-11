using System.Collections.Generic;
using UnityEngine;

public class WeaponManager : MonoBehaviour
{
    public static WeaponManager Instance { get; private set; }

    [Header("Weapons Prefabs")]
    [SerializeField] private GameObject pistolPrefab;
    [SerializeField] private GameObject shotgunPrefab;
    [SerializeField] private GameObject machineGunPrefab;

    [Header("Spawn Point")]
    [SerializeField] private Transform weaponHolder;

    private readonly List<Weapon> weapons = new List<Weapon>();
    private int currentWeaponIndex;
    private Weapon currentWeapon;
    private float damageMultiplier = 1f;
    private float fireIntervalMultiplier = 1f;
    private int magazineSizeBonus;

    public event System.Action<Weapon> OnWeaponChanged;

    private void Awake()
    {

        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        DontDestroyOnLoad(gameObject);
    }

    private void Start()
    {
        if (weapons.Count == 0)
        {
            AddWeapon(pistolPrefab);
            AddWeapon(shotgunPrefab);
            AddWeapon(machineGunPrefab);
            EquipWeapon(0);
        }
    }

    public void AddWeapon(GameObject prefab)
    {
        if (prefab == null || weaponHolder == null)
        {
            Debug.LogError("[WeaponManager] Falta asignar un prefab o el weaponHolder.", this);
            return;
        }

        var weaponObj = Instantiate(prefab, weaponHolder.position, weaponHolder.rotation, weaponHolder);
        weaponObj.SetActive(false);

        Weapon weapon = weaponObj.GetComponent<Weapon>();
        if (weapon != null)
        {
            weapons.Add(weapon);
            weapon.ApplyRunModifiers(damageMultiplier, fireIntervalMultiplier, magazineSizeBonus);
        }
        else
        {
            Debug.LogError($"[WeaponManager] El prefab {prefab.name} no contiene un componente Weapon.", prefab);
            Destroy(weaponObj);
        }
    }

    private void EquipWeapon(int index)
    {
        if (index < 0 || index >= weapons.Count)
            return;

        if (currentWeapon != null)
        {
            currentWeapon.Holster();
            currentWeapon.gameObject.SetActive(false);
        }

        currentWeapon = weapons[index];
        currentWeapon.gameObject.SetActive(true);
        currentWeapon.Equip();

        OnWeaponChanged?.Invoke(currentWeapon);
    }

    public void SwitchWeapon()
    {
        if (weapons.Count == 0)
            return;

        currentWeaponIndex = (currentWeaponIndex + 1) % weapons.Count;
        EquipWeapon(currentWeaponIndex);
    }

    public void Shoot()
    {
        if (currentWeapon == null)
            return;

        currentWeapon.Shoot();
    }

    public void IncreaseDamage(float percent)
    {
        if (percent <= 0f)
            return;

        damageMultiplier += percent;
        ApplyModifiersToWeapons();
    }

    public void ReduceFireInterval(float percent)
    {
        if (percent <= 0f)
            return;

        fireIntervalMultiplier = Mathf.Max(0.2f, fireIntervalMultiplier * (1f - percent));
        ApplyModifiersToWeapons();
    }

    public void IncreaseMagazineSize(int amount)
    {
        if (amount <= 0)
            return;

        magazineSizeBonus += amount;
        ApplyModifiersToWeapons();
    }

    private void ApplyModifiersToWeapons()
    {
        for (int i = 0; i < weapons.Count; i++)
        {
            if (weapons[i] != null)
                weapons[i].ApplyRunModifiers(damageMultiplier, fireIntervalMultiplier, magazineSizeBonus);
        }
    }

    private void OnDestroy()
    {
        if (Instance == this)
            Instance = null;
    }

    public Weapon GetCurrentWeapon() => currentWeapon;
}



