using UnityEngine;
using TMPro;
using System.Collections;

public class UIWeaponDisplay : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI weaponText;

    private WeaponManager weaponManager;
    private Weapon observedWeapon;
    private Coroutine initializationRoutine;

    private void OnEnable()
    {
        initializationRoutine = StartCoroutine(WaitForWeaponManager());
    }

    private void OnDisable()
    {
        if (initializationRoutine != null)
        {
            StopCoroutine(initializationRoutine);
            initializationRoutine = null;
        }

        if (weaponManager != null)
            weaponManager.OnWeaponChanged -= ObserveWeapon;

        StopObservingWeapon();
    }

    private IEnumerator WaitForWeaponManager()
    {
        // Esperar hasta que WeaponManager exista
        yield return new WaitUntil(() => WeaponManager.Instance != null);

        // Esperar hasta que haya un arma equipada
        yield return new WaitUntil(() => WeaponManager.Instance.GetCurrentWeapon() != null);

        weaponManager = WeaponManager.Instance;
        weaponManager.OnWeaponChanged += ObserveWeapon;

        ObserveWeapon(weaponManager.GetCurrentWeapon());
        initializationRoutine = null;
    }

    private void ObserveWeapon(Weapon weapon)
    {
        StopObservingWeapon();
        observedWeapon = weapon;

        if (weaponText == null)
        {
            Debug.LogError("[UIWeaponDisplay] weaponText no esta asignado en el Inspector.", this);
            return;
        }

        if (observedWeapon == null)
        {
            weaponText.text = string.Empty;
            return;
        }

        observedWeapon.OnAmmoChanged += UpdateAmmo;
        UpdateDisplay();
    }

    private void StopObservingWeapon()
    {
        if (observedWeapon != null)
            observedWeapon.OnAmmoChanged -= UpdateAmmo;

        observedWeapon = null;
    }

    private void UpdateAmmo(int currentAmmo, int magazineSize)
    {
        UpdateDisplay();
    }

    private void UpdateDisplay()
    {
        if (weaponText == null || observedWeapon == null)
            return;

        weaponText.text = $"{observedWeapon.DisplayName}\n{observedWeapon.CurrentAmmo}/{observedWeapon.MagazineSize}";
    }
}




