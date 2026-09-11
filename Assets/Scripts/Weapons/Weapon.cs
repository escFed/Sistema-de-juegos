using System;
using UnityEngine;

public abstract class Weapon : MonoBehaviour
{
    [Header("Configuration")]
    [SerializeField] private WeaponID description;
    [SerializeField] private Transform firePoint;

    private IShoot shootStrategy;
    private int currentAmmo;
    private float nextShotAt;
    private float reloadReadyAt = -1f;
    private bool isEquipped;
    private bool isConfigured;
    private float damageMultiplier = 1f;
    private float fireIntervalMultiplier = 1f;
    private int magazineSizeBonus;

    public string DisplayName => description != null ? description.DisplayName : name;
    public int CurrentAmmo => currentAmmo;
    public int MagazineSize => description != null ? description.MagazineSize + magazineSizeBonus : 0;

    public event Action<int, int> OnAmmoChanged;

    protected abstract IShoot CreateShotStrategy();

    protected virtual void Awake()
    {
        if (description == null || firePoint == null)
        {
            Debug.LogError($"[Weapon] {name} no tiene su definicion o firePoint asignado.", this);
            return;
        }

        shootStrategy = CreateShotStrategy();

        if (shootStrategy == null || description.BulletType == null)
        {
            Debug.LogError($"[Weapon] {name} no tiene su estrategia o tipo de bala configurado.", this);
            return;
        }

        currentAmmo = description.MagazineSize;
        isConfigured = true;
    }

    public bool Shoot()
    {
        if (!isConfigured || !isEquipped || currentAmmo <= 0)
            return false;

        if (Time.time < nextShotAt)
            return false;

        nextShotAt = Time.time + Mathf.Max(0.01f, description.FireInterval * fireIntervalMultiplier);
        shootStrategy.Shoot(firePoint, description.BulletType, damageMultiplier);
        SoundFacade.PlaySFX(description.ShotSound);
        currentAmmo--;
        OnAmmoChanged?.Invoke(currentAmmo, MagazineSize);
        return true;
    }

    public void Equip()
    {
        if (!isConfigured)
            return;

        if (reloadReadyAt >= 0f && Time.time >= reloadReadyAt)
            RefillMagazine();

        reloadReadyAt = -1f;
        isEquipped = true;
    }

    public void Holster()
    {
        if (!isConfigured)
            return;

        isEquipped = false;
        reloadReadyAt = currentAmmo < MagazineSize ? Time.time + description.HolsteredReloadDuration : -1f;
    }

    public void ApplyRunModifiers(float newDamageMultiplier, float newFireIntervalMultiplier, int newMagazineSizeBonus)
    {
        int previousMagazineSize = MagazineSize;

        damageMultiplier = Mathf.Max(0f, newDamageMultiplier);
        fireIntervalMultiplier = Mathf.Max(0.01f, newFireIntervalMultiplier);
        magazineSizeBonus = Mathf.Max(0, newMagazineSizeBonus);

        int addedCapacity = MagazineSize - previousMagazineSize;
        if (addedCapacity > 0)
            currentAmmo = Mathf.Min(MagazineSize, currentAmmo + addedCapacity);
        else
            currentAmmo = Mathf.Min(currentAmmo, MagazineSize);

        OnAmmoChanged?.Invoke(currentAmmo, MagazineSize);
    }

    private void RefillMagazine()
    {
        currentAmmo = MagazineSize;
        OnAmmoChanged?.Invoke(currentAmmo, MagazineSize);
    }
}


