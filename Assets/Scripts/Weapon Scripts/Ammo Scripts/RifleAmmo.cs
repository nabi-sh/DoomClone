using UnityEngine;

public class RifleAmmo : MonoBehaviour
{
    private int ammo = 20;
    void OnTriggerEnter(Collider other)
    {
        if(other.gameObject.CompareTag("Player") && StatsController.instance.rifleAmmo != StatsController.instance.rifleAmmoMax)
        {
            Destroy(gameObject);
            StatsController.instance.AddRifleAmmo(ammo);
        }
    }
}
