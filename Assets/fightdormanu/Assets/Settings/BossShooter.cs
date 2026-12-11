using UnityEngine;

public class BossShooter : MonoBehaviour
{
    [Header("Movement Settings")]
    public Transform leftPoint;
    public Transform rightPoint;
    public float speed = 3f;

    [Header("Shooting Settings")]
    public GameObject projectilePrefab;
    public Transform firePoint;
    public float shotsPerSecond = 1f;

    [Header("Audio")]
    public AudioSource shootingSound;

    [Header("Target")]
    [Tooltip("Assign the player Transform here or leave empty to find by tag at runtime.")]
    public Transform player;

    private Vector3 targetPosition;
    private float shootTimer = 0f;

    void Start()
    {
        targetPosition = rightPoint.position;

        if (player == null)
        {
            GameObject playerObj = GameObject.FindGameObjectWithTag("Player");
            if (playerObj != null)
            {
                player = playerObj.transform;
            }
            else
            {
                Debug.LogWarning("Player not assigned and not found by tag 'Player'.");
            }
        }
    }

    void Update()
    {
        Move();

        Shoot();
    }

    void Move()
    {
        transform.position = Vector3.MoveTowards(transform.position, targetPosition, speed * Time.deltaTime);

        if (Vector3.Distance(transform.position, targetPosition) < 0.1f)
        {
            targetPosition = (targetPosition == rightPoint.position) ? leftPoint.position : rightPoint.position;
        }
    }

    void Shoot()
    {
        if (player == null) return;

        shootTimer += Time.deltaTime;
        if (shootTimer >= 1f / shotsPerSecond)
        {
            shootTimer = 0f;

            Vector2 direction = (player.position - firePoint.position).normalized;

            GameObject proj = Instantiate(projectilePrefab, firePoint.position, Quaternion.identity);

            Projectile projectileScript = proj.GetComponent<Projectile>();
            if (projectileScript != null)
            {
                projectileScript.SetDirection(direction);
            }
            else
            {
                Debug.LogWarning("Projectile prefab missing Projectile script.");
            }

            if (shootingSound != null)
            {
                shootingSound.Play();
            }
        }
    }
}

