using System.Collections;
using UnityEngine;

public class FallingBombAttack : MonoBehaviour
{
    [Header("Prefabs")]
    [Tooltip("Bomb prefab that is cloned across the top of the camera.")]
    public GameObject bombPrefab;

    [Tooltip("Explosion prefab spawned where each bomb lands.")]
    public GameObject explosionPrefab;

    [Header("Bomb Rain")]
    [Min(1)]
    public int bombCount = 12;

    [Tooltip("Optional empty that marks the spawn line above the camera. Bombs spawn along its horizontal line.")]
    public Transform startPoint;

    [Tooltip("Fallback height above the camera top when no Start Point is assigned.")]
    public float spawnHeightAboveCamera = 2f;

    [Tooltip("Keeps the bomb spread and landing point away from the camera edges.")]
    public float edgePadding = 0.5f;

    [Tooltip("Random horizontal offset applied to each bomb while staying inside the camera.")]
    public float horizontalJitter = 0f;

    [Tooltip("Spawn each bomb at a random position inside the camera instead of an even row above it.")]
    public bool randomPositionsWithinCamera = false;

    [Min(0f)]
    public float spawnStagger = 0.05f;

    public float fallSpeed = 8f;

    [Tooltip("World Z position used for bombs and explosions.")]
    public float spawnZ = 0f;

    [Tooltip("World rotation applied to every spawned bomb.")]
    public Vector3 bombRotation = new Vector3(0f, 0f, 321.745117f);

    [Header("Explosion")]
    [Min(0f)]
    public float explosionFadeDuration = 1.45f;

    [Tooltip("Optional animation clip played once on the explosion before and during the fade.")]
    public AnimationClip explosionAnimation;

    [Header("Trigger")]
    public bool attackOnEnable = true;
    public bool repeatAttack = false;
    public float initialDelay = 0f;
    public float attackInterval = 8f;

    [Header("Camera")]
    [Tooltip("Defaults to Camera.main when empty.")]
    public Camera targetCamera;

    private Coroutine loopRoutine;
    private Coroutine spawnRoutine;

    private void Awake()
    {
        if (targetCamera == null)
        {
            targetCamera = Camera.main;
        }
    }

    private void OnEnable()
    {
        if (!attackOnEnable)
        {
            return;
        }

        if (loopRoutine != null)
        {
            StopCoroutine(loopRoutine);
        }

        loopRoutine = StartCoroutine(AttackLoop());
    }

    private void OnDisable()
    {
        if (loopRoutine != null)
        {
            StopCoroutine(loopRoutine);
            loopRoutine = null;
        }

        if (spawnRoutine != null)
        {
            StopCoroutine(spawnRoutine);
            spawnRoutine = null;
        }
    }

    public void Attack()
    {
        if (bombPrefab == null)
        {
            Debug.LogWarning("FallingBombAttack: Assign a bomb prefab.", this);
            return;
        }

        if (targetCamera == null)
        {
            targetCamera = Camera.main;
        }

        if (targetCamera == null)
        {
            Debug.LogWarning("FallingBombAttack: No main camera found.", this);
            return;
        }

        if (spawnRoutine != null)
        {
            StopCoroutine(spawnRoutine);
        }

        spawnRoutine = StartCoroutine(SpawnBombs());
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

            if (!repeatAttack)
            {
                break;
            }

            yield return new WaitForSeconds(attackInterval);
        }

        loopRoutine = null;
    }

    private IEnumerator SpawnBombs()
    {
        if (!TryGetCameraBounds(out float left, out float right, out float top, out float bottom))
        {
            spawnRoutine = null;
            yield break;
        }

        int count = Mathf.Max(1, bombCount);
        float usableLeft = left + edgePadding;
        float usableRight = right - edgePadding;

        if (usableRight < usableLeft)
        {
            usableLeft = left;
            usableRight = right;
        }

        float targetY = bottom + edgePadding;
        float aboveCameraY = startPoint != null ? startPoint.position.y : top + spawnHeightAboveCamera;
        float randomMinY = targetY;
        float randomMaxY = top - edgePadding;

        if (randomMaxY < randomMinY)
        {
            randomMaxY = randomMinY;
        }

        for (int i = 0; i < count; i++)
        {
            float x;
            float spawnY;

            if (randomPositionsWithinCamera)
            {
                x = Random.Range(usableLeft, usableRight);
                spawnY = startPoint != null
                    ? aboveCameraY
                    : Random.Range(randomMinY, randomMaxY);
            }
            else
            {
                float t = count == 1 ? 0.5f : i / (float)(count - 1);
                x = Mathf.Lerp(usableLeft, usableRight, t);
                spawnY = aboveCameraY;

                if (horizontalJitter > 0f)
                {
                    x = Mathf.Clamp(
                        x + Random.Range(-horizontalJitter, horizontalJitter),
                        usableLeft,
                        usableRight
                    );
                }
            }

            Vector3 spawnPosition = new Vector3(x, spawnY, spawnZ);
            GameObject bomb = Instantiate(bombPrefab, spawnPosition, Quaternion.Euler(bombRotation));

            FallingBomb fallingBomb = bomb.GetComponent<FallingBomb>();
            if (fallingBomb == null)
            {
                fallingBomb = bomb.AddComponent<FallingBomb>();
            }

            fallingBomb.Initialise(
                targetY,
                fallSpeed,
                explosionPrefab,
                explosionFadeDuration,
                explosionAnimation
            );

            if (spawnStagger > 0f)
            {
                yield return new WaitForSeconds(spawnStagger);
            }
        }

        spawnRoutine = null;
    }

    private bool TryGetCameraBounds(out float left, out float right, out float top, out float bottom)
    {
        left = right = top = bottom = 0f;

        if (targetCamera == null)
        {
            return false;
        }

        if (targetCamera.orthographic)
        {
            float halfHeight = targetCamera.orthographicSize;
            float halfWidth = halfHeight * targetCamera.aspect;
            Vector3 position = targetCamera.transform.position;

            left = position.x - halfWidth;
            right = position.x + halfWidth;
            top = position.y + halfHeight;
            bottom = position.y - halfHeight;
        }
        else
        {
            float depth = Mathf.Abs(targetCamera.transform.position.z - spawnZ);
            Vector3 bottomLeft = targetCamera.ViewportToWorldPoint(new Vector3(0f, 0f, depth));
            Vector3 topRight = targetCamera.ViewportToWorldPoint(new Vector3(1f, 1f, depth));

            left = bottomLeft.x;
            right = topRight.x;
            bottom = bottomLeft.y;
            top = topRight.y;
        }

        return true;
    }
}

public class FallingBomb : MonoBehaviour
{
    private float targetY;
    private float fallSpeed;
    private GameObject explosionPrefab;
    private float explosionFadeDuration;
    private AnimationClip explosionAnimation;

    public void Initialise(
        float targetY,
        float fallSpeed,
        GameObject explosionPrefab,
        float explosionFadeDuration,
        AnimationClip explosionAnimation)
    {
        this.targetY = targetY;
        this.fallSpeed = Mathf.Max(0.01f, fallSpeed);
        this.explosionPrefab = explosionPrefab;
        this.explosionFadeDuration = explosionFadeDuration;
        this.explosionAnimation = explosionAnimation;
    }

    private void Update()
    {
        Vector3 position = transform.position;
        position.y -= fallSpeed * Time.deltaTime;

        if (position.y <= targetY)
        {
            position.y = targetY;
            transform.position = position;
            Explode();
            return;
        }

        transform.position = position;
    }

    private void Explode()
    {
        if (explosionPrefab != null)
        {
            GameObject explosion = Instantiate(explosionPrefab, transform.position, transform.rotation);

            ExplosionFade fade = explosion.GetComponent<ExplosionFade>();
            if (fade == null)
            {
                fade = explosion.AddComponent<ExplosionFade>();
            }

            fade.Initialise(explosionFadeDuration, explosionAnimation);
        }

        gameObject.SetActive(false);
    }
}

public class ExplosionFade : MonoBehaviour
{
    private float duration;
    private AnimationClip animationClip;
    private SpriteRenderer[] spriteRenderers;
    private Color[] initialColors;

    public void Initialise(float duration, AnimationClip animationClip)
    {
        this.duration = Mathf.Max(0.0001f, duration);
        this.animationClip = animationClip;
        StartCoroutine(FadeRoutine());
    }

    private IEnumerator FadeRoutine()
    {
        spriteRenderers = GetComponentsInChildren<SpriteRenderer>(true);
        initialColors = new Color[spriteRenderers.Length];

        float clipLength = animationClip != null ? animationClip.length : 0f;

        if (clipLength > 0f)
        {
            animationClip.SampleAnimation(gameObject, 0f);
        }

        for (int i = 0; i < spriteRenderers.Length; i++)
        {
            if (spriteRenderers[i] != null)
            {
                initialColors[i] = spriteRenderers[i].color;
            }
        }

        float timer = 0f;

        while (timer < duration)
        {
            timer += Time.deltaTime;

            if (clipLength > 0f)
            {
                animationClip.SampleAnimation(gameObject, Mathf.Min(timer, clipLength));
            }

            float alpha = 1f - Mathf.Clamp01(timer / duration);

            for (int i = 0; i < spriteRenderers.Length; i++)
            {
                if (spriteRenderers[i] == null)
                {
                    continue;
                }

                Color color = initialColors[i];
                color.a = initialColors[i].a * alpha;
                spriteRenderers[i].color = color;
            }

            yield return null;
        }

        gameObject.SetActive(false);
    }
}
