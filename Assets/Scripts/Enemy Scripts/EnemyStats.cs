using UnityEngine;

public class EnemyStats : MonoBehaviour
{
    // main enemy stats
    public float enemyHealth;
    public float maxEnemyHealth = 100;
    void Start()
    {
        enemyHealth = maxEnemyHealth;
    }

    public void Damage(float damage)
    {
        enemyHealth -= damage;
        if (enemyHealth <= 0)
        {
            Destroy(gameObject);
        }
        Debug.Log("Enemy health" + enemyHealth);
    }
}
