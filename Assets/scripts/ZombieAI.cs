using UnityEngine;
using UnityEngine.AI;

public class ZombieAI : MonoBehaviour
{
    public Transform player;
    private NavMeshAgent agent;
    public float attackRange = 2f;
    public int damageAmount = 10;
    public float attackCooldown = 1f;
    private float lastAttackTime = 0f;

    private Animator animator;
    private bool isAttacking = false;

    
    public AudioClip groanSound;
    public float soundTriggerDistance = 15f;
    public float soundInterval = 3f; 

    private AudioSource audioSource;
    private float nextSoundTime = 0f;

    void Start()
    {
        agent = GetComponent<NavMeshAgent>();
        animator = GetComponent<Animator>();

        if (player == null)
        {
            GameObject playerObj = GameObject.FindGameObjectWithTag("Player");
            if (playerObj != null)
                player = playerObj.transform;
        }

        
        audioSource = gameObject.AddComponent<AudioSource>();
        audioSource.clip = groanSound;
        audioSource.playOnAwake = false;
        audioSource.spatialBlend = 1f; // Makes the sound 3D and positional
        audioSource.minDistance = 1f;
        audioSource.maxDistance = soundTriggerDistance;
    }

    void Update()
    {
        if (player == null) return;

        float distanceToPlayer = Vector3.Distance(transform.position, player.position);

        //range forzombie sound
        if (distanceToPlayer <= soundTriggerDistance)
        {
            if (!audioSource.isPlaying && Time.time >= nextSoundTime)
            {
                audioSource.Play();
                nextSoundTime = Time.time + soundInterval + Random.Range(0f, 2f);
            }
        }

        if (distanceToPlayer <= attackRange)
        {
            agent.isStopped = true;
            if (Time.time - lastAttackTime >= attackCooldown && !isAttacking)
            {
                lastAttackTime = Time.time;
                isAttacking = true;
                AttackPlayer();
            }
            animator.SetTrigger("Attack");
        }
        else
        {
            agent.isStopped = false;
            agent.SetDestination(player.position);
            animator.SetBool("IsWalking", true);
        }
    }

    private void AttackPlayer()
    {
        if (Vector3.Distance(transform.position, player.position) <= attackRange)
        {
            player.GetComponent<PlayerHealth>().TakeDamage(damageAmount);
        }
        isAttacking = false;
    }
}
