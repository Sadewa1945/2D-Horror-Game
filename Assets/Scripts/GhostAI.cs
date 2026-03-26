using UnityEngine;

public class GhostAI : MonoBehaviour
{
    public Transform player;
    public float speed = 2f;
    public float chaseDistance = 5f;
    public float patrolDistance = 3f;

    public enum Direction { Horizontal, Vertical }
    public Direction direction = Direction.Horizontal;
    public AudioSource chaseMusic;
    private CharacterMovement movement;
    public HideOnBatu playerHide;
    private Vector2 pointA;
    private Vector2 pointB;
    private bool movingToB = true;
    private bool isChasing = false;
    private PlayerHealth playerHealth; // Reference ke PlayerHealth script

    private float damageCooldown = 2f; // cooldown 2 detik agar tidak langsung habis darahnya
    private float lastDamageTime = -999f; // waktu terakhir player kena damage
    
    private bool isIgnoringPlayer = false; // Setelah damage, dia ignoring 15 detik

    private void Start()
    {
        pointA = transform.position;

        if (direction == Direction.Horizontal)
            pointB = pointA + Vector2.right * patrolDistance;
        else
            pointB = pointA + Vector2.up * patrolDistance;

        // Cari PlayerHealth script dari player
        if (player != null)
        {
            playerHealth = player.GetComponent<PlayerHealth>();
            if (playerHealth == null)
            {
                Debug.LogWarning("PlayerHealth script tidak ditemukan di player!");
            }
        }
    }

    private void Update()
    {
        if (player == null ||
            playerHide == null ||
            isIgnoringPlayer) // Jika sedang ignore, dia gak chase
        {
            StopChaseMusic();
            Patrol();
            isChasing = false;
            return;
        }
  
        float distanceToPlayer = Vector2.Distance(transform.position, player.position);
        bool canChase = distanceToPlayer <= chaseDistance && !playerHide.isHidden;

        if (canChase)
        {
            if (!isChasing && chaseMusic != null && !chaseMusic.isPlaying)
            {
                chaseMusic.Play();
                isChasing = true;
            }
            ChasePlayer();
        }
        else
        {
            if (isChasing && chaseMusic != null && chaseMusic.isPlaying)
            {
                chaseMusic.Stop();
                isChasing = false;
            }
            Patrol();
        }
    }
  
    private void StopChaseMusic()
    {
        if (chaseMusic != null && chaseMusic.isPlaying)
        {
            chaseMusic.Stop();
            isChasing = false;
        }
    }

    void ChasePlayer()
    {
        Vector2 directionToPlayer = ((Vector2)player.position - (Vector2)transform.position).normalized;

        if (directionToPlayer.x > 0.01f)
            transform.localScale = new Vector3(1, 1, 1);
        else if (directionToPlayer.x < -0.01f)
            transform.localScale = new Vector3(-1, 1, 1);

        transform.position = Vector2.MoveTowards(transform.position, player.position, speed * Time.deltaTime);
    }

    void Patrol()
    {
        Vector2 target = movingToB ? pointB : pointA;
        Vector2 directionToTarget = (target - (Vector2)transform.position).normalized;

        if (directionToTarget.x > 0.01f)
            transform.localScale = new Vector3(1, 1, 1);
        else if (directionToTarget.x < -0.01f)
            transform.localScale = new Vector3(-1, 1, 1);

        transform.position = Vector2.MoveTowards(transform.position, target, speed * Time.deltaTime);

        if (Vector2.Distance(transform.position, target) < 0.1f)
            movingToB = !movingToB;
    }
  
    private void OnTriggerStay2D(Collider2D collision)
    {
        if (collision.transform == player && !playerHide.isHidden && !isIgnoringPlayer)
        {
            if (playerHealth != null && Time.time - lastDamageTime > damageCooldown)
            {
                if (chaseMusic != null && chaseMusic.isPlaying)
                {
                    chaseMusic.Stop();
                    isChasing = false;
                }
                
                playerHealth.TakeDamage();
                lastDamageTime = Time.time;

                // Setelah damage, ghost ignoring 15 detik
                isIgnoringPlayer = true;
                Invoke(nameof(ResetIgnore), 15f);
            }
        }
    }

    private void ResetIgnore()
    {
        isIgnoringPlayer = false;
    }
}
