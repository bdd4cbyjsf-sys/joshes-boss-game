using UnityEngine;
using UnityEngine.UI;

[RequireComponent(typeof(Button))]
public class PlaySoundOnClick : MonoBehaviour
{
    [Header("Audio Settings")]
    public AudioClip clickSound;
    public AudioSource audioSource;

    [Header("Random Pitch Settings")]
    public bool useRandomPitch = false;
    [Range(0.1f, 3f)] public float minPitch = 0.7f;
    [Range(0.1f, 3f)] public float maxPitch = 1.6f;

    private void Awake()
    {
        Button button = GetComponent<Button>();
        button.onClick.AddListener(PlayClickSound);

        if (audioSource == null)
        {
            audioSource = GetComponent<AudioSource>();
        }
    }

    void PlayClickSound()
    {
        if (audioSource != null && clickSound != null)
        {
            if (useRandomPitch)
            {
                audioSource.pitch = Random.Range(minPitch, maxPitch);
            }
            else
            {
                audioSource.pitch = 1f; // reset to default
            }

            audioSource.PlayOneShot(clickSound);
        }
        else
        {
            Debug.LogWarning("Missing AudioSource or ClickSound on " + gameObject.name);
        }
    }
}
