using UnityEngine;
 
[RequireComponent(typeof(CharacterController))]
[RequireComponent(typeof(EnemyHealth))]
public class EnemyCombatAI : MonoBehaviour
{
    public enum AIState { Patrol, Chase, Attack }
 
    [Header("References")]
    public Transform player;
    public Transform[] patrolPoints = new Transform[3];
 
    [Header("Movement")]
    public float patrolSpeed = 1.8f;
    public float chaseSpeed = 3.2f;
    public float turnSpeed = 10f;
    public float waypointTolerance = 0.35f;
    public float gravity = -20f;
 
    [Header("Perception and Attack")]
    public float detectionRange = 7f;
    public float escapeRange = 10f;
    public float attackRange = 1.8f;
    public int attackDamage = 10;
    public float attackCooldown = 1.2f;
 
    public AIState CurrentState { get; private set; } = AIState.Patrol;
 
    private CharacterController controller;
    private PlayerHealth playerHealth;
    private EnemyHealth enemyHealth;
    private int waypointIndex;
    private float verticalSpeed;
    private float nextAttackTime;
 
    private void Awake()
    {
        controller = GetComponent<CharacterController>();
        enemyHealth = GetComponent<EnemyHealth>();
    }
 
    private void Start()
    {
        if (player != null)
            playerHealth = player.GetComponent<PlayerHealth>();
 
        if (player == null || playerHealth == null ||
            patrolPoints == null || patrolPoints.Length < 3)
        {
            Debug.LogError("Assign PlayerRoot and 3 patrol points to EnemyCombatAI.");
            enabled = false;
            return;
        }
 
        foreach (Transform point in patrolPoints)
        {
            if (point == null)
            {
                Debug.LogError("One of the enemy patrol points is empty.");
                enabled = false;
                return;
            }
        }
    }
 
    private void Update()
    {
        if (playerHealth == null || playerHealth.IsDead || enemyHealth.IsDead ||
            (CombatGameManager.Instance != null &&
             CombatGameManager.Instance.IsGameOver)) return;
 
        float distance = FlatDistance(transform.position, player.position);
 
        switch (CurrentState)
        {
            case AIState.Patrol:
                if (distance <= detectionRange)
                    CurrentState = AIState.Chase;
                else
                    DoPatrol();
                break;
 
            case AIState.Chase:
                if (distance >= escapeRange)
                    CurrentState = AIState.Patrol;
                else if (distance <= attackRange)
                    CurrentState = AIState.Attack;
                else
                    MoveToward(player.position, chaseSpeed);
                break;
 
            case AIState.Attack:
                if (distance >= escapeRange)
                    CurrentState = AIState.Patrol;
                else if (distance > attackRange)
                    CurrentState = AIState.Chase;
                else
                {
                    FaceTarget(player.position);
                    if (Time.time >= nextAttackTime)
                    {
                        playerHealth.TakeDamage(attackDamage);
                        nextAttackTime = Time.time + attackCooldown;
                    }
                }
                break;
        }
 
        ApplyGravity();
    }
 
    private void DoPatrol()
    {
        Vector3 destination = patrolPoints[waypointIndex].position;
 
        if (FlatDistance(transform.position, destination) <= waypointTolerance)
            waypointIndex = (waypointIndex + 1) % patrolPoints.Length;
        else
            MoveToward(destination, patrolSpeed);
    }
 
    private void MoveToward(Vector3 destination, float speed)
    {
        Vector3 direction = destination - transform.position;
        direction.y = 0f;
        if (direction.sqrMagnitude < 0.001f) return;
 
        direction.Normalize();
        controller.Move(direction * speed * Time.deltaTime);
        FaceDirection(direction);
    }
 
    private void FaceTarget(Vector3 destination)
    {
        Vector3 direction = destination - transform.position;
        direction.y = 0f;
        if (direction.sqrMagnitude > 0.001f)
            FaceDirection(direction.normalized);
    }
 
    private void FaceDirection(Vector3 direction)
    {
        Quaternion desired = Quaternion.LookRotation(direction);
        transform.rotation = Quaternion.Slerp(
            transform.rotation, desired, turnSpeed * Time.deltaTime);
    }
 
    private void ApplyGravity()
    {
        if (controller.isGrounded && verticalSpeed < 0f)
            verticalSpeed = -2f;
 
        verticalSpeed += gravity * Time.deltaTime;
        controller.Move(Vector3.up * verticalSpeed * Time.deltaTime);
    }
 
    private static float FlatDistance(Vector3 a, Vector3 b)
    {
        a.y = 0f;
        b.y = 0f;
        return Vector3.Distance(a, b);
    }
}
