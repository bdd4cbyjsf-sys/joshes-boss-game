
using UnityEngine;

public class BossBulletAttack : MonoBehaviour
{
    public enum AttackPattern { Rocket, Swirl, UpDown }

    [Header("General")]
    public AttackPattern pattern = AttackPattern.Rocket;
    public GameObject bulletPrefab;
    public Transform firePoint;
    public float fireRate = 1.5f;
    public float bulletSpeed = 6f;
    public float lifetime = 6f;

    [Header("Rocket")]
    public Transform target;
    public float turnSpeed = 180f;

    [Header("Swirl")]
    public int swirlCount = 8;
    public float swirlSpinSpeed = 200f;

    [Header("Up Down")]
    public float waveAmplitude = 1.5f;
    public float waveFrequency = 1f;

    private float nextFireTime;
    private float swirlOffset;

    private void Awake()
    {
        if (firePoint == null)
        {
            firePoint = transform;
        }

        if (target == null)
        {
            GameObject player = GameObject.FindWithTag("Player");

            if (player != null)
            {
                target = player.transform;
            }
        }
    }

    private void OnDisable()
    {
        // Destroy all existing bullet clones
        foreach (Transform child in transform)
        {
            Destroy(child.gameObject);
        }

        // Reset firing timer
        nextFireTime = 0f;

        // Reset swirl pattern
        swirlOffset = 0f;
    }

    private void Update()
    {
        if (Time.time >= nextFireTime)
        {
            Fire();
            nextFireTime = Time.time + 1f / Mathf.Max(0.01f, fireRate);
        }
    }

    public void Fire()
    {
        if (bulletPrefab == null)
            return;

        switch (pattern)
        {
            case AttackPattern.Rocket:
                FireRocket();
                break;

            case AttackPattern.Swirl:
                FireSwirl();
                break;

            case AttackPattern.UpDown:
                FireUpDown();
                break;
        }
    }

    private void FireRocket()
    {
        Vector2 direction = Vector2.down;

        if (target != null)
        {
            direction = ((Vector2)target.position -
                         (Vector2)firePoint.position).normalized;
        }

        BossBullet bullet = CreateBullet();

        bullet.Initialize(new BulletConfig
        {
            movement = BossBullet.Movement.Homing,
            direction = direction,
            speed = bulletSpeed,
            lifetime = lifetime,
            target = target,
            turnSpeed = turnSpeed
        });
    }

    private void FireSwirl()
    {
        int count = Mathf.Max(1, swirlCount);
        float step = 360f / count;

        for (int i = 0; i < count; i++)
        {
            float angle = swirlOffset + i * step;

            Vector2 direction =
                Quaternion.Euler(0f, 0f, angle) * Vector2.right;

            BossBullet bullet = CreateBullet();

            bullet.Initialize(new BulletConfig
            {
                movement = BossBullet.Movement.Swirl,
                direction = direction,
                speed = bulletSpeed,
                lifetime = lifetime,
                spinSpeed = swirlSpinSpeed
            });
        }

        swirlOffset += step * 0.5f;
    }

    private void FireUpDown()
    {
        BossBullet bullet = CreateBullet();

        bullet.Initialize(new BulletConfig
        {
            movement = BossBullet.Movement.UpDown,
            direction = Vector2.left,
            speed = bulletSpeed,
            lifetime = lifetime,
            amplitude = waveAmplitude,
            frequency = waveFrequency
        });
    }

    // All bullet clones become children of this script's GameObject.
    private BossBullet CreateBullet()
    {
        GameObject instance = Instantiate(
            bulletPrefab,
            firePoint.position,
            firePoint.rotation,
            transform
        );

        BossBullet bullet = instance.GetComponent<BossBullet>();

        if (bullet == null)
        {
            bullet = instance.AddComponent<BossBullet>();
        }

        return bullet;
    }
}

[System.Serializable]
public struct BulletConfig
{
    public BossBullet.Movement movement;
    public Vector2 direction;
    public float speed;
    public float lifetime;
    public Transform target;
    public float turnSpeed;
    public float spinSpeed;
    public float amplitude;
    public float frequency;
}

public class BossBullet : MonoBehaviour
{
    public enum Movement { Straight, Homing, Swirl, UpDown }

    private Movement movement;
    private Vector2 direction;
    private float speed;
    private float lifetime;
    private Transform target;
    private float turnSpeed;
    private float spinSpeed;
    private float amplitude;
    private float frequency;
    private float age;
    private float startY;
    private float heading;

    public void Initialize(BulletConfig config)
    {
        movement = config.movement;

        direction = config.direction.sqrMagnitude > 0f
            ? config.direction.normalized
            : Vector2.right;

        speed = config.speed;
        lifetime = Mathf.Max(0.01f, config.lifetime);
        target = config.target;
        turnSpeed = config.turnSpeed;
        spinSpeed = config.spinSpeed;
        amplitude = config.amplitude;
        frequency = config.frequency;

        age = 0f;
        startY = transform.position.y;

        heading = Mathf.Atan2(direction.y, direction.x)
                  * Mathf.Rad2Deg;
    }

    private void Update()
    {
        age += Time.deltaTime;

        if (age >= lifetime)
        {
            Destroy(gameObject);
            return;
        }

        Vector2 position = transform.position;

        switch (movement)
        {
            case Movement.Homing:

                heading = SteerTowards(position, heading);

                direction = Quaternion.Euler(0f, 0f, heading)
                            * Vector2.right;

                position += direction * speed * Time.deltaTime;

                break;

            case Movement.Swirl:

                heading += spinSpeed * Time.deltaTime;

                direction = Quaternion.Euler(0f, 0f, heading)
                            * Vector2.right;

                position += direction * speed * Time.deltaTime;

                break;

            case Movement.UpDown:

                position += new Vector2(direction.x, 0f)
                            * speed * Time.deltaTime;

                position.y = startY +
                    Mathf.Sin(age * frequency * Mathf.PI * 2f)
                    * amplitude;

                heading = Mathf.Atan2(
                    Mathf.Cos(age * frequency * Mathf.PI * 2f)
                    * amplitude * frequency,
                    direction.x * speed
                ) * Mathf.Rad2Deg;

                break;

            default:

                position += direction * speed * Time.deltaTime;

                break;
        }

        transform.position = position;
        transform.rotation = Quaternion.Euler(0f, 0f, heading);
    }

    private float SteerTowards(Vector2 from, float currentHeading)
    {
        if (target == null)
            return currentHeading;

        Vector2 toTarget = (Vector2)target.position - from;

        if (toTarget.sqrMagnitude < 0.0001f)
            return currentHeading;

        float desiredHeading =
            Mathf.Atan2(toTarget.y, toTarget.x) * Mathf.Rad2Deg;

        return Mathf.MoveTowardsAngle(
            currentHeading,
            desiredHeading,
            turnSpeed * Time.deltaTime
        );
    }
}
