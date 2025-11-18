using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

public class WeaponManager : MonoBehaviour
{
    public static WeaponManager Instance { get; private set; }

    [Header("Weapons Prefabs")]
    public GameObject pistolPrefab;
    public GameObject shotgunPrefab;
    public GameObject machineGunPrefab;

    [Header("Spawn Point")]
    public Transform weaponHolder;

    private List<Weapon> weapons = new List<Weapon>();
    private int currentWeaponIndex = 0;
    private Weapon currentWeapon;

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
        var weaponObj = Instantiate(prefab, weaponHolder.position, weaponHolder.rotation, weaponHolder);
        weaponObj.SetActive(false);

        Weapon weapon = weaponObj.GetComponent<Weapon>();
        if (weapon != null)
            weapons.Add(weapon);
    }

    private void EquipWeapon(int index)
    {
        if (currentWeapon != null)
            currentWeapon.gameObject.SetActive(false);

        currentWeapon = weapons[index];
        currentWeapon.gameObject.SetActive(true);

        OnWeaponChanged?.Invoke(currentWeapon);
    }

    public void SwitchWeapon()
    {
        currentWeaponIndex = (currentWeaponIndex + 1) % weapons.Count;
        EquipWeapon(currentWeaponIndex);
    }

    public void Shoot()
    {
        if (currentWeapon == null)
            return;

        currentWeapon.Shoot();
    }

    public Weapon GetCurrentWeapon() => currentWeapon;
}



