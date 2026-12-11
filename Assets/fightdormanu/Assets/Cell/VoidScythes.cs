
using UnityEngine;
using System.Collections;

public class VoidScythes : MonoBehaviour
{
    [Header("References")]
    public GameObject scythePrefab;
    public Transform player;

    [Header("Orbit Settings")]
    public int scytheCount = 8;
    public float orbitRadius = 1.8f;
    public float orbitSpeed = 45f;
    public float lifetime = 10f;
    public float spawnDelay = 0.1f;

    [Header("Loop Settings")]
    public float attackInterval = 15f;
    public float initialDelay = 2f;

    private bool isAttacking;

    private void Start()
    {
        Debug.Log("VOID SCYTHES STARTED!");

        StartCoroutine(AttackLoop());
    }

    IEnumerator AttackLoop()
    {
        // Wait before the first attack
        yield return new WaitForSeconds(initialDelay);

        while (true)
        {
            Attack();

            // Wait 15 seconds before attacking again
            yield return new WaitForSeconds(attackInterval);
        }
    }

    public void Attack()
    {
        if (scythePrefab == null || player == null)
        {
            Debug.LogError("Void Scythes: Missing references!");
            return;
        }

        if (isAttacking)
            return;

        StartCoroutine(SpawnOrbit());
    }

    IEnumerator SpawnOrbit()
    {
        isAttacking = true;

        // Lock orbit centre to the player's current position
        Vector2 lockedPosition = player.position;

        for (int i = 0; i < scytheCount; i++)
        {
            float angle = (360f / scytheCount) * i;

            float radians = angle * Mathf.Deg2Rad;

            Vector2 offset = new Vector2(
                Mathf.Cos(radians),
                Mathf.Sin(radians)
            ) * orbitRadius;

            Vector2 spawnPosition = lockedPosition + offset;

            GameObject scythe = Instantiate(
                scythePrefab,
                spawnPosition,
                Quaternion.identity
            );

            VoidScytheOrbit orbit =
                scythe.GetComponent<VoidScytheOrbit>();

            if (orbit == null)
                orbit = scythe.AddComponent<VoidScytheOrbit>();

            orbit.Initialise(
                null,
                angle,
                orbitRadius,
                orbitSpeed
            );

            orbit.SetOrbitCentre(lockedPosition);

            Destroy(scythe, lifetime);

            yield return new WaitForSeconds(spawnDelay);
        }

        isAttacking = false;
    }
}
