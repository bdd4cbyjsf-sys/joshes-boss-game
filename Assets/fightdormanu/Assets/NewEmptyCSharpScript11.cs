
using UnityEngine;
using System.Collections;
using System.Collections.Generic;

public class SoundFlash2D : MonoBehaviour
{
    public GameObject object1;

    [Header("AudioSources to Ignore")]
    public List<AudioSource> excludedAudioSources = new List<AudioSource>();

    public float flashInterval = 0.05f;
    public float flashDuration = 5f;

    private Coroutine flashCoroutine;

    void Update()
    {
        AudioSource[] sources =
            FindObjectsByType<AudioSource>(FindObjectsSortMode.None);

        bool allowedSoundPlaying = false;

        foreach (AudioSource source in sources)
        {
            if (source == null)
                continue;

            // Ignore any AudioSource in the Inspector list
            if (excludedAudioSources.Contains(source))
                continue;

            if (source.isPlaying)
            {
                allowedSoundPlaying = true;
                break;
            }
        }

        // Flash when any non-excluded sound is playing
        if (allowedSoundPlaying && flashCoroutine == null)
        {
            flashCoroutine = StartCoroutine(FlashObject());
        }
    }

    IEnumerator FlashObject()
    {
        float timer = 0f;

        while (timer < flashDuration)
        {
            if (object1 != null)
                object1.SetActive(!object1.activeSelf);

            yield return new WaitForSeconds(flashInterval);
            timer += flashInterval;
        }

        if (object1 != null)
            object1.SetActive(false);

        flashCoroutine = null;
    }
}
