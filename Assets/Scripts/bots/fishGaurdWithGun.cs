using UnityEngine;
using UnityEngine.AI;

public class fishGuardWithGun : MonoBehaviour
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

    [Header("Retreat Settings")]
    public float retreatDistance = 3f;
    public float retreatRange = 4f;
    public int retreatSampleAttempts = 10;
    public float retreatSpeed = 10f;
    private float originalSpeed;

    private void Start()
    {
        agent = GetComponent<NavMeshAgent>();
        anim = GetComponent<Animator>();
        fov = GetComponent<FieldOfView>();
        fov2 = GetComponent<FieldOfViewCircle>();
        player = GameObject.FindGameObjectWithTag("Player").transform;

        originalSpeed = agent.speed;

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
        bool seesPlayer = fov != null && fov.canSeePlayer;
        bool nearPlayer = fov2 != null && fov2.canSeePlayer;
        bool inAttackZone = Vector3.Distance(transform.position, player.position) <= attackRange;
        float distanceToPlayer = Vector3.Distance(transform.position, player.position);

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

        if (!isAlerted)
        {
            Patrol();
            anim.SetBool("walk", true);
            anim.SetBool("chasing", false);
            anim.SetBool("attacking", false);
            anim.SetBool("close", false);
        }
        else if (isAlerted && inAttackZone)
        {
       
           if (!seesPlayer && distanceToPlayer<retreatDistance)
            {
                ChasePlayer();
                anim.SetBool("attacking", false);
                anim.SetBool("chasing", true);
                anim.SetBool("walk", false);
                anim.SetBool("close", false);
            }
            else if (distanceToPlayer < retreatDistance)
            {
                RetreatFromPlayer();
                transform.LookAt(player);
                anim.SetBool("attacking", false);
                anim.SetBool("chasing", false);
                anim.SetBool("walk", true);
                anim.SetBool("close", true);
            }
            else if (!seesPlayer)
            {
                ChasePlayer();
                anim.SetBool("attacking", false);
                anim.SetBool("chasing", true);
                anim.SetBool("walk", false);
                anim.SetBool("close", false);
            }
            else
            {
                AttackPlayer();
                anim.SetBool("attacking", true);
                anim.SetBool("chasing", false);
                anim.SetBool("walk", false);
                anim.SetBool("close", false);
            }
        }
        else if (isAlerted && !inAttackZone)
        {
            ChasePlayer();
            anim.SetBool("attacking", false);
            anim.SetBool("chasing", true);
            anim.SetBool("walk", false);
            anim.SetBool("close", false);
        }
    }

    private void Patrol()
    {
        if (patrolPoints == null || patrolPoints.Length == 0)
            return;

        if (!agent.hasPath || agent.remainingDistance < 0.5f)
        {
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

            agent.speed = originalSpeed;
            agent.SetDestination(patrolPoints[currentPatrolIndex].position);
        }
    }

    private void ChasePlayer()
    {
        if (player != null)
        {
            agent.speed = originalSpeed;
            agent.SetDestination(player.position);
        }
    }

    private void RetreatFromPlayer()
    {
        if (player == null) return;

        Vector3 awayDirection = (transform.position - player.position).normalized;

        for (int i = 0; i < retreatSampleAttempts; i++)
        {
            float angle = Random.Range(-90f, 90f);
            Vector3 rotatedDirection = Quaternion.Euler(0, angle, 0) * awayDirection;
            Vector3 samplePos = transform.position + rotatedDirection * retreatRange;

            if (NavMesh.SamplePosition(samplePos, out NavMeshHit hit, 2f, NavMesh.AllAreas))
            {
                agent.speed = retreatSpeed;
                agent.SetDestination(hit.position);
                return;
            }
        }

        agent.ResetPath();
    }

    private void AttackPlayer()
    {
        agent.ResetPath();
        transform.LookAt(player);

        if (!alreadyAttacked)
        {
            alreadyAttacked = true;
            // Add shooting or damage logic here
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
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(transform.position, attackRange);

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

        if (patrolPoints != null)
        {
            Gizmos.color = Color.blue;
            foreach (Transform pt in patrolPoints)
                if (pt != null)
                    Gizmos.DrawSphere(pt.position, 0.3f);
        }
    }
}
