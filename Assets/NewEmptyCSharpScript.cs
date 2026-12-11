
using UnityEngine;

[RequireComponent(typeof(AudioSource))]
public class UIImageAudioOnEnable : MonoBehaviour
{
    [Header("Audio Settings")]
    public AudioClip audioClip;
    [Range(0f, 1f)]
    public float volume = 1f;

    private AudioSource audioSource;

    private void Awake()
    {
        audioSource = GetComponent<AudioSource>();
        audioSource.playOnAwake = false;
    }

    private void OnEnable()
    {
        if (audioSource == null)
            audioSource = GetComponent<AudioSource>();

        if (audioClip != null)
        {
            audioSource.PlayOneShot(audioClip, volume);
        }
        else
        {
            Debug.LogWarning("No audio clip assigned!", this);
        }
    }
}
