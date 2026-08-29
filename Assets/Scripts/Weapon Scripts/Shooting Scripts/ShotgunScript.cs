using System.Collections.Generic;
using Unity.VisualScripting.Antlr3.Runtime.Misc;
using UnityEngine;

public class ShotgunScript : MonoBehaviour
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
    private float ReloadTime = 0.1f;
    [SerializeField] private float timeSinceLastShot = 0f;
    private int pelletCount = 8;
    private float maxSpread = 0.3f;
    private Vector3 spread;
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
        if (Input.GetMouseButtonDown(0) && timeSinceLastShot >= ReloadTime && stats.shotgunAmmo != 0)
        {
            timeSinceLastShot = 0;
            Shoot();
            stats.shotgunAmmo--;
            Debug.Log("Current shotgun ammo: " + stats.shotgunAmmo);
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
                for (int i = 0; i < pelletCount; i++) 
                {
                    float spreadX = Random.Range(-maxSpread, maxSpread);
                    float spreadY = Random.Range(-maxSpread, maxSpread);
                    spread = transform.forward;
                    spread += transform.up * spreadY;
                    spread += transform.right * spreadX;
                    Debug.DrawRay(transform.position, spread * distance, Color.red, 10);
                    if (Physics.Raycast(transform.position, spread, out RaycastHit shot, distance)) {
                        if (currentEnemyList.Contains(shot.collider))
                        {
                            enemyStats = shot.collider.gameObject.GetComponent<EnemyStats>();
                            enemyStats.Damage(weaponDamage);
                        }
                    }
                }
            }
            else
            {
                Vector3 dir = (currentEnemyList[0].transform.position - transform.position).normalized;
                shootingRay = new Ray(transform.position, dir);
                Physics.Raycast(shootingRay, out RaycastHit hitInfoUp, distance);
                if (currentEnemyList.Contains(hitInfoUp.collider))
                {
                    for (int i = 0; i < pelletCount; i++) 
                    {
                        float spreadX = Random.Range(-maxSpread, maxSpread);
                        float spreadY = Random.Range(-maxSpread, maxSpread);
                        spread = transform.forward;
                        spread += transform.up * spreadY;
                        spread += transform.right * spreadX;
                        var heightDifference = new Vector3(0, hitInfoUp.collider.transform.position.y - transform.position.y, 0);
                        if (Physics.Raycast(transform.position + heightDifference, spread, out RaycastHit shotUp, distance)) {
                            Debug.DrawRay(transform.position + heightDifference, spread * distance, Color.red, 10);
                            if (currentEnemyList.Contains(shotUp.collider))
                            {
                                enemyStats = shotUp.collider.gameObject.GetComponent<EnemyStats>();
                                enemyStats.Damage(weaponDamage);
                                Debug.Log(shotUp.collider.name);
                            }
                        }
                    }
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
