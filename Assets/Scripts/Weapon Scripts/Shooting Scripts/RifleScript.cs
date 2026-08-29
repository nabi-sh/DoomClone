using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;

public class RifleScript : MonoBehaviour
{
    // inventory
    private StatsController stats;
    // collider variables for shooting range
    private BoxCollider boxCollider;
    private Vector3 colliderSize = new Vector3(8f, 86f, 45f);
    private Vector3 colliderCenter = new Vector3(0f, 0f, 21.3f);
    // list of enemies in shooting range
    [SerializeField] private List<Collider> currentEnemyList = new List<Collider>{};
    public EnemyStats enemyStats;
    // weapon parameters
    private float distance = 20f;
    private float weaponDamage = 5f;
    private float ReloadTime = 0.2f;
    [SerializeField] private float timeSinceLastShot = 0f;
    void Awake()
    {
        boxCollider = GetComponent<BoxCollider>();
    }
    void Start()
    {
        // set collider size and offset (shooting distance)
        boxCollider.size = colliderSize;
        boxCollider.center = colliderCenter;
        stats = StatsController.instance;
    }
    void Update()
    {
        currentEnemyList.RemoveAll(item => item == null); // clear list from null elements
        timeSinceLastShot += Time.deltaTime;
        if (Input.GetMouseButton(0) && timeSinceLastShot >= ReloadTime && stats.rifleAmmo != 0)
        {
            timeSinceLastShot = 0;
            Shoot();
            stats.rifleAmmo--;
            Debug.Log("Current rifle ammo: " + stats.rifleAmmo);
        }

    }

    private void Shoot()
    {
        if (currentEnemyList.Count != 0)
        {
            Ray shootingRay = new Ray(transform.position, transform.forward);
            Physics.Raycast(shootingRay, out RaycastHit hitInfo, distance);

            if (currentEnemyList.Contains(hitInfo.collider))
            {
                enemyStats = hitInfo.collider.gameObject.GetComponent<EnemyStats>();
                enemyStats.Damage(weaponDamage);
                // Debug.Log("HIT");
            }
            else
            {
                Vector3 dir = (currentEnemyList[0].transform.position - transform.position).normalized;
                shootingRay = new Ray(transform.position, dir);
                Physics.Raycast(shootingRay, out RaycastHit hitInfoUp, distance);

                if (currentEnemyList.Contains(hitInfoUp.collider))
                {
                    enemyStats = hitInfoUp.collider.gameObject.GetComponent<EnemyStats>();
                    enemyStats.Damage(weaponDamage);
                    // Debug.Log("HIT UP");
                }
            }
        }
    }
    // update a list of enemies in shooting range
    void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Enemy"))
        {
            currentEnemyList.Add(other);
            // Debug.Log("Enemy added");
        }
        
    }
    void OnTriggerExit(Collider other)
    {
        if (currentEnemyList.Contains(other))
        {
            currentEnemyList.Remove(other);
            // Debug.Log("Enemy removed");
        }
    }

}
