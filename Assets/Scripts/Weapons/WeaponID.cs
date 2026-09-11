using UnityEngine;

[CreateAssetMenu(fileName = "WeaponID", menuName = "Weapons/Weapon ID")]
public class WeaponID : ScriptableObject
{
    [Header("Identity")]
    [SerializeField] private string displayName = "Weapon";

    [Header("Shooting")]
    [SerializeField] private float fireInterval = 0.2f;
    [SerializeField] private BulletType bulletType;
    [SerializeField] private SoundType shotSound = SoundType.PistolShot;

    [Header("Ammo")]
    [SerializeField] private int magazineSize = 1;
    [SerializeField] private float holsteredReloadDuration = 1f;

    public string DisplayName => displayName;
    public float FireInterval => fireInterval;
    public BulletType BulletType => bulletType;
    public SoundType ShotSound => shotSound;
    public int MagazineSize => magazineSize;
    public float HolsteredReloadDuration => holsteredReloadDuration;

    private void OnValidate()
    {
        fireInterval = Mathf.Max(0.01f, fireInterval);
        magazineSize = Mathf.Max(1, magazineSize);
        holsteredReloadDuration = Mathf.Max(0.01f, holsteredReloadDuration);
    }
}
