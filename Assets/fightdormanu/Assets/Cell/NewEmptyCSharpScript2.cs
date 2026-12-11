
using UnityEngine;
using System.Collections;

public class Shatterstorm : MonoBehaviour
{
    [Header("Prefabs")]
    public GameObject mainCrystalPrefab;
    public GameObject shardPrefab;
    public Transform player;

    [Header("Main Projectile")]
    public float mainSpeed = 8f;
    public float splitDistance = 5f;

    [Header("Shard Settings")]
    public int shardCount = 12;
    public float shardSpeed = 8f;
    public float shardLifetime = 5f;

    // Automatically attack when enabled
    private void OnEnable()
    {
        Attack();
    }

    public void Attack()
    {
        if (mainCrystalPrefab == null || player == null)
        {
            Debug.LogWarning("Shatterstorm: Missing prefab or player!");
            return;
        }

        GameObject crystal = Instantiate(
            mainCrystalPrefab,
            transform.position,
            Quaternion.identity
        );

        StartCoroutine(MoveCrystal(crystal));
    }

    IEnumerator MoveCrystal(GameObject crystal)
    {
        Vector2 direction =
            ((Vector2)player.position -
            (Vector2)crystal.transform.position).normalized;

        float distanceTravelled = 0f;

        while (crystal != null &&
               distanceTravelled < splitDistance)
        {
            float movement = Mathf.Min(
                mainSpeed * Time.deltaTime,
                splitDistance - distanceTravelled
            );

            crystal.transform.position +=
                (Vector3)(direction * movement);

            crystal.transform.up = direction;

            distanceTravelled += movement;

            yield return null;
        }

        if (crystal == null)
            yield break;

        Vector3 splitPosition = crystal.transform.position;

        Destroy(crystal);

        SpawnShards(splitPosition);
    }

    void SpawnShards(Vector3 position)
    {
        if (shardPrefab == null || shardCount <= 0)
            return;

        for (int i = 0; i < shardCount; i++)
        {
            float angle = i * (360f / shardCount);

            Vector2 direction = new Vector2(
                Mathf.Cos(angle * Mathf.Deg2Rad),
                Mathf.Sin(angle * Mathf.Deg2Rad)
            );

            GameObject shard = Instantiate(
                shardPrefab,
                position,
                Quaternion.identity
            );

            StartCoroutine(MoveShard(shard, direction));
        }
    }

    IEnumerator MoveShard(GameObject shard, Vector2 direction)
    {
        float timer = 0f;

        while (shard != null && timer < shardLifetime)
        {
            shard.transform.position +=
                (Vector3)(direction * shardSpeed * Time.deltaTime);

            shard.transform.up = direction;

            timer += Time.deltaTime;

            yield return null;
        }

        if (shard != null)
            Destroy(shard);
    }
}
