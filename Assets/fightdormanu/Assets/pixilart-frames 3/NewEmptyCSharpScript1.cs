using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BlastAttack : MonoBehaviour
{
    [Header("References")]
    public GameObject projectilePrefab;
    public Transform position1;
    public GameObject warningObject; // NEW: Object that flashes before attack

    [Header("Blast Settings")]
    public int projectileCount = 12;
    public float blastDistance = 4f;
    public float moveSpeed = 5f;
    public float waitAtEdge = 0.3f;

    [Header("Warning Settings")]
    public float warningDuration = 2f; // NEW
    public float flashInterval = 0.2f; // NEW

    private readonly List<Transform> projectiles = new List<Transform>();
    private Coroutine attackLoop;

    private void OnEnable()
    {
        if (projectilePrefab == null || position1 == null)
        {
            Debug.LogError("Assign Projectile Prefab and Position 1!", this);
            return;
        }

        attackLoop = StartCoroutine(BlastLoop());
    }

    private void OnDisable()
    {
        if (attackLoop != null)
        {
            StopCoroutine(attackLoop);
            attackLoop = null;
        }

        foreach (Transform projectile in projectiles)
        {
            if (projectile != null)
                Destroy(projectile.gameObject);
        }

        projectiles.Clear();

        // NEW: Make sure the warning object is hidden when disabled
        if (warningObject != null)
            warningObject.SetActive(false);
    }

    private IEnumerator BlastLoop()
    {
        // NEW: Flash the warning object for 2 seconds before the attack
        if (warningObject != null)
        {
            float elapsed = 0f;
            bool visible = false;

            while (elapsed < warningDuration)
            {
                visible = !visible;
                warningObject.SetActive(visible);

                yield return new WaitForSeconds(flashInterval);
                elapsed += flashInterval;
            }

            warningObject.SetActive(false);
        }

        Vector3 center = position1.position;
        List<Vector3> targets = new List<Vector3>();

        // Spawn projectiles in a circle.
        for (int i = 0; i < projectileCount; i++)
        {
            float angle = i * 360f / projectileCount;
            float radians = angle * Mathf.Deg2Rad;

            Vector3 direction = new Vector3(
                Mathf.Cos(radians),
                Mathf.Sin(radians),
                0f
            );

            GameObject clone = Instantiate(
                projectilePrefab,
                center,
                Quaternion.identity
            );

            projectiles.Add(clone.transform);
            targets.Add(center + direction * blastDistance);
        }

        // Repeat outward and inward forever.
        while (true)
        {
            yield return MoveProjectiles(targets);

            yield return new WaitForSeconds(waitAtEdge);

            List<Vector3> centers = new List<Vector3>();

            for (int i = 0; i < projectiles.Count; i++)
                centers.Add(center);

            yield return MoveProjectiles(centers);

            yield return new WaitForSeconds(waitAtEdge);

            center = position1.position;

            targets.Clear();

            for (int i = 0; i < projectileCount; i++)
            {
                float angle = i * 360f / projectileCount;
                float radians = angle * Mathf.Deg2Rad;

                Vector3 direction = new Vector3(
                    Mathf.Cos(radians),
                    Mathf.Sin(radians),
                    0f
                );

                targets.Add(center + direction * blastDistance);
            }
        }
    }

    private IEnumerator MoveProjectiles(List<Vector3> targets)
    {
        bool moving = true;

        while (moving)
        {
            moving = false;

            for (int i = 0; i < projectiles.Count; i++)
            {
                if (projectiles[i] == null)
                    continue;

                projectiles[i].position = Vector3.MoveTowards(
                    projectiles[i].position,
                    targets[i],
                    moveSpeed * Time.deltaTime
                );

                if (Vector3.Distance(
                    projectiles[i].position,
                    targets[i]
                ) > 0.02f)
                {
                    moving = true;
                }
            }

            yield return null;
        }
    }
}