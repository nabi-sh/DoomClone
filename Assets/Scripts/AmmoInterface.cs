using TMPro;
using UnityEngine;

public class AmmoInterface : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI ammoText;
    private int ammo;
    void Update()
    {
        if (transform.parent.parent.name == "Pistol")
        {
            ammo = StatsController.instance.pistolAmmo;
        }
        if (transform.parent.parent.name == "Rifle")
        {
            ammo = StatsController.instance.rifleAmmo;
        }
        if (transform.parent.parent.name == "Shotgun")
        {
            ammo = StatsController.instance.shotgunAmmo;
        }
        ammoText.text = $"Ammo: {ammo}";
    }

}
