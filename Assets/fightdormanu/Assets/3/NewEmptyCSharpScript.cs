
using UnityEngine;
using System.Collections;
using System.Collections.Generic;

public class FireWarningSystem : MonoBehaviour
{
    [System.Serializable]
    public class FireGroup
    {
        public GameObject warningObject;
        public GameObject fireObject;
    }

    [Header("Trigger")]
    public GameObject fireObject1;
    public float triggerDuration = 1.9f;

    [Header("Fire Groups (5 total)")]
    public FireGroup[] fireGroups = new FireGroup[5];

    [Header("Settings")]
    public int randomFireCount = 3;
    public float warningDuration = 1.5f;
    public float flashSpeed = 0.35f;
    public float fireDuration = 5f;
    public float fadeDuration = 1f;

    private bool hasStarted = false;

    private GameObject currentWarning;
    private GameObject currentFire;

    private bool warningAllowed = false;
    private bool fireAllowed = false;

    void OnEnable()
    {
        hasStarted = false;
        currentWarning = null;
        currentFire = null;

        DisableAllFireObjects();

        StartCoroutine(MainSequence());
    }

    void Update()
    {
        // Keep all objects disabled unless they are currently allowed
        foreach (FireGroup group in fireGroups)
        {
            if (group == null) continue;

            if (group.warningObject != null &&
                group.warningObject != currentWarning)
            {
                group.warningObject.SetActive(false);
            }

            if (group.fireObject != null &&
                group.fireObject != currentFire)
            {
                group.fireObject.SetActive(false);
            }

            // Disable current objects if they are not in their active phase
            if (group.warningObject == currentWarning &&
                !warningAllowed)
            {
                group.warningObject.SetActive(false);
            }

            if (group.fireObject == currentFire &&
                !fireAllowed)
            {
                group.fireObject.SetActive(false);
            }
        }
    }

    void Start()
    {
        DisableAllFireObjects();
    }

    void DisableAllFireObjects()
    {
        foreach (FireGroup group in fireGroups)
        {
            if (group == null) continue;

            if (group.warningObject != null)
                group.warningObject.SetActive(false);

            if (group.fireObject != null)
                group.fireObject.SetActive(false);
        }

        currentWarning = null;
        currentFire = null;
        warningAllowed = false;
        fireAllowed = false;
    }

    IEnumerator MainSequence()
    {
        // Ensure all fire objects start disabled
        DisableAllFireObjects();

        // Enable trigger for 1.9 seconds
        if (fireObject1 != null)
        {
            fireObject1.SetActive(true);

            yield return new WaitForSeconds(triggerDuration);

            fireObject1.SetActive(false);
        }

        if (!hasStarted)
        {
            hasStarted = true;
            yield return StartCoroutine(StartFireSequence());
        }
    }

    IEnumerator StartFireSequence()
    {
        List<FireGroup> availableGroups =
            new List<FireGroup>();

        foreach (FireGroup group in fireGroups)
        {
            if (group != null)
                availableGroups.Add(group);
        }

        // Randomly select 3 different groups
        for (int i = 0; i < randomFireCount &&
             availableGroups.Count > 0; i++)
        {
            int randomIndex = Random.Range(
                0, availableGroups.Count);

            FireGroup selected = availableGroups[randomIndex];
            availableGroups.RemoveAt(randomIndex);

            yield return StartCoroutine(ActivateFire(selected));
        }
    }

    IEnumerator ActivateFire(FireGroup group)
    {
        if (group.warningObject == null ||
            group.fireObject == null)
            yield break;

        // Ensure all other objects are disabled
        DisableAllFireObjects();

        // Set current warning
        currentWarning = group.warningObject;
        currentFire = group.fireObject;

        // WARNING PHASE
        warningAllowed = true;
        fireAllowed = false;

        float timer = 0f;
        bool warningVisible = true;

        while (timer < warningDuration)
        {
            group.warningObject.SetActive(warningVisible);

            float waitTime = Mathf.Min(
                flashSpeed, warningDuration - timer);

            yield return new WaitForSeconds(waitTime);

            warningVisible = !warningVisible;
            timer += waitTime;
        }

        // Disable warning
        warningAllowed = false;
        group.warningObject.SetActive(false);

        // FIRE PHASE
        fireAllowed = true;
        group.fireObject.SetActive(true);

        yield return new WaitForSeconds(fireDuration);

        // FADE PHASE
        Renderer[] renderers =
            group.fireObject.GetComponentsInChildren<Renderer>();

        List<Material> materials = new List<Material>();
        List<Color> originalColors = new List<Color>();

        foreach (Renderer renderer in renderers)
        {
            foreach (Material material in renderer.materials)
            {
                materials.Add(material);

                if (material.HasProperty("_BaseColor"))
                    originalColors.Add(material.GetColor("_BaseColor"));
                else
                    originalColors.Add(material.color);
            }
        }

        float fadeTimer = 0f;

        while (fadeTimer < fadeDuration)
        {
            fadeTimer += Time.deltaTime;

            float alpha = Mathf.Lerp(
                1f, 0f, fadeTimer / fadeDuration);

            for (int i = 0; i < materials.Count; i++)
            {
                Color fadedColor = originalColors[i];
                fadedColor.a *= alpha;

                if (materials[i].HasProperty("_BaseColor"))
                    materials[i].SetColor("_BaseColor", fadedColor);
                else
                    materials[i].color = fadedColor;
            }

            yield return null;
        }

        // Disable fire after fading
        fireAllowed = false;
        group.fireObject.SetActive(false);

        currentWarning = null;
        currentFire = null;
    }

    void OnDisable()
    {
        StopAllCoroutines();

        DisableAllFireObjects();

        if (fireObject1 != null)
            fireObject1.SetActive(false);
    }
}
