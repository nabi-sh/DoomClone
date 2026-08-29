using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

public class WeaponSwap : MonoBehaviour
{
    [SerializeField] private int currentWeapon = 0;
    [SerializeField] private float mouseWheel;
    private int previousWeapon;
    // weapons
    [SerializeField] private List<Transform> weapons = new List<Transform>();
    // weapons
    private Transform pistol;
    private Transform rifle;
    private Transform shotgun;
    void Awake()
    {
        SetUpWeapons();
    }

    void Update()
    {
        if (StatsController.instance.recheckWeapons)
        {
            SetUpWeapons();
            StatsController.instance.recheckWeapons = false;
        }
        WeaponSelectInput();

        if (previousWeapon != currentWeapon && currentWeapon < weapons.Count) CurrentWeapon();
    }
    private void WeaponSelectInput()
    {
        mouseWheel = Input.GetAxis("Mouse ScrollWheel");
        previousWeapon = currentWeapon;

        if (mouseWheel > 0f)
        {
            currentWeapon = (currentWeapon + 1) % weapons.Count;
        }
        else if (mouseWheel < 0f)
        {
            if (currentWeapon != 0) {
                currentWeapon = (currentWeapon - 1) % weapons.Count;
            } else
            {
                currentWeapon = weapons.Count - 1;
            }
        }
        if (Input.GetKeyDown(KeyCode.Alpha1) && StatsController.instance.hasPistol) currentWeapon = 0;
        if (Input.GetKeyDown(KeyCode.Alpha2) && StatsController.instance.hasRifle) currentWeapon = 1;
        if (Input.GetKeyDown(KeyCode.Alpha3) && StatsController.instance.hasShotgun) currentWeapon = 2;
        
    }
    private void CurrentWeapon()
    {
        int weaponIndex = 0;
        foreach (Transform weapon in weapons)
        {
            if (weaponIndex == currentWeapon) weapon.gameObject.SetActive(true);
            else weapon.gameObject.SetActive(false);

            weaponIndex++;
        }
    }
    
    private void SetUpWeapons()
    {
        pistol = transform.Find("Pistol");
        if (StatsController.instance.hasPistol && !weapons.Contains(pistol)) weapons.Add(pistol);
        
        rifle = transform.Find("Rifle");
        if (StatsController.instance.hasRifle && !weapons.Contains(rifle)) weapons.Add(rifle);
        
        shotgun = transform.Find("Shotgun");
        if (StatsController.instance.hasShotgun && !weapons.Contains(shotgun)) weapons.Add(shotgun);
    }
}
