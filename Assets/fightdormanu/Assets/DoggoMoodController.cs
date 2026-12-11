
using System.Collections;
using UnityEngine;

public class DoggoMoodController : MonoBehaviour
{
    public enum Mood
    {
        Idle,
        WalkLeft,
        WalkRight,
        RainHell,
        PointyShooter,
        QuickPointyShooter2
    }

    [Header("Doggo")]
    [SerializeField] private SpriteRenderer doggoRenderer;

    [Header("Idle Sprites")]
    [SerializeField] private Sprite idleSprite;
    [SerializeField] private Sprite idle2Sprite;

    [Header("Walk Sprites - 2 Frames Each")]
    [SerializeField] private Sprite[] walkLeftFrames = new Sprite[2];
    [SerializeField] private Sprite[] walkRightFrames = new Sprite[2];

    [Header("Rain Hell Sprites - 2 Frames")]
    [SerializeField] private Sprite[] rainHellFrames = new Sprite[2];

    [Header("Pointy Shooter Sprites - 2 Frames")]
    [SerializeField] private Sprite[] pointyShooterFrames = new Sprite[2];

    [Header("Quick Pointy Shooter 2 Sprites - 2 Frames")]
    [SerializeField] private Sprite[] quickPointyFrames = new Sprite[2];

    [Header("Movement Positions")]
    [SerializeField] private Transform positionLeft;
    [SerializeField] private Transform positionMiddle;
    [SerializeField] private Transform positionRight;

    [Header("Movement Settings")]
    [Min(0.01f)]
    [SerializeField] private float movementDuration = 2f;

    [Header("Mood Timing")]
    [Min(0.01f)]
    [SerializeField] private float moodDuration = 8f;

    [Min(0f)]
    [SerializeField] private float idleBeforeDialogue = 2f;

    [Min(0.01f)]
    [SerializeField] private float frameDuration = 0.25f;

    [Header("Idle Audio")]
    [SerializeField] private AudioSource audioSource;
    [SerializeField] private AudioClip[] idleAudioClips;

    [Header("Dialogue Audio - All 3 Play Together")]
    [SerializeField] private AudioSource dialogueSource1;
    [SerializeField] private AudioSource dialogueSource2;
    [SerializeField] private AudioSource dialogueSource3;

    [SerializeField] private AudioClip[] dialogueClips;

    [Header("Rain Hell Effect Objects")]
    [SerializeField] private GameObject[] rainHellObjects;

    [Header("Pointy Shooter Effect Objects")]
    [SerializeField] private GameObject[] pointyShooterObjects;

    [Header("Quick Pointy Shooter Effect Objects")]
    [SerializeField] private GameObject[] quickPointyObjects;

    private Transform currentPosition;
    private Transform previousPosition;

    private Coroutine animationCoroutine;
    private Coroutine idleAudioCoroutine;

    private void Start()
    {
        if (doggoRenderer == null)
            doggoRenderer = GetComponent<SpriteRenderer>();

        DisableAllEffects();

        if (positionLeft != null)
        {
            currentPosition = positionLeft;
            transform.position = positionLeft.position;
        }

        if (idleSprite != null && doggoRenderer != null)
            doggoRenderer.sprite = idleSprite;

        StartCoroutine(MoodLoop());
    }

    private IEnumerator MoodLoop()
    {
        while (true)
        {
            Mood selectedMood = (Mood)Random.Range(0, 6);

            yield return StartCoroutine(PlayMood(selectedMood));

            // Clean up the previous mood.
            DisableAllEffects();
            StopAnimation();
            StopIdleAudio();

            StopDialogueAudio();

            if (idleSprite != null && doggoRenderer != null)
                doggoRenderer.sprite = idleSprite;

            // Idle for 2 seconds before dialogue.
            yield return new WaitForSeconds(idleBeforeDialogue);

            // Play one random dialogue through all 3 sources.
            yield return StartCoroutine(PlayDialogue());
        }
    }

    private IEnumerator PlayMood(Mood mood)
    {
        DisableAllEffects();
        StopAnimation();
        StopIdleAudio();
        StopDialogueAudio();

        if (audioSource != null)
            audioSource.Stop();

        float elapsed = 0f;

        switch (mood)
        {
            case Mood.Idle:
                if (idleSprite != null && doggoRenderer != null)
                    doggoRenderer.sprite = idleSprite;

                if (audioSource != null &&
                    idleAudioClips != null &&
                    idleAudioClips.Length > 0)
                {
                    AudioClip clip = GetRandomClip(idleAudioClips);

                    if (clip != null)
                    {
                        audioSource.clip = clip;
                        audioSource.loop = false;
                        audioSource.Play();

                        idleAudioCoroutine =
                            StartCoroutine(AnimateIdleWhileAudioPlays());
                    }
                }
                break;

            case Mood.WalkLeft:
            case Mood.WalkRight:
            {
                Transform destination = GetNextPosition();

                if (destination != null)
                {
                    Sprite[] frames =
                        destination.position.x < transform.position.x
                        ? walkLeftFrames
                        : walkRightFrames;

                    animationCoroutine =
                        StartCoroutine(AnimateSprites(frames));

                    // Walk to the selected destination.
                    yield return StartCoroutine(
                        MoveTo(destination.position)
                    );

                    previousPosition = currentPosition;
                    currentPosition = destination;
                }
                break;
            }

            case Mood.RainHell:
                SetObjectsActive(rainHellObjects, true);

                animationCoroutine =
                    StartCoroutine(AnimateSprites(rainHellFrames));
                break;

            case Mood.PointyShooter:
                SetObjectsActive(pointyShooterObjects, true);

                animationCoroutine =
                    StartCoroutine(AnimateSprites(pointyShooterFrames));
                break;

            case Mood.QuickPointyShooter2:
                SetObjectsActive(quickPointyObjects, true);

                animationCoroutine =
                    StartCoroutine(AnimateSprites(quickPointyFrames));
                break;
        }

        // Mood duration includes any movement time.
        while (elapsed < moodDuration)
        {
            elapsed += Time.deltaTime;
            yield return null;
        }

        StopAnimation();
        StopIdleAudio();

        if (audioSource != null)
            audioSource.Stop();

        DisableAllEffects();

        if (idleSprite != null && doggoRenderer != null)
            doggoRenderer.sprite = idleSprite;
    }

    private Transform GetNextPosition()
    {
        Transform[] positions =
        {
            positionLeft,
            positionMiddle,
            positionRight
        };

        Transform[] candidates = new Transform[3];
        int count = 0;

        // Exclude the current position.
        foreach (Transform pos in positions)
        {
            if (pos == null || pos == currentPosition)
                continue;

            candidates[count] = pos;
            count++;
        }

        if (count == 0)
            return currentPosition;

        // Avoid immediately returning to the previous position
        // if another destination is available.
        int availableCount = 0;

        for (int i = 0; i < count; i++)
        {
            if (candidates[i] != previousPosition)
                availableCount++;
        }

        if (availableCount > 0)
        {
            Transform[] filtered = new Transform[availableCount];
            int index = 0;

            for (int i = 0; i < count; i++)
            {
                if (candidates[i] != previousPosition)
                {
                    filtered[index] = candidates[i];
                    index++;
                }
            }

            return filtered[Random.Range(0, filtered.Length)];
        }

        return candidates[Random.Range(0, count)];
    }

    private IEnumerator AnimateSprites(Sprite[] frames)
    {
        if (frames == null || frames.Length == 0)
            yield break;

        int index = 0;

        while (true)
        {
            if (frames[index] != null && doggoRenderer != null)
                doggoRenderer.sprite = frames[index];

            index = (index + 1) % frames.Length;

            yield return new WaitForSeconds(frameDuration);
        }
    }

    private IEnumerator AnimateIdleWhileAudioPlays()
    {
        bool showSecond = false;

        while (audioSource != null && audioSource.isPlaying)
        {
            showSecond = !showSecond;

            if (doggoRenderer != null)
            {
                doggoRenderer.sprite =
                    showSecond && idle2Sprite != null
                    ? idle2Sprite
                    : idleSprite;
            }

            yield return new WaitForSeconds(frameDuration);
        }

        if (idleSprite != null && doggoRenderer != null)
            doggoRenderer.sprite = idleSprite;

        idleAudioCoroutine = null;
    }

    private IEnumerator PlayDialogue()
    {
        if (dialogueClips == null || dialogueClips.Length == 0)
            yield break;

        AudioClip clip = GetRandomClip(dialogueClips);

        if (clip == null)
            yield break;

        AudioSource[] sources =
        {
            dialogueSource1,
            dialogueSource2,
            dialogueSource3
        };

        // Start all sources on the exact same clip.
        foreach (AudioSource source in sources)
        {
            if (source == null)
                continue;

            source.Stop();
            source.clip = clip;
            source.loop = false;
            source.time = 0f;
            source.Play();
        }

        bool showSecond = false;

        // Animate the idle sprites until all dialogue sources finish.
        while (AnyDialogueSourcePlaying(sources))
        {
            showSecond = !showSecond;

            if (doggoRenderer != null)
            {
                doggoRenderer.sprite =
                    showSecond && idle2Sprite != null
                    ? idle2Sprite
                    : idleSprite;
            }

            yield return new WaitForSeconds(frameDuration);
        }

        if (idleSprite != null && doggoRenderer != null)
            doggoRenderer.sprite = idleSprite;
    }

    private bool AnyDialogueSourcePlaying(AudioSource[] sources)
    {
        foreach (AudioSource source in sources)
        {
            if (source != null && source.isPlaying)
                return true;
        }

        return false;
    }

    private void StopDialogueAudio()
    {
        if (dialogueSource1 != null)
            dialogueSource1.Stop();

        if (dialogueSource2 != null)
            dialogueSource2.Stop();

        if (dialogueSource3 != null)
            dialogueSource3.Stop();
    }

    private IEnumerator MoveTo(Vector3 targetPosition)
    {
        Vector3 startPosition = transform.position;
        float duration = Mathf.Max(0.01f, movementDuration);
        float elapsed = 0f;

        while (elapsed < duration)
        {
            elapsed += Time.deltaTime;

            float progress = Mathf.Clamp01(elapsed / duration);

            transform.position = Vector3.Lerp(
                startPosition,
                targetPosition,
                progress
            );

            yield return null;
        }

        transform.position = targetPosition;
    }

    private AudioClip GetRandomClip(AudioClip[] clips)
    {
        if (clips == null || clips.Length == 0)
            return null;

        int validCount = 0;

        foreach (AudioClip clip in clips)
        {
            if (clip != null)
                validCount++;
        }

        if (validCount == 0)
            return null;

        int choice = Random.Range(0, validCount);

        foreach (AudioClip clip in clips)
        {
            if (clip == null)
                continue;

            if (choice == 0)
                return clip;

            choice--;
        }

        return null;
    }

    private void SetObjectsActive(GameObject[] objects, bool active)
    {
        if (objects == null)
            return;

        foreach (GameObject obj in objects)
        {
            if (obj != null)
                obj.SetActive(active);
        }
    }

    private void DisableAllEffects()
    {
        SetObjectsActive(rainHellObjects, false);
        SetObjectsActive(pointyShooterObjects, false);
        SetObjectsActive(quickPointyObjects, false);
    }

    private void StopAnimation()
    {
        if (animationCoroutine != null)
        {
            StopCoroutine(animationCoroutine);
            animationCoroutine = null;
        }
    }

    private void StopIdleAudio()
    {
        if (idleAudioCoroutine != null)
        {
            StopCoroutine(idleAudioCoroutine);
            idleAudioCoroutine = null;
        }
    }
}
