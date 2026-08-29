using Unity.VisualScripting.Antlr3.Runtime.Misc;
using UnityEngine;

public class RiflePickup : MonoBehaviour, IInteractable
{
    public void Interact()
    {
        StatsController.instance.hasRifle = true;
        StatsController.instance.recheckWeapons = true;
        Destroy(gameObject);
        Debug.Log("Picked up");
    }
}
