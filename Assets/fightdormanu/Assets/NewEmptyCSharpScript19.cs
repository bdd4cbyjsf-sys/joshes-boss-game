using UnityEngine;

[ExecuteAlways]
public class RandomSongStart : MonoBehaviour
{
    public AudioSource audioSource;

    private bool wasEnabled;

    void Update()
    {
        if (audioSource == null)
            return;

        if (audioSource.enabled && !wasEnabled)
        {
            if (audioSource.clip != null)
            {
                audioSource.time = Random.Range(
                    0f,
                    audioSource.clip.length
                );

                #if UNITY_EDITOR
                if (Application.isPlaying)
                #endif
                {
                    audioSource.Play();
                }
            }
        }

        wasEnabled = audioSource.enabled;
    }
}