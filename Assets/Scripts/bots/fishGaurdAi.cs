using UnityEngine;
using UnityEngine.AI;

public class fishGuardAi : MonoBehaviour
{
    [Header("References")]
    public NavMeshAgent agent;
    public Transform player;
    public Animator anim;
    private FieldOfView fov;
    private FieldOfViewCircle fov2;

    [Header("Health & Combat")]
    public float health = 100f;
    public float attackRange = 10f;
    public float timeBetweenAttacks = 2f;
    private bool alreadyAttacked = false;

    [Header("Alert & Memory")]
    public bool isAlerted = false;
    private float lostSightTimer = 0f;
    public float timeToForgetPlayer = 1f;

    [Header("Patrol Settings")]
    public Transform[] patrolPoints;
    private int currentPatrolIndex = 0;
    private bool isPatrolForward = true;

    private void Start()
    {
        // Grab components
        agent = GetComponent<NavMeshAgent>();
        anim = GetComponent<Animator>();
        fov = GetComponent<FieldOfView>();
        fov2 = GetComponent<FieldOfViewCircle>();
        player = GameObject.FindGameObjectWithTag("Player").transform;

        // Initialize patrol
        if (patrolPoints != null && patrolPoints.Length > 0)
        {
            currentPatrolIndex = 0;
            isPatrolForward = true;
            agent.SetDestination(patrolPoints[0].position);
            anim.SetBool("walk", true);
        }
    }

    private void Update()
    {
        // Check line?of?sight or proximity sensors
        bool seesPlayer = fov != null && fov.canSeePlayer;
        bool nearPlayer = fov2 != null && fov2.canSeePlayer;
        bool inAttackZone = Vector3.Distance(transform.position, player.position) <= attackRange;

        // Alert logic
        if (seesPlayer || nearPlayer)
        {
            isAlerted = true;
            lostSightTimer = 0f;
        }
        else if (isAlerted && !inAttackZone)
        {
            lostSightTimer += Time.deltaTime;
            if (lostSightTimer >= timeToForgetPlayer)
            {
                isAlerted = false;
                lostSightTimer = 0f;
                agent.ResetPath();
            }
        }

        // State machine
        if (!isAlerted)
        {
            // Patrol
            Patrol();
            anim.SetBool("walk", true);
            anim.SetBool("chasing", false);
            anim.SetBool("attacking", false);
        }
        else if (isAlerted && !inAttackZone)
        {
            // Chase
            ChasePlayer();
            anim.SetBool("chasing", true);
            anim.SetBool("walk", false);
            anim.SetBool("attacking", false);
        }
        else if (isAlerted && inAttackZone)
        {
            // Attack
            AttackPlayer();
            anim.SetBool("attacking", true);
            anim.SetBool("chasing", false);
            anim.SetBool("walk", false);
        }
    }

    private void Patrol()
    {
        // No patrol points? do nothing
        if (patrolPoints == null || patrolPoints.Length == 0)
            return;

        // If arrived (or no path), pick next
        if (!agent.hasPath || agent.remainingDistance < 0.5f)
        {
            // Advance or reverse index
            if (isPatrolForward)
            {
                currentPatrolIndex++;
                if (currentPatrolIndex >= patrolPoints.Length)
                {
                    isPatrolForward = false;
                    currentPatrolIndex = patrolPoints.Length - 2;
                }
            }
            else
            {
                currentPatrolIndex--;
                if (currentPatrolIndex < 0)
                {
                    isPatrolForward = true;
                    currentPatrolIndex = 1;
                }
            }

            // Send agent
            agent.SetDestination(patrolPoints[currentPatrolIndex].position);
        }
    }

    private void ChasePlayer()
    {
        if (player != null)
            agent.SetDestination(player.position);
    }

    private void AttackPlayer()
    {
        // Stop moving, face player
        agent.ResetPath();
        transform.LookAt(player);

        if (!alreadyAttacked)
        {
            // Trigger your attack animation; damage logic goes in an Animation Event or here
            alreadyAttacked = true;
            Invoke(nameof(ResetAttack), timeBetweenAttacks);
        }
    }

    private void ResetAttack()
    {
        alreadyAttacked = false;
    }

    public void TakeDamage(float damage)
    {
        health -= damage;
        if (health <= 0f)
            Destroy(gameObject);
    }

    private void OnDrawGizmosSelected()
    {
        // Attack range
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(transform.position, attackRange);

        // FOV spheres
        if (fov != null)
        {
            Gizmos.color = Color.yellow;
            Gizmos.DrawWireSphere(transform.position, fov.radius);
        }
        if (fov2 != null)
        {
            Gizmos.color = Color.green;
            Gizmos.DrawWireSphere(transform.position, fov2.radius);
        }

        // Patrol points
        if (patrolPoints != null)
        {
            Gizmos.color = Color.blue;
            foreach (Transform pt in patrolPoints)
                if (pt != null)
                    Gizmos.DrawSphere(pt.position, 0.3f);
        }
    }
}
