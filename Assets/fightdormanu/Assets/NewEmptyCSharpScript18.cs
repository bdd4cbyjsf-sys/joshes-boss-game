using UnityEngine;

public class CanvasAudioController : MonoBehaviour
{
    public Canvas canvas;
    public AudioSource audioSource;

    void Update()
    {
        if (canvas == null || audioSource == null)
            return;

        audioSource.enabled = canvas.enabled;
    }
}