using UnityEngine;

public class ShotgunAmmo : MonoBehaviour
{
    private int ammo = 20;
    void OnTriggerEnter(Collider other)
    {
        if(other.gameObject.CompareTag("Player") && StatsController.instance.shotgunAmmo != StatsController.instance.shotgunAmmoMax)
        {
            Destroy(gameObject);
            StatsController.instance.AddShotgunAmmo(ammo);
        }
    }
}
