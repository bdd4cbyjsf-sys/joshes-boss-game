
using UnityEngine;
using UnityEngine.SceneManagement;
using System.Collections;

public class SceneAudioTrigger : MonoBehaviour
{
    [Header("Scene Settings")]
    public string targetSceneName;

    [Header("Audio Detection")]
    public AudioClip targetAudio;
    public string audioSource1ObjectName = "AudioSource1";

    [Header("Audio To Play")]
    public AudioSource audioSource2;

    private AudioSource audioSource1;
    private bool hasPlayed = false;

    private void Start()
    {
        StartCoroutine(FindAudioSource1());
    }

    private IEnumerator FindAudioSource1()
    {
        // Wait until AudioSource 1 appears
        while (audioSource1 == null)
        {
            GameObject obj = GameObject.Find(audioSource1ObjectName);

            if (obj != null)
                audioSource1 = obj.GetComponent<AudioSource>();

            yield return null;
        }
    }

    private void Update()
    {
        if (hasPlayed)
            return;

        if (SceneManager.GetActiveScene().name != targetSceneName)
            return;

        // Check whether AudioSource 1 is playing the target clip
        if (audioSource1 != null &&
            audioSource1.isPlaying &&
            audioSource1.clip == targetAudio)
        {
            audioSource2.Play();
            hasPlayed = true;
        }
    }

    private void OnEnable()
    {
        SceneManager.sceneLoaded += OnSceneLoaded;
    }

    private void OnDisable()
    {
        SceneManager.sceneLoaded -= OnSceneLoaded;
    }

    private void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        hasPlayed = false;
        audioSource1 = null;
    }
}
