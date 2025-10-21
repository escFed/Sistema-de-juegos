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

    private InputSystem_Actions input;

    private void Awake()
    {
        input = new InputSystem_Actions();

        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        DontDestroyOnLoad(gameObject);
    }

    private void OnEnable()
    {
        input.Enable();
        input.Player.SwitchWeapon.performed += OnSwitchWeapon;
        input.Player.Attack.performed += ctx => Shoot();
    }

    private void OnDisable()
    {
        input.Player.SwitchWeapon.performed -= OnSwitchWeapon;
        input.Player.Attack.performed -= ctx => Shoot();
        input.Disable();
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

        Debug.Log($"[WeaponManager] Arma equipada: {currentWeapon.weaponName}");
    }

    private void OnSwitchWeapon(InputAction.CallbackContext ctx)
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



