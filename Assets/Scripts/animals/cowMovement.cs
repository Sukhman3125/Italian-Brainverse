using UnityEngine;
using UnityEngine.AI;

[RequireComponent(typeof(AudioSource))] // Ensures an AudioSource component exists
public class cowmovement : MonoBehaviour
{
    // --- Components & Player ---
    NavMeshAgent agent;
    GameObject player;
    private Animator animator;
    private AudioSource audioSource;

    public AudioClip[] audioClips; // Renamed for clarity

    [Header("AI Settings")]
    public float chaseDistance = 10f;
    public float wanderRadius = 15f;
    [Tooltip("How fast the agent can turn in degrees per second.")]
    public float turnSpeed = 120f;
    [Tooltip("The minimum angle (in degrees) for a new wander direction.")]
    public float minWanderAngle = -45f; // NEW: Minimum angle for random direction
    [Tooltip("The maximum angle (in degrees) for a new wander direction.")]
    public float maxWanderAngle = 45f; // NEW: Maximum angle for random direction


    [Header("Random Sound Settings")]
    public float minSoundInterval = 2f;   // Minimum seconds between sounds
    public float maxSoundInterval = 5f;   // Maximum seconds between sounds
    private float soundTimer;              // Internal timer

    private bool playFirstClip = true; // Renamed for clarity, starts with the first clip

    void Start()
    {
        agent = GetComponent<NavMeshAgent>();
        player = GameObject.FindGameObjectWithTag("Player");
        animator = GetComponent<Animator>();
        audioSource = GetComponent<AudioSource>();

        // Set the agent's rotation speed
        agent.angularSpeed = turnSpeed;

        // Set the initial random time for the first sound
        soundTimer = Random.Range(minSoundInterval, maxSoundInterval);
    }

    void Update()
    {
        if (player == null)
        {
            agent.isStopped = true;
            UpdateAnimation();
            return;
        }

        float distanceToPlayer = Vector3.Distance(transform.position, player.transform.position);

        // --- STATE DECISION ---
        if (distanceToPlayer < chaseDistance)
        {
            // --- CHASE STATE ---
            agent.isStopped = false;
            agent.SetDestination(player.transform.position);
           

            // Stop any random sound that might be playing
            soundTimer -= Time.deltaTime;
            if (soundTimer <= 0)
            {
                // Make sure the audio source exists and there are at least 2 clips
                if (audioSource != null && audioClips.Length > 0)
                {
                    audioSource.clip = audioClips[0];
                    audioSource.Play();
                }

                // Reset the timer for the next sound
                soundTimer = Random.Range(minSoundInterval, maxSoundInterval);
            }
        }
        else
        {
            // --- WANDER STATE ---
            if (agent.remainingDistance <= agent.stoppingDistance)
            {
                MoveRandom();
            }

            // Count down the timer to play a sound
            soundTimer -= Time.deltaTime;
            if (soundTimer <= 0)
            {
                // Make sure the audio source exists and there are at least 2 clips
                if (audioSource != null && audioClips.Length >= 2)
                {
                    // 1. Choose the clip based on the boolean
                    audioSource.clip = playFirstClip ? audioClips[0] : audioClips[1];

                    // 2. Play the chosen clip
                    audioSource.Play();

                    // 3. Flip the boolean for next time
                    playFirstClip = !playFirstClip;
                }

                // 4. Reset the timer for the next sound
                soundTimer = Random.Range(minSoundInterval, maxSoundInterval);
            }
        }

        UpdateAnimation();
    }

    /// <summary>
    /// Finds a new random point to move to within a clamped angle.
    /// </summary>
    void MoveRandom()
    {
        // --- NEW WANDER LOGIC ---
        // 1. Get a random angle between the min and max values.
        float randomAngle = Random.Range(minWanderAngle, maxWanderAngle);

        // 2. Create a rotation from this angle around the Y axis.
        Quaternion randomRotation = Quaternion.Euler(0, randomAngle, 0);

        // 3. Apply this rotation to the agent's forward direction to get a new direction.
        Vector3 direction = randomRotation * transform.forward;

        // 4. Calculate the target position based on the new direction and wander radius.
        Vector3 targetPosition = transform.position + direction * wanderRadius;

        NavMeshHit hit;
        // 5. Find the closest valid point on the NavMesh to the target position.
        if (NavMesh.SamplePosition(targetPosition, out hit, wanderRadius, NavMesh.AllAreas))
        {
            agent.isStopped = false;
            agent.SetDestination(hit.position);
        }
    }

    void UpdateAnimation()
    {
        if (agent.velocity.magnitude < 0.1f)
        {
            animator.SetBool("isIdle", true);
        }
        else
        {
            animator.SetBool("isIdle", false);
        }
    }
}
