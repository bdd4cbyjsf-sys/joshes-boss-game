using System.Collections;
using UnityEngine;

public class TwinSwarmAttack : MonoBehaviour
{
    [Header("Prefabs")]
    [Tooltip("Prefab used for every other clone.")]
    public GameObject prefabA;

    [Tooltip("Prefab used for the remaining clones.")]
    public GameObject prefabB;

    [Header("Spawning")]
    public int cloneCount = 10;
    public float spreadDuration = 1.25f;
    public float spawnStagger = 0.05f;

    [Header("Movement")]
    public float orbitRadius = 3f;
    public float radiusVariance = 1.2f;
    public float orbitSpeed = 90f;
    public float wobbleFrequency = 0.8f;
    public float chaseSpeed = 0.6f;
    public float spinSpeed = 180f;
    public float lifetime = 8f;

    [Header("Timing")]
    public bool autoAttack = true;
    public float initialDelay = 1f;
    public float attackInterval = 6f;

    [Header("Target")]
    [Tooltip("Assign the player here, or leave empty to find it by tag.")]
    public Transform player;
    public string playerTag = "Player";

    private bool attacking;

    private void Awake()
    {
        if (player == null)
        {
            GameObject found = GameObject.FindWithTag(playerTag);
            if (found != null)
            {
                player = found.transform;
            }
        }
    }

    private void Start()
    {
        if (autoAttack)
        {
            StartCoroutine(AttackLoop());
        }
    }

    private IEnumerator AttackLoop()
    {
        if (initialDelay > 0f)
        {
            yield return new WaitForSeconds(initialDelay);
        }

        while (true)
        {
            Attack();
            yield return new WaitForSeconds(attackInterval);
        }
    }

    public void Attack()
    {
        if (attacking)
        {
            return;
        }

        if (prefabA == null && prefabB == null)
        {
            Debug.LogWarning("TwinSwarmAttack: Assign at least one prefab.", this);
            return;
        }

        StartCoroutine(SpawnSwarm());
    }

    private IEnumerator SpawnSwarm()
    {
        attacking = true;

        Vector3 center = transform.position;
        int count = Mathf.Max(1, cloneCount);
        float angleStep = 360f / count;
        float startAngle = Random.Range(0f, 360f);

        for (int i = 0; i < count; i++)
        {
            GameObject prefab = (i % 2 == 0) ? prefabA : prefabB;
            if (prefab == null)
            {
                prefab = (i % 2 == 0) ? prefabB : prefabA;
            }
            if (prefab == null)
            {
                continue;
            }

            Vector3 spawnPosition = center + (Vector3)(Random.insideUnitCircle * 0.15f);
            GameObject clone = Instantiate(prefab, spawnPosition, Quaternion.identity);

            TwinSwarmMover mover = clone.GetComponent<TwinSwarmMover>();
            if (mover == null)
            {
                mover = clone.AddComponent<TwinSwarmMover>();
            }

            float direction = Random.value < 0.5f ? 1f : -1f;
            float speedScale = Random.Range(0.8f, 1.25f);

            mover.Initialise(
                player,
                center,
                startAngle + i * angleStep,
                Mathf.Max(0.5f, orbitRadius + Random.Range(-radiusVariance, radiusVariance)),
                orbitSpeed * direction * speedScale,
                wobbleFrequency * Random.Range(0.7f, 1.4f),
                Mathf.Max(0.1f, radiusVariance * Random.Range(0.5f, 1.5f)),
                spinSpeed * (Random.value < 0.5f ? 1f : -1f),
                chaseSpeed,
                spreadDuration * Random.Range(0.85f, 1.2f),
                lifetime
            );

            if (spawnStagger > 0f)
            {
                yield return new WaitForSeconds(spawnStagger);
            }
        }

        attacking = false;
    }
}

public class TwinSwarmMover : MonoBehaviour
{
    private Transform target;
    private Vector3 centre;
    private float angle;
    private float baseRadius;
    private float angularSpeed;
    private float wobbleFrequency;
    private float wobbleAmount;
    private float spinSpeed;
    private float chaseSpeed;
    private float spreadDuration;
    private float lifetime;
    private float phase;
    private float age;

    public void Initialise(
        Transform target,
        Vector3 centre,
        float startAngle,
        float radius,
        float angularSpeed,
        float wobbleFrequency,
        float wobbleAmount,
        float spinSpeed,
        float chaseSpeed,
        float spreadDuration,
        float lifetime)
    {
        this.target = target;
        this.centre = centre;
        this.angle = startAngle;
        this.baseRadius = Mathf.Max(0.1f, radius);
        this.angularSpeed = angularSpeed;
        this.wobbleFrequency = wobbleFrequency;
        this.wobbleAmount = wobbleAmount;
        this.spinSpeed = spinSpeed;
        this.chaseSpeed = chaseSpeed;
        this.spreadDuration = Mathf.Max(0.01f, spreadDuration);
        this.lifetime = Mathf.Max(0.1f, lifetime);
        this.phase = Random.Range(0f, Mathf.PI * 2f);
        this.age = 0f;
    }

    private void Update()
    {
        float dt = Time.deltaTime;
        age += dt;

        if (target != null && chaseSpeed > 0f)
        {
            centre = Vector3.MoveTowards(centre, target.position, chaseSpeed * dt);
        }

        angle += angularSpeed * dt;

        float spread = Mathf.SmoothStep(0f, 1f, Mathf.Clamp01(age / spreadDuration));
        float wobble = Mathf.Sin(age * wobbleFrequency * Mathf.PI * 2f + phase);
        float radius = (baseRadius + wobble * wobbleAmount) * spread;
        float sway = Mathf.Sin(age * wobbleFrequency * Mathf.PI * 2f + phase) * 10f;

        float radians = (angle + sway) * Mathf.Deg2Rad;
        Vector3 offset = new Vector3(Mathf.Cos(radians), Mathf.Sin(radians), 0f) * radius;

        transform.position = centre + offset;
        transform.Rotate(0f, 0f, spinSpeed * dt);

        if (age >= lifetime)
        {
            Destroy(gameObject);
        }
    }
}
