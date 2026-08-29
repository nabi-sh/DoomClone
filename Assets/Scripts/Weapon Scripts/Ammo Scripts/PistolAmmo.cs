using UnityEngine;

public class PistolAmmo : MonoBehaviour
{
    private int ammo = 5;
    void OnTriggerEnter(Collider other)
    {
        if(other.gameObject.CompareTag("Player") && StatsController.instance.pistolAmmo != StatsController.instance.pistolAmmoMax)
        {
            Destroy(gameObject);
            StatsController.instance.AddPistolAmmo(ammo);
        }
    }
}
