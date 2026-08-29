using UnityEngine;

public class Medpack : MonoBehaviour
{
    public int heal;

    void OnTriggerEnter(Collider other)
    {
        if(other.gameObject.CompareTag("Player") && StatsController.instance.health != StatsController.instance.maxHealth)
        {
            Destroy(gameObject);
            StatsController.instance.Heal(heal);
            Debug.Log("HP: " + StatsController.instance.health);
        }
    }
}
