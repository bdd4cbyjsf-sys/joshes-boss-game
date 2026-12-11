using UnityEngine;

public class BossMitosisProjectile : MonoBehaviour
{
    [Header("Movement")]
    public float speed = 6f;
    [Range(0f, 10f)] public float homingStrength = 0f;
    public float wobbleAmplitude = 1.5f;
    public float wobbleFrequency = 3f;
    public float lifetime = 6f;

    [Header("Cloning")]
    public int maxGeneration = 3;
    public float splitDelay = 1.2f;
    public int clonesPerSplit = 2;
    public float splitAngle = 35f;
    public float splitSpeedMultiplier = 0.9f;
    public float sizeShrink = 0.7f;
    public bool splitOnDeath = true;

    private Vector2 moveDirection;
    private Transform target;
    private int generation;
    private float age;
    private float splitTimer;
    private float wobblePhase;

    public int Generation
    {
        get { return generation; }
    }

    public void Launch(Vector2 direction, int startGeneration)
    {
        moveDirection = direction.sqrMagnitude > 0f ? direction.normalized : Vector2.right;
        generation = startGeneration;

        float angle = Mathf.Atan2(moveDirection.y, moveDirection.x) * Mathf.Rad2Deg;
        transform.rotation = Quaternion.Euler(0f, 0f, angle);
    }

    private void Start()
    {
        if (moveDirection == Vector2.zero)
            moveDirection = transform.right;

        wobblePhase = Random.value * Mathf.PI * 2f;

        if (target == null)
        {
            GameObject playerObj = GameObject.FindGameObjectWithTag("Player");
            if (playerObj != null)
                target = playerObj.transform;
        }
    }

    private void Update()
    {
        age += Time.deltaTime;
        splitTimer += Time.deltaTime;

        Move();
        TrySplit();

        if (age >= lifetime)
            Expire();
    }

    private void Move()
    {
        if (homingStrength > 0f && target != null)
        {
            Vector2 toTarget = ((Vector2)target.position - (Vector2)transform.position).normalized;
            moveDirection = Vector2.Lerp(moveDirection, toTarget, homingStrength * Time.deltaTime).normalized;
        }

        Vector2 perpendicular = new Vector2(-moveDirection.y, moveDirection.x);
        float wobble = Mathf.Sin(age * wobbleFrequency + wobblePhase) * wobbleAmplitude;

        Vector2 motion = (moveDirection * speed) + (perpendicular * wobble);
        transform.position += (Vector3)(motion * Time.deltaTime);

        float angle = Mathf.Atan2(moveDirection.y, moveDirection.x) * Mathf.Rad2Deg;
        transform.rotation = Quaternion.Euler(0f, 0f, angle);
    }

    private void TrySplit()
    {
        if (generation >= maxGeneration)
            return;

        if (splitTimer < splitDelay)
            return;

        splitTimer = 0f;
        Split();
    }

    private void Split()
    {
        float baseAngle = Mathf.Atan2(moveDirection.y, moveDirection.x) * Mathf.Rad2Deg;

        for (int i = 0; i < clonesPerSplit; i++)
        {
            float offset = 0f;

            if (clonesPerSplit > 1)
            {
                float t = i / (float)(clonesPerSplit - 1);
                offset = Mathf.Lerp(-splitAngle, splitAngle, t);
            }

            float rad = (baseAngle + offset) * Mathf.Deg2Rad;
            Vector2 direction = new Vector2(Mathf.Cos(rad), Mathf.Sin(rad));

            GameObject clone = Instantiate(gameObject, transform.position, Quaternion.identity);
            clone.transform.localScale = transform.localScale * sizeShrink;

            BossMitosisProjectile cloneScript = clone.GetComponent<BossMitosisProjectile>();
            if (cloneScript != null)
            {
                cloneScript.speed = speed * splitSpeedMultiplier;
                cloneScript.homingStrength = homingStrength;
                cloneScript.wobbleAmplitude = wobbleAmplitude;
                cloneScript.wobbleFrequency = wobbleFrequency;
                cloneScript.lifetime = lifetime;
                cloneScript.maxGeneration = maxGeneration;
                cloneScript.splitDelay = splitDelay;
                cloneScript.clonesPerSplit = clonesPerSplit;
                cloneScript.splitAngle = splitAngle;
                cloneScript.splitSpeedMultiplier = splitSpeedMultiplier;
                cloneScript.sizeShrink = sizeShrink;
                cloneScript.splitOnDeath = splitOnDeath;
                cloneScript.target = target;
                cloneScript.Launch(direction, generation + 1);
            }
        }
    }

    private void Expire()
    {
        if (splitOnDeath && generation < maxGeneration)
            Split();

        Destroy(gameObject);
    }
}
