
using UnityEngine;
using System.Collections;

public class ShootingFormation2D : MonoBehaviour
{
    [Header("Prefab")]
    public GameObject bulletPrefab;

    [Header("Fire Point (Optional)")]
    public Transform firePoint;

    [Header("Settings")]
    public float bulletSpeed = 8f;
    public float returnAfter = 4f;
    public float spreadAngle = 45f;

    [Header("Spread")]
    public float spreadSpeed = 8f;

    void Update()
    {
        // Press Space to fire the 4 bullets.
        if (Input.GetKeyDown(KeyCode.Space))
        {
            StartCoroutine(FirePattern());
        }
    }

    IEnumerator FirePattern()
    {
        if (bulletPrefab == null)
        {
            Debug.LogError("Drag your bullet prefab into the Inspector!");
            yield break;
        }

        Vector3 spawnPosition = firePoint != null
            ? firePoint.position
            : transform.position;

        // Four diagonal directions.
        float[] angles = { 45f, 135f, 225f, 315f };

        GameObject[] bullets = new GameObject[4];

        for (int i = 0; i < 4; i++)
        {
            bullets[i] = Instantiate(
                bulletPrefab,
                spawnPosition,
                Quaternion.identity
            );

            Rigidbody2D rb = bullets[i].GetComponent<Rigidbody2D>();

            if (rb != null)
            {
                float angle = angles[i] * Mathf.Deg2Rad;

                Vector2 direction = new Vector2(
                    Mathf.Cos(angle),
                    Mathf.Sin(angle)
                );

                rb.linearVelocity = direction * bulletSpeed;
            }
        }

        // Wait four seconds.
        yield return new WaitForSeconds(returnAfter);

        // Pull the bullets toward the center, then spread them outward.
        Vector3 center = firePoint != null
            ? firePoint.position
            : transform.position;

        for (int i = 0; i < bullets.Length; i++)
        {
            if (bullets[i] == null) continue;

            Rigidbody2D rb = bullets[i].GetComponent<Rigidbody2D>();

            if (rb != null)
                rb.linearVelocity = Vector2.zero;

            StartCoroutine(ReturnAndSpread(bullets[i], center, angles[i]));
        }
    }

    IEnumerator ReturnAndSpread(
        GameObject bullet,
        Vector3 center,
        float angle)
    {
        float duration = 0.5f;
        float elapsed = 0f;
        Vector3 start = bullet.transform.position;

        // Return toward the middle.
        while (elapsed < duration && bullet != null)
        {
            elapsed += Time.deltaTime;

            bullet.transform.position = Vector3.Lerp(
                start,
                center,
                elapsed / duration
            );

            yield return null;
        }

        if (bullet == null) yield break;

        // Spread outward again at speed 8.
        float rad = angle * Mathf.Deg2Rad;

        Vector2 direction = new Vector2(
            Mathf.Cos(rad),
            Mathf.Sin(rad)
        );

        Rigidbody2D rb = bullet.GetComponent<Rigidbody2D>();

        if (rb != null)
        {
            rb.linearVelocity = direction * spreadSpeed;
        }
    }
}
