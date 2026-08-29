using Unity.VisualScripting.Antlr3.Runtime.Misc;
using UnityEngine;

public class ShotgunPickup : MonoBehaviour, IInteractable
{
    public void Interact()
    {
        StatsController.instance.hasShotgun = true;
        StatsController.instance.recheckWeapons = true;
        Destroy(gameObject);
        Debug.Log("Picked up");
    }
}
