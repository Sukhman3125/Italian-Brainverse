using UnityEngine;
using UnityEngine.AI;

public class child2 : MonoBehaviour
{
    public Transform player;

    [Header("Circle Settings")]
    public float circularRadius = 5f;
    public float circularSpeed = 1f;
    public float circularDuration = 5f;

    [Header("Linear Follow Settings")]
    public float linearSpeed = 3.5f;
    public float linearDuration = 4f;

    [Header("Wander Settings")]
    public float wanderRadius = 8f;
    public float wanderDuration = 6f;
    public float wanderRepathTime = 2f;
    public Animator childAnimator;
    private float stateTimer;
    private float angle;
    private float wanderRepathTimer;
    private float currentSpeed = 0f;

    private NavMeshAgent agent;

    private enum AIState { Circular, Linear, Wander }
    private AIState currentState;

    void Start()
    {
        agent = GetComponent<NavMeshAgent>();

        if (player == null)
            player = GameObject.FindGameObjectWithTag("Player").transform;

        childAnimator = gameObject.GetComponentInChildren<Animator>();
        SwitchState(AIState.Circular);
    }

    void Update()
    {
        stateTimer -= Time.deltaTime;


        switch (currentState)
        {
            case AIState.Circular:
                PerformCircularFollow();
                if (stateTimer <= 0f)
                    SwitchState(AIState.Linear);
                break;

            case AIState.Linear:
                PerformLinearFollow();
                if (stateTimer <= 0f)
                    SwitchState(AIState.Wander);
                break;

            case AIState.Wander:
                wanderRepathTimer -= Time.deltaTime;
                if (wanderRepathTimer <= 0f)
                {
                    PerformWander(); // Pick new random target
                    wanderRepathTimer = wanderRepathTime;
                }

                if (stateTimer <= 0f)
                    SwitchState(AIState.Circular);
                break;
        }
        UpdateAnimationSpeed();
    }

    void PerformCircularFollow()
    {
        angle += circularSpeed * Time.deltaTime;
        float x = player.position.x + Mathf.Cos(angle) * circularRadius;
        float z = player.position.z + Mathf.Sin(angle) * circularRadius;
        Vector3 targetPos = new Vector3(x, player.position.y, z);
        agent.SetDestination(targetPos);
    }

    void PerformLinearFollow()
    {
        agent.speed = linearSpeed;
        agent.SetDestination(player.position);
    }

    void PerformWander()
    {
        float dynamicRadius = wanderRadius * Random.Range(0.7f, 1.5f);
        Vector3 randomOffset = Random.insideUnitSphere * dynamicRadius;
        randomOffset.y = 0;

        // Optional jitter to make it less linear
        randomOffset += new Vector3(
            Mathf.Sin(Time.time * 3f),
            0,
            Mathf.Cos(Time.time * 2f)
        );

        Vector3 target = player.position + randomOffset;

        if (NavMesh.SamplePosition(target, out NavMeshHit hit, dynamicRadius, NavMesh.AllAreas))
        {
            agent.speed = Random.Range(2f, 4.5f);
            agent.SetDestination(hit.position);
        }
    }

    void SwitchState(AIState newState)
    {
        currentState = newState;

        switch (newState)
        {
            case AIState.Circular:
                agent.speed = 3.5f;
                stateTimer = circularDuration;
                break;
            case AIState.Linear:
                agent.speed = linearSpeed;
                stateTimer = linearDuration;
                break;
            case AIState.Wander:
                stateTimer = wanderDuration;
                wanderRepathTimer = 0f; // trigger new target immediately
                break;
        }
    }

    void UpdateAnimationSpeed()
    {
        // Get agent's local velocity magnitude
        float agentSpeed = agent.velocity.magnitude;

        // Smoothly approach agent speed
        currentSpeed = Mathf.MoveTowards(currentSpeed, agentSpeed, agent.acceleration * Time.deltaTime);

        // Normalize currentSpeed (0 = idle, 0.5 = walk, 1 = run)
        float normalizedSpeed = Mathf.InverseLerp(0f, linearSpeed, currentSpeed);

        // Set it on animator parameter
        childAnimator.SetFloat("childSpeed", normalizedSpeed);
    }
}
