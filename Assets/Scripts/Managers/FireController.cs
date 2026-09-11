using UnityEngine;

public class FireController : MonoBehaviour
{
    private WeaponManager weaponManager;

    private void Awake()
    {
        weaponManager = GetComponent<WeaponManager>();
    }

    private void Update()
    {
        if(Time.timeScale <= 0f || !weaponManager.isActiveAndEnabled)
        {
            return;
        }

        weaponManager.Shoot();
    }
}
