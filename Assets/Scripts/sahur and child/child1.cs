using UnityEngine;
using UnityEngine.AI;

public class child1 : MonoBehaviour
{
    public Transform player;
    public Animator childAnimator;
    public float circularRadius = 5f;
    public float circularSpeed = 1f;
    public float linearSpeed = 3.5f;
    private float currentSpeed = 0f;
    public float wanderRadius = 8f;

    public float speed = 1f;
    public float circularDuration = 5f;
    public float linearDuration = 4f;
    public float wanderDuration = 6f;
    private float speedCheck = 10f;


    private float stateTimer;
    private float angle;
    private NavMeshAgent agent;

    private enum AIState { Circular, Linear, Wander }
    private AIState currentState;

    void Start()
    {
        agent = GetComponent<NavMeshAgent>();
        if (player == null)
            player = GameObject.FindGameObjectWithTag("Player").transform;
        childAnimator=gameObject.GetComponentInChildren<Animator>();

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
                if (stateTimer <= 0f || agent.remainingDistance < 0.5f)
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
        agent.SetDestination(player.position);
    }

    void PerformWander()
    {
        Vector3 randomDir = Random.insideUnitSphere * wanderRadius;
        randomDir += player.position;
        NavMeshHit hit;
        if (NavMesh.SamplePosition(randomDir, out hit, wanderRadius, NavMesh.AllAreas))
        {
            agent.SetDestination(hit.position);
        }
    }

    void SwitchState(AIState newState)
    {
        currentState = newState;

        switch (newState)
        {
            case AIState.Circular:
                stateTimer = circularDuration;
                break;
            case AIState.Linear:
                stateTimer = linearDuration;
                break;
            case AIState.Wander:
                stateTimer = wanderDuration;
                PerformWander();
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
