using UnityEngine;
using UnityEngine.AI;

public class PigAI : MonoBehaviour
{
    // An enumeration to define the pig's possible states
    public enum PigState { Idle, Wandering, Fleeing }

    [Header("AI Settings")]
    public float wanderRadius = 10f;      // How far the pig will wander
    public float fleeDistance = 5f;       // How close the player must be to scare the pig

    [Header("Movement Speeds")]
    public float walkSpeed = 2f;
    public float runSpeed = 5f;

    [Header("State Timers")]
    [Tooltip("How long the pig will flee for, in seconds.")]
    public float fleeDuration = 4f;
    [Tooltip("The minimum time the pig will stay idle.")]
    public float minIdleTime = 2f;
    [Tooltip("The maximum time the pig will stay idle.")]
    public float maxIdleTime = 6f;

    // Private variables
    private NavMeshAgent agent;
    private Animator animator;
    private GameObject player;
    private PigState currentState;
    private float stateTimer;

    void Start()
    {
        agent = GetComponent<NavMeshAgent>();
        animator = GetComponentInChildren<Animator>();
        player = GameObject.FindGameObjectWithTag("Player");

        // Start the pig in the Idle state
        SetState(PigState.Idle);
    }

    void Update()
    {
        if (player == null) return;

        // The state logic is handled by the current state
        switch (currentState)
        {
            case PigState.Idle:
                HandleIdleState();
                break;
            case PigState.Wandering:
                HandleWanderingState();
                break;
            case PigState.Fleeing:
                HandleFleeingState();
                break;
        }

        UpdateAnimator();
    }

    // A helper method to change the state and reset timers
    private void SetState(PigState newState)
    {
        currentState = newState;

        switch (currentState)
        {
            case PigState.Idle:
                agent.isStopped = true; // Stop moving
                animator.SetBool("isidle",true);
                stateTimer = Random.Range(minIdleTime, maxIdleTime); // Set random idle time
                break;

            case PigState.Wandering:
                agent.isStopped = false;
                animator.SetBool("isidle", false);
                agent.speed = walkSpeed;
                SetNewWanderDestination();
                break;

            case PigState.Fleeing:
                agent.isStopped = false;
                animator.SetBool("isidle", false);
                agent.speed = runSpeed; // Run!
                stateTimer = fleeDuration;
                break;
        }
    }

    // --- State Handling Methods ---

    private void HandleIdleState()
    {
        // If the player gets too close, flee!
        if (Vector3.Distance(transform.position, player.transform.position) < fleeDistance)
        {
            SetState(PigState.Fleeing);
            return;
        }

        // Count down the idle timer
        stateTimer -= Time.deltaTime;
        if (stateTimer <= 0)
        {
            SetState(PigState.Wandering); // Time to wander
        }
    }

    private void HandleWanderingState()
    {
        // If the player gets too close, flee!
        if (Vector3.Distance(transform.position, player.transform.position) < fleeDistance)
        {
            SetState(PigState.Fleeing);
            return;
        }

        // If we've reached our destination, go idle
        if (!agent.pathPending && agent.remainingDistance <= agent.stoppingDistance)
        {
            SetState(PigState.Idle);
        }
    }

    private void HandleFleeingState()
    {
        // Flee from the player's position
        Vector3 directionFromPlayer = transform.position - player.transform.position;
        Vector3 fleeDestination = transform.position + directionFromPlayer.normalized * 5f; // Target a point away from the player

        // Make sure the flee point is on the NavMesh
        NavMeshHit hit;
        if (NavMesh.SamplePosition(fleeDestination, out hit, wanderRadius, NavMesh.AllAreas))
        {
            agent.SetDestination(hit.position);
        }

        // Count down the flee timer
        stateTimer -= Time.deltaTime;
        if (stateTimer <= 0)
        {
            SetState(PigState.Wandering); // Calm down and start wandering again
        }
    }

    // --- Helper Methods ---

    private void SetNewWanderDestination()
    {
        Vector3 randomDirection = Random.insideUnitSphere * wanderRadius;
        randomDirection += transform.position;
        NavMeshHit hit;
        if (NavMesh.SamplePosition(randomDirection, out hit, wanderRadius, NavMesh.AllAreas))
        {
            agent.SetDestination(hit.position);
        }
    }

    // Use a "Speed" float in your Animator for more flexible animation
    private void UpdateAnimator()
    {
        // Get the agent's speed and normalize it by its max possible speed
        float normalizedSpeed = agent.velocity.magnitude / runSpeed;
        animator.SetFloat("Speed", normalizedSpeed);
    }
}