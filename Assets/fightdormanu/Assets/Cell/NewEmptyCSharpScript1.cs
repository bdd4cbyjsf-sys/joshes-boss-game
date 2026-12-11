
using UnityEngine;
using System.Collections;

public class MeteorPrison : MonoBehaviour
{
    [Header("Prefab")]
    public GameObject meteorPrefab;

    [Header("Spawn Positions")]
    public Transform topLeft;
    public Transform topMiddle;
    public Transform topRight;

    [Header("Attack Settings")]
    public int meteorCount = 15;
    public float meteorSpeed = 10f;
    public float spawnDelay = 0.3f;
    public float horizontalSpread = 1.5f;
    public float lifetime = 8f;

    [Header("Rotation")]
    public float rotationOffset = 0f;

    public void Attack()
    {
        StopAllCoroutines();
        StartCoroutine(SpawnMeteors());
    }

    IEnumerator SpawnMeteors()
    {
        if (meteorPrefab == null)
        {
            Debug.LogWarning("Meteor Prefab is missing!");
            yield break;
        }

        Transform[] spawnPoints =
        {
            topLeft,
            topMiddle,
            topRight
        };

        for (int i = 0; i < meteorCount; i++)
        {
            Transform selected = spawnPoints[
                Random.Range(0, spawnPoints.Length)];

            if (selected == null)
                continue;

            Vector3 spawnPosition = selected.position;

            spawnPosition.x += Random.Range(
                -horizontalSpread,
                horizontalSpread
            );

            GameObject meteor = Instantiate(
                meteorPrefab,
                spawnPosition,
                Quaternion.identity
            );

            // Randomise the meteor's falling direction
            Vector2 direction = new Vector2(
                Random.Range(-0.35f, 0.35f),
                -1f
            ).normalized;

            StartCoroutine(FallMeteor(meteor, direction));

            yield return new WaitForSeconds(spawnDelay);
        }
    }

    IEnumerator FallMeteor(GameObject meteor, Vector2 direction)
    {
        float timer = 0f;

        while (meteor != null && timer < lifetime)
        {
            // Move meteor
            meteor.transform.position +=
                (Vector3)(direction * meteorSpeed * Time.deltaTime);

            // Rotate meteor to face its movement direction
            float angle = Mathf.Atan2(
                direction.y,
                direction.x
            ) * Mathf.Rad2Deg;

            meteor.transform.rotation = Quaternion.Euler(
                0f,
                0f,
                angle + rotationOffset
            );

            timer += Time.deltaTime;

            yield return null;
        }

        if (meteor != null)
            Destroy(meteor);
    }
}
