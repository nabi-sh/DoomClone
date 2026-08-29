using System;
using System.Collections;
using NUnit.Framework;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.AI;

public enum EnemyState
{
    Patrolling,
    Following,
    Attacking
}
public class EnemyAI : MonoBehaviour
{
    
    // inspector stats
    [SerializeField] private Transform[] patrolPoints;
    private NavMeshAgent agent;
    private Transform playerPos;
    private StatsController playerHP;
    private Coroutine patrolCoroutine;
    private Coroutine attackCoroutine;
    [SerializeField] LayerMask ignoreCollider; // ginore enemies when searching for the player, prevents enemies from blocking the view for each other
    
    // enemy state
    [SerializeField] private EnemyState state = EnemyState.Patrolling;

    // patrolling variables
    [SerializeField] private bool isWaiting = false;
    [SerializeField] private int patrolPointIndex = 0;
    private float TimeAtPatrolPoint = 2f;
    private float minPatrolDistance = 0.5f;

    // enemy "eyes"
    private float viewDistance = 10f;
    private float touchDistance = 3f;
    private float viewAngle = 90f;

    // following variables
    [SerializeField] private float timeSinceLastSeenPlayer = 0f;
    private float maxTimeToRememberPlayer = 2f;
    [SerializeField] private bool rememberPlayer = false;
    [SerializeField] private bool justSeenPlayer = false;
    private float distanceBeforeStopping = 2f; // distance before stopping in front of the player

    // path to player
    private Vector3 directionToPlayer;
    public float distanceToPlayer;
    public float angleToPlayer;

    // attacking variables
    [SerializeField] private bool ableToAttack = false;
    private int enemyDamage = 20;
    private float enemyAttackSpeed = 2.5f;
    private float enemyAttackDistance = 3f;
    private float timeSinceLastAttack = 2.5f;

    // materials
    [SerializeField] private Material patrollingMaterial;
    [SerializeField] private Material followingMaterial;
    [SerializeField] private Material attackingMaterial;

    void Awake()
    {
        agent = GetComponent<NavMeshAgent>();
        playerPos = GameObject.Find("Player").transform;
        patrollingMaterial = Resources.Load<Material>("Materials/PatrollingEnemy");
        followingMaterial = Resources.Load<Material>("Materials/FollowingEnemy");
        attackingMaterial = Resources.Load<Material>("Materials/AttackingEnemy");
    }
    void Start()
    {
        playerHP = StatsController.instance;
        GoToNextPatrolPoint();
    }
    void Update()
    {
        PlayerPositionToEnemy(); // calculate player position relative to the enemy
        LookingForPlayer(); // check if enemy sees the player
        CheckIfCanAttack();
        StateSelect();

        // here add if EnemyIsAttacked method, that makes the enemy follow
        // the player if it gets attacked even from the large distance
        
        // switch states of the enemy
        switch (state)
        {
            case EnemyState.Patrolling:
                Patrol();
                GetComponent<MeshRenderer>().material = patrollingMaterial;
                break;
            case EnemyState.Following:
                Following();
                GetComponent<MeshRenderer>().material = followingMaterial;
                break;
            case EnemyState.Attacking:
                Attacking();
                GetComponent<MeshRenderer>().material = attackingMaterial;
                break;
        }
    }

    private void Patrol() // main patrolling function
    {
        if (isWaiting) return;
        if (!agent.pathPending && agent.remainingDistance <= minPatrolDistance && patrolCoroutine == null)
        {
            patrolCoroutine = StartCoroutine(WaitAtPatrolPoint());
        }
    }
    private IEnumerator WaitAtPatrolPoint() // coroutine for waiting at patrol point
    {
        isWaiting = true;
        agent.isStopped = true;
        yield return new WaitForSeconds(TimeAtPatrolPoint);
        agent.isStopped = false;
        GoToNextPatrolPoint();
        isWaiting = false;
        patrolCoroutine = null;

    }
    private void GoToNextPatrolPoint() // sends enemy to next patrol point
    {
        if (!justSeenPlayer) { // if enemy did not see the player use this
            if (patrolPoints.Length == 0) return;
            agent.SetDestination(patrolPoints[patrolPointIndex].position);
            patrolPointIndex = (patrolPointIndex + 1) % patrolPoints.Length;
        } else // if enemy just lost the player send it to the nearest point available
        {
            Transform closestPoint = null;
            float minDistance = Mathf.Infinity;
            var i = 0;
            foreach (Transform point in patrolPoints)
            {
                float distanceToPoint = (point.position - transform.position).sqrMagnitude;
                if (distanceToPoint < minDistance)
                {
                    minDistance = distanceToPoint;
                    closestPoint = point;
                    patrolPointIndex = i;
                }
                i++;
            }
            agent.SetDestination(closestPoint.position);
            justSeenPlayer = false;

        }
    }
    private void PlayerPositionToEnemy() // player position variables relative to enemy
    {
        directionToPlayer = (playerPos.position - transform.position).normalized;
        distanceToPlayer = Vector3.Distance(transform.position, playerPos.position);
        angleToPlayer = Vector3.Angle(transform.forward, directionToPlayer);
    }
    private void LookingForPlayer() // check if enemy can see the player
    {
        if ((distanceToPlayer <= viewDistance && angleToPlayer <= viewAngle / 2) || distanceToPlayer <= touchDistance) // if enemy sees the player make it "remembers it"
        {
            timeSinceLastSeenPlayer = 0;
            if (Physics.Raycast(transform.position, directionToPlayer, out RaycastHit rayHitInfo, viewDistance, ignoreCollider)) {
                if (rayHitInfo.collider.gameObject.CompareTag("Player"))
                {
                    rememberPlayer = true;
                }
            }
        } else
        {
            if (rememberPlayer) { // if enemy lost the player, wait for some time, then make it forget the player
                timeSinceLastSeenPlayer += Time.deltaTime;
                if (timeSinceLastSeenPlayer >= maxTimeToRememberPlayer)
                {
                    rememberPlayer = false;
                    timeSinceLastSeenPlayer = 0;
                    justSeenPlayer = true;
                }
            }
        }
    }
    private void StateSelect() // select the state for enemy
    {
        if (ableToAttack)
        {
            state = EnemyState.Attacking;
        } else {
            if (rememberPlayer)
            {
                state = EnemyState.Following;
            } else
            {
                state = EnemyState.Patrolling;
            }
        }
    }
    private void Following() // main following function
    {
        if (patrolCoroutine != null) {
            StopCoroutine(patrolCoroutine);
            patrolCoroutine = null;
        }
        
        agent.isStopped = false;
        isWaiting = false;
        if (distanceToPlayer <= distanceBeforeStopping) agent.updateRotation = false;
        else agent.updateRotation = true;
        agent.SetDestination(playerPos.position - transform.forward * distanceBeforeStopping);
    }
    private IEnumerator AttackingMove() //attacking coroutine
    {
        agent.isStopped = true;
        yield return new WaitForSeconds(1.5f);
        if (distanceToPlayer <= enemyAttackDistance) playerHP.Damage(enemyDamage); // damage only if player is still under attacking distance
        agent.isStopped = false;
        attackCoroutine = null;
        ableToAttack = false;
    }
    private void CheckIfCanAttack() // checks if enemy can attack
    {
        timeSinceLastAttack += Time.deltaTime;
        if (distanceToPlayer <= enemyAttackDistance && angleToPlayer <= viewAngle / 2 && timeSinceLastAttack >= enemyAttackSpeed)
        {
            ableToAttack = true;
            timeSinceLastAttack = 0;
        }
    }
    private void Attacking()  // main attack function
    { 
        if (attackCoroutine == null) attackCoroutine = StartCoroutine(AttackingMove());
    }
}
