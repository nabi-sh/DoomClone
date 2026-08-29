using Unity.Burst.Intrinsics;
using UnityEngine;

public class StatsController : MonoBehaviour
{
    // singleton structure
    public static StatsController instance;

    // HP
    public int health = 100;
    public int maxHealth = 100;
    // armor
    public int armor = 5;
    public int maxArmor = 100;
    // ammo
    public int pistolAmmo = 20;
    public int pistolAmmoMax = 20;
    public int rifleAmmo = 100;
    public int rifleAmmoMax = 100;
    public int shotgunAmmo = 12;
    public int shotgunAmmoMax = 12;
    // weapons
    public bool hasPistol = true;
    public bool hasRifle = false;
    public bool hasShotgun = false;
    public bool recheckWeapons = false;


    void Awake()
    {
        instance = this;
    }

    public void Heal(int healing)
    {
        health += healing;
        if (health > maxHealth)
        {
            health = maxHealth;
        }
    }

    public void Damage(int damage)
    {
        if (damage / 2 <= armor)
        {
            armor -= damage / 2;
            health -= damage / 2;
        } else {
            damage -= armor;
            armor = 0;
            health -= damage;
        }
        Debug.Log("health: " + health + ", armor: " + armor);
        if (health <= 0)
        {
            health = 0;
            Debug.Log("Game Over");
        }
    }
    public void AddPistolAmmo(int addAmmo)
    {
        pistolAmmo += addAmmo;
        if (pistolAmmo >= pistolAmmoMax) pistolAmmo = pistolAmmoMax;
        Debug.Log("Current pistol ammo: " + pistolAmmo);
    }
    public void AddRifleAmmo(int addAmmo)
    {
        rifleAmmo += addAmmo;
        if (rifleAmmo >= rifleAmmoMax) rifleAmmo = rifleAmmoMax;
        Debug.Log("Current rifle ammo: " + rifleAmmo);
    }
    public void AddShotgunAmmo(int addAmmo)
    {
        shotgunAmmo += addAmmo;
        if (shotgunAmmo >= shotgunAmmoMax) shotgunAmmo = shotgunAmmoMax;
        Debug.Log("Current shotgun ammo: " + shotgunAmmo);
    }
}
