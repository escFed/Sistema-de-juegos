using UnityEngine;
using TMPro;
using System.Collections;

public class UIWeaponDisplay : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI weaponText;

    private void Start()
    {
        StartCoroutine(WaitForWeaponManager());
    }

    private IEnumerator WaitForWeaponManager()
    {
        // Esperar hasta que WeaponManager exista
        yield return new WaitUntil(() => WeaponManager.Instance != null);

        // Esperar hasta que haya un arma equipada
        yield return new WaitUntil(() => WeaponManager.Instance.GetCurrentWeapon() != null);

        // Suscribirse al evento
        WeaponManager.Instance.OnWeaponChanged += UpdateWeaponName;

        // Mostrar el arma inicial
        UpdateWeaponName(WeaponManager.Instance.GetCurrentWeapon());
    }

    public void UpdateWeaponName(Weapon weapon)
    {
        if (weaponText == null)
        {
            Debug.LogError("[UIWeaponDisplay] weaponText es NULL — asignalo en el inspector");
            return;
        }

        if (weapon == null)
        {
            Debug.LogError("[UIWeaponDisplay] weapon es NULL al intentar actualizar UI");
            return;
        }

        weaponText.text = weapon.weaponName;
    }
}



