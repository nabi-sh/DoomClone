using TMPro;
using UnityEngine;

public class PlayerInterface : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI playerStatsText;
    private int health;
    private int armor;

    void Update()
    {
        health = StatsController.instance.health;
        armor = StatsController.instance.armor;
        playerStatsText.text = $"Health: {health}\nArmor: {armor}";
    }
}
