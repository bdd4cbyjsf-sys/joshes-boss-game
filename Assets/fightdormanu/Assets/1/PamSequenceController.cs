using System.Collections;
using UnityEngine;
using TMPro;

public class PamSequenceController : MonoBehaviour
{
    [Header("Pam Move")]
    public Transform pamObject;
    public Transform point1;
    public Transform point2;
    public float pamMoveDuration = 1f;

    [Header("Text (UI TMP)")]
    public TMP_Text text1;
    public float text1Duration = 5f;
    public TMP_Text text2;
    public float text2Duration = 4f;

    [Header("Explosion")]
    public GameObject explosionEffect;
    public float explosionDuration = 4f;
    public float explosionScaleMultiplier = 3f;

    [Header("Sound")]
    public AudioSource audioSource;
    public AudioClip soundClip;

    [Header("Pam Gold")]
    public Color pamGoldColor = new Color(1f, 0.84f, 0f, 1f);
    public float goldColorDelay = 0.4f;
    public float goldEffectScale = 1f;
    public float goldOrbitRadius = 1.5f;

    [Header("Pam Grow")]
    public float pamGrowMultiplier = 1.5f;
    public float pamGrowDuration = 0.5f;
    public float pamMoveUpOnGrow = 0.5f;

    [Header("Camera")]
    public Camera targetCamera;
    public float targetCameraSize = 32f;

    [Header("Fade")]
    public float preFadeDelay = 4f;
    public float fadeToBlackDuration = 2f;
    public float blackHoldDuration = 3f;
    public float unfadeDuration = 1f;

    [Header("Music")]
    public GameObject music1;
    public GameObject music2;
    public GameObject[] objectsEnabledWithMusic1 = new GameObject[5];
    public GameObject[] objectsDisabledWithMusic1 = new GameObject[5];

    [Header("Remove During Black")]
    public GameObject object1;
    public GameObject object2;

    [Header("Player")]
    public Transform playerObject;
    public float playerScaleDecreasePercent = 60f;

    [Header("Settings")]
    public bool playOnStart = true;
    public bool removeObjectsAtEnd = true;

    private Coroutine sequenceRoutine;
    private CanvasGroup fadePanel;
    private GameObject fadeCanvasObject;
    private readonly System.Collections.Generic.List<GameObject> createdGoldEffects = new System.Collections.Generic.List<GameObject>();
    private Texture2D softParticleTexture;

    private void Start()
    {
        if (playOnStart)
        {
            PlaySequence();
        }
    }

    public void PlaySequence()
    {
        if (sequenceRoutine != null)
        {
            StopCoroutine(sequenceRoutine);
        }

        sequenceRoutine = StartCoroutine(Sequence());
    }

    private IEnumerator Sequence()
    {
        PrepareInitialState();

        if (pamObject != null && point1 != null)
        {
            pamObject.position = point1.position;
        }

        yield return MoveTransform(pamObject, point1 != null ? point1.position : GetPosition(pamObject), point2 != null ? point2.position : GetPosition(pamObject), pamMoveDuration);

        yield return ShowTextForDuration(text1, text1Duration);
        yield return ShowTextForDuration(text2, text2Duration);

        yield return PlayExplosionOutward();

        PlaySound();

        PlayGoldBurst();

        if (goldColorDelay > 0f)
        {
            yield return new WaitForSeconds(goldColorDelay);
        }

        ApplyGoldToPam();
        StartGoldGlow();

        Camera cam = ResolveCamera();
        if (cam != null)
        {
            StartCoroutine(AnimateCameraSize(cam, cam.orthographicSize, targetCameraSize, pamGrowDuration));
        }

        yield return ScalePamAndParticles(pamGrowDuration);

        if (preFadeDelay > 0f)
        {
            yield return new WaitForSeconds(preFadeDelay);
        }

        CanvasGroup panel = GetOrCreateFadePanel();
        yield return FadePanel(panel, 0f, 1f, fadeToBlackDuration);

        ScalePlayerDuringBlack();

        RemoveObjectsDuringBlack();

        if (music1 != null)
        {
            music1.SetActive(true);
        }

        EnableObjectsWithMusic1();
        DisableObjectsWithMusic1();

        if (music2 != null)
        {
            music2.SetActive(false);
        }

        if (blackHoldDuration > 0f)
        {
            yield return new WaitForSeconds(blackHoldDuration);
        }

        yield return FadePanel(panel, 1f, 0f, unfadeDuration);

        if (removeObjectsAtEnd)
        {
            Cleanup();
        }

        sequenceRoutine = null;
    }

    private void EnableObjectsWithMusic1()
    {
        if (objectsEnabledWithMusic1 == null)
        {
            return;
        }

        for (int i = 0; i < objectsEnabledWithMusic1.Length; i++)
        {
            if (objectsEnabledWithMusic1[i] != null)
            {
                objectsEnabledWithMusic1[i].SetActive(true);
            }
        }
    }

    private void DisableObjectsWithMusic1()
    {
        if (objectsDisabledWithMusic1 == null)
        {
            return;
        }

        for (int i = 0; i < objectsDisabledWithMusic1.Length; i++)
        {
            if (objectsDisabledWithMusic1[i] != null)
            {
                objectsDisabledWithMusic1[i].SetActive(false);
            }
        }
    }

    private void RemoveObjectsDuringBlack()
    {
        if (pamObject != null)
        {
            Destroy(pamObject.gameObject);
            pamObject = null;
        }

        if (object1 != null)
        {
            Destroy(object1);
            object1 = null;
        }

        if (object2 != null)
        {
            Destroy(object2);
            object2 = null;
        }
    }

    private void ScalePlayerDuringBlack()
    {
        Transform target = ResolvePlayerTransform();
        if (target == null)
        {
            return;
        }

        float multiplier = 1f - (playerScaleDecreasePercent / 100f);
        if (multiplier < 0f)
        {
            multiplier = 0f;
        }

        target.localScale *= multiplier;
    }

    private Transform ResolvePlayerTransform()
    {
        if (playerObject != null)
        {
            return playerObject;
        }

        GameObject found = null;
        try
        {
            found = GameObject.FindGameObjectWithTag("Player");
        }
        catch
        {
            found = null;
        }

        if (found != null)
        {
            return found.transform;
        }

        found = GameObject.Find("Player");
        if (found != null)
        {
            return found.transform;
        }

        return null;
    }

    private Camera ResolveCamera()
    {
        if (targetCamera != null)
        {
            return targetCamera;
        }

        return Camera.main;
    }

    private IEnumerator AnimateCameraSize(Camera cam, float from, float to, float duration)
    {
        if (cam == null)
        {
            yield break;
        }

        if (duration <= 0f)
        {
            cam.orthographicSize = to;
            yield break;
        }

        float elapsed = 0f;
        while (elapsed < duration)
        {
            elapsed += Time.deltaTime;
            float t = Mathf.Clamp01(elapsed / duration);
            cam.orthographicSize = Mathf.Lerp(from, to, t);
            yield return null;
        }

        cam.orthographicSize = to;
    }

    private void PrepareInitialState()
    {
        SetTextActive(text1, false);
        SetTextActive(text2, false);

        if (explosionEffect != null)
        {
            explosionEffect.SetActive(false);
        }
    }

    private IEnumerator ShowTextForDuration(TMP_Text text, float duration)
    {
        if (text == null)
        {
            if (duration > 0f)
            {
                yield return new WaitForSeconds(duration);
            }

            yield break;
        }

        SetTextActive(text, true);

        if (duration > 0f)
        {
            yield return new WaitForSeconds(duration);
        }

        SetTextActive(text, false);
    }

    private IEnumerator PlayExplosionOutward()
    {
        if (explosionEffect == null)
        {
            if (explosionDuration > 0f)
            {
                yield return new WaitForSeconds(explosionDuration);
            }

            yield break;
        }

        Vector3 origin = pamObject != null ? pamObject.position : explosionEffect.transform.position;
        explosionEffect.transform.position = origin;
        explosionEffect.SetActive(true);

        Vector3 startScale = explosionEffect.transform.localScale;
        if (startScale == Vector3.zero)
        {
            startScale = Vector3.one * 0.01f;
        }

        Vector3 endScale = startScale * explosionScaleMultiplier;

        SpriteRenderer[] spriteRenderers = explosionEffect.GetComponentsInChildren<SpriteRenderer>(true);
        CanvasGroup[] canvasGroups = explosionEffect.GetComponentsInChildren<CanvasGroup>(true);

        float[] spriteStartAlphas = new float[spriteRenderers.Length];
        for (int i = 0; i < spriteRenderers.Length; i++)
        {
            spriteStartAlphas[i] = spriteRenderers[i].color.a;
        }

        float[] canvasGroupStartAlphas = new float[canvasGroups.Length];
        for (int i = 0; i < canvasGroups.Length; i++)
        {
            canvasGroupStartAlphas[i] = canvasGroups[i].alpha;
        }

        float elapsed = 0f;
        float duration = Mathf.Max(0.01f, explosionDuration);

        while (elapsed < duration)
        {
            elapsed += Time.deltaTime;
            float t = Mathf.Clamp01(elapsed / duration);
            explosionEffect.transform.localScale = Vector3.Lerp(startScale, endScale, t);

            float alphaMultiplier = 1f - t;
            for (int i = 0; i < spriteRenderers.Length; i++)
            {
                if (spriteRenderers[i] == null) continue;
                Color c = spriteRenderers[i].color;
                c.a = spriteStartAlphas[i] * alphaMultiplier;
                spriteRenderers[i].color = c;
            }

            for (int i = 0; i < canvasGroups.Length; i++)
            {
                if (canvasGroups[i] == null) continue;
                canvasGroups[i].alpha = canvasGroupStartAlphas[i] * alphaMultiplier;
            }

            yield return null;
        }

        explosionEffect.transform.localScale = endScale;

        for (int i = 0; i < spriteRenderers.Length; i++)
        {
            if (spriteRenderers[i] == null) continue;
            Color c = spriteRenderers[i].color;
            c.a = 0f;
            spriteRenderers[i].color = c;
        }

        for (int i = 0; i < canvasGroups.Length; i++)
        {
            if (canvasGroups[i] == null) continue;
            canvasGroups[i].alpha = 0f;
        }

        explosionEffect.SetActive(false);
    }

    private void PlaySound()
    {
        if (audioSource != null)
        {
            if (soundClip != null)
            {
                audioSource.PlayOneShot(soundClip);
            }
            else
            {
                audioSource.Play();
            }
        }
        else if (soundClip != null)
        {
            Vector3 pos = pamObject != null ? pamObject.position : transform.position;
            AudioSource.PlayClipAtPoint(soundClip, pos);
        }
    }

    private void PlayGoldBurst()
    {
        if (pamObject == null)
        {
            return;
        }

        float hitbox = GetPamHitboxSize() * Mathf.Max(0.0001f, goldEffectScale);
        ParticleSystem ps = CreateGoldParticleSystem("PamGoldBurst");
        if (ps == null)
        {
            return;
        }

        ParticleSystem.MainModule main = ps.main;
        main.loop = false;
        main.duration = 0.5f;
        main.startLifetime = new ParticleSystem.MinMaxCurve(0.5f, 1f);
        main.startSpeed = new ParticleSystem.MinMaxCurve(hitbox * 1.2f, hitbox * 2.2f);
        main.startSize = new ParticleSystem.MinMaxCurve(hitbox * 0.03f, hitbox * 0.07f);
        main.startColor = GoldGradient();
        main.maxParticles = 500;

        ParticleSystem.EmissionModule emission = ps.emission;
        emission.rateOverTime = 0f;
        emission.SetBursts(new ParticleSystem.Burst[] { new ParticleSystem.Burst(0f, (short)100) });

        ParticleSystem.ShapeModule shape = ps.shape;
        shape.shapeType = ParticleSystemShapeType.Circle;
        shape.radius = 120f;
        shape.radiusThickness = 1f;

        ParticleSystem.VelocityOverLifetimeModule velocity = ps.velocityOverLifetime;
        velocity.enabled = true;
        velocity.space = ParticleSystemSimulationSpace.World;
        velocity.orbitalZ = new ParticleSystem.MinMaxCurve(-70f, 70f);

        ParticleSystem.ColorOverLifetimeModule colorOverLifetime = ps.colorOverLifetime;
        colorOverLifetime.enabled = true;
        colorOverLifetime.color = FadeOutGradient();

        ParticleSystem.SizeOverLifetimeModule sizeOverLifetime = ps.sizeOverLifetime;
        sizeOverLifetime.enabled = true;
        AnimationCurve sizeCurve = new AnimationCurve();
        sizeCurve.AddKey(0f, 1f);
        sizeCurve.AddKey(1f, 0f);
        sizeOverLifetime.size = new ParticleSystem.MinMaxCurve(1f, sizeCurve);

        ps.Play();
        createdGoldEffects.Add(ps.gameObject);
    }

    private void StartGoldGlow()
    {
        if (pamObject == null)
        {
            return;
        }

        float hitbox = GetPamHitboxSize() * Mathf.Max(0.0001f, goldEffectScale);
        ParticleSystem ps = CreateGoldParticleSystem("PamGoldGlow");
        if (ps == null)
        {
            return;
        }

        ParticleSystem.MainModule main = ps.main;
        main.loop = true;
        main.duration = 1f;
        main.startLifetime = new ParticleSystem.MinMaxCurve(1.1f, 1.8f);
        main.startSpeed = new ParticleSystem.MinMaxCurve(0f, 0.2f);
        main.startSize = new ParticleSystem.MinMaxCurve(hitbox * 0.02f, hitbox * 0.05f);
        main.startColor = GoldGradient();
        main.maxParticles = 400;

        ParticleSystem.EmissionModule emission = ps.emission;
        emission.rateOverTime = 70f;

        ParticleSystem.ShapeModule shape = ps.shape;
        shape.shapeType = ParticleSystemShapeType.Circle;
        shape.radius = 120f;
        shape.radiusThickness = 0f;

        ParticleSystem.VelocityOverLifetimeModule velocity = ps.velocityOverLifetime;
        velocity.enabled = true;
        velocity.space = ParticleSystemSimulationSpace.World;
        velocity.orbitalZ = new ParticleSystem.MinMaxCurve(90f, 140f);

        ParticleSystem.ColorOverLifetimeModule colorOverLifetime = ps.colorOverLifetime;
        colorOverLifetime.enabled = true;
        colorOverLifetime.color = FadeInOutGradient();

        ParticleSystem.SizeOverLifetimeModule sizeOverLifetime = ps.sizeOverLifetime;
        sizeOverLifetime.enabled = true;
        AnimationCurve sizeCurve = new AnimationCurve();
        sizeCurve.AddKey(0f, 0f);
        sizeCurve.AddKey(0.25f, 1f);
        sizeCurve.AddKey(1f, 0f);
        sizeOverLifetime.size = new ParticleSystem.MinMaxCurve(1f, sizeCurve);

        ps.Play();
        createdGoldEffects.Add(ps.gameObject);
    }

    private ParticleSystem CreateGoldParticleSystem(string name)
    {
        if (pamObject == null)
        {
            return null;
        }

        GameObject go = new GameObject(name);
        go.transform.SetParent(pamObject, true);
        go.transform.localPosition = Vector3.zero;

        ParticleSystem ps = go.AddComponent<ParticleSystem>();
        ps.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);

        ParticleSystem.MainModule main = ps.main;
        main.simulationSpace = ParticleSystemSimulationSpace.World;
        main.scalingMode = ParticleSystemScalingMode.Local;
        main.playOnAwake = false;

        ParticleSystemRenderer renderer = go.GetComponent<ParticleSystemRenderer>();
        renderer.renderMode = ParticleSystemRenderMode.Billboard;
        renderer.sortingOrder = 100;

        Shader shader = Shader.Find("Particles/Standard Unlit");
        if (shader == null)
        {
            shader = Shader.Find("Sprites/Default");
        }

        if (shader != null)
        {
            Material material = new Material(shader);
            material.mainTexture = GetSoftParticleTexture();
            renderer.material = material;
        }

        return ps;
    }

    private ParticleSystem.MinMaxGradient GoldGradient()
    {
        return new ParticleSystem.MinMaxGradient(new Color(1f, 0.9f, 0.45f, 1f), new Color(1f, 0.78f, 0.15f, 1f));
    }

    private Gradient FadeOutGradient()
    {
        Gradient gradient = new Gradient();
        gradient.SetKeys(
            new GradientColorKey[] { new GradientColorKey(new Color(1f, 0.92f, 0.35f), 0f), new GradientColorKey(new Color(1f, 0.72f, 0f), 1f) },
            new GradientAlphaKey[] { new GradientAlphaKey(1f, 0f), new GradientAlphaKey(1f, 0.6f), new GradientAlphaKey(0f, 1f) }
        );
        return gradient;
    }

    private Gradient FadeInOutGradient()
    {
        Gradient gradient = new Gradient();
        gradient.SetKeys(
            new GradientColorKey[] { new GradientColorKey(new Color(1f, 0.95f, 0.55f), 0f), new GradientColorKey(new Color(1f, 0.78f, 0.1f), 1f) },
            new GradientAlphaKey[] { new GradientAlphaKey(0f, 0f), new GradientAlphaKey(1f, 0.25f), new GradientAlphaKey(1f, 0.7f), new GradientAlphaKey(0f, 1f) }
        );
        return gradient;
    }

    private Texture2D GetSoftParticleTexture()
    {
        if (softParticleTexture != null)
        {
            return softParticleTexture;
        }

        int size = 32;
        softParticleTexture = new Texture2D(size, size, TextureFormat.RGBA32, false);
        softParticleTexture.wrapMode = TextureWrapMode.Clamp;

        for (int y = 0; y < size; y++)
        {
            for (int x = 0; x < size; x++)
            {
                float dx = (x + 0.5f) / size - 0.5f;
                float dy = (y + 0.5f) / size - 0.5f;
                float dist = Mathf.Sqrt(dx * dx + dy * dy) * 2f;
                float alpha = Mathf.Clamp01(1f - dist);
                alpha *= alpha;
                softParticleTexture.SetPixel(x, y, new Color(1f, 1f, 1f, alpha));
            }
        }

        softParticleTexture.Apply();
        return softParticleTexture;
    }

    private float GetPamHitboxSize()
    {
        if (pamObject == null)
        {
            return 1f;
        }

        Vector3 size = Vector3.zero;

        Collider2D collider2D = pamObject.GetComponentInChildren<Collider2D>();
        if (collider2D != null)
        {
            size = collider2D.bounds.size;
        }
        else
        {
            Collider collider3D = pamObject.GetComponentInChildren<Collider>();
            if (collider3D != null)
            {
                size = collider3D.bounds.size;
            }
            else
            {
                SpriteRenderer spriteRenderer = pamObject.GetComponentInChildren<SpriteRenderer>();
                if (spriteRenderer != null)
                {
                    size = spriteRenderer.bounds.size;
                }
                else
                {
                    Renderer renderer = pamObject.GetComponentInChildren<Renderer>();
                    if (renderer != null)
                    {
                        size = renderer.bounds.size;
                    }
                }
            }
        }

        float maxSize = Mathf.Max(size.x, size.y, size.z);
        if (maxSize <= 0.0001f)
        {
            maxSize = 1f;
        }

        return maxSize;
    }

    private void ApplyGoldToPam()
    {
        if (pamObject == null)
        {
            return;
        }

        SpriteRenderer[] spriteRenderers = pamObject.GetComponentsInChildren<SpriteRenderer>(true);
        for (int i = 0; i < spriteRenderers.Length; i++)
        {
            Color c = pamGoldColor;
            c.a = spriteRenderers[i].color.a;
            spriteRenderers[i].color = c;
        }

        UnityEngine.UI.Graphic[] graphics = pamObject.GetComponentsInChildren<UnityEngine.UI.Graphic>(true);
        for (int i = 0; i < graphics.Length; i++)
        {
            Color c = pamGoldColor;
            c.a = graphics[i].color.a;
            graphics[i].color = c;
        }

        Renderer[] renderers = pamObject.GetComponentsInChildren<Renderer>(true);
        for (int i = 0; i < renderers.Length; i++)
        {
            if (renderers[i] is SpriteRenderer || renderers[i] is ParticleSystemRenderer)
            {
                continue;
            }

            Material material = renderers[i].material;
            if (material != null && material.HasProperty("_Color"))
            {
                Color c = pamGoldColor;
                c.a = material.color.a;
                material.color = c;
            }
        }
    }

    private CanvasGroup GetOrCreateFadePanel()
    {
        if (fadePanel != null)
        {
            return fadePanel;
        }

        GameObject canvasGo = new GameObject("PamSequenceFadeCanvas");
        Canvas canvas = canvasGo.AddComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        canvas.sortingOrder = 32767;
        canvasGo.AddComponent<UnityEngine.UI.CanvasScaler>();
        canvasGo.AddComponent<UnityEngine.UI.GraphicRaycaster>();

        GameObject panelGo = new GameObject("FadePanel");
        panelGo.transform.SetParent(canvasGo.transform, false);
        UnityEngine.UI.Image image = panelGo.AddComponent<UnityEngine.UI.Image>();
        image.color = Color.black;
        image.raycastTarget = false;

        RectTransform rect = panelGo.GetComponent<RectTransform>();
        rect.anchorMin = Vector2.zero;
        rect.anchorMax = Vector2.one;
        rect.offsetMin = Vector2.zero;
        rect.offsetMax = Vector2.zero;

        fadePanel = panelGo.AddComponent<CanvasGroup>();
        fadePanel.alpha = 0f;
        fadePanel.blocksRaycasts = false;
        fadePanel.interactable = false;

        fadeCanvasObject = canvasGo;
        return fadePanel;
    }

    private IEnumerator ScalePamAndParticles(float duration)
    {
        if (pamObject == null)
        {
            yield break;
        }

        Vector3 fromScale = pamObject.localScale;
        Vector3 toScale = fromScale * pamGrowMultiplier;
        Vector3 fromPos = pamObject.position;
        Vector3 toPos = fromPos + new Vector3(0f, pamMoveUpOnGrow, 0f);

        if (duration <= 0f)
        {
            pamObject.localScale = toScale;
            pamObject.position = toPos;
            yield break;
        }

        float elapsed = 0f;
        while (elapsed < duration)
        {
            elapsed += Time.deltaTime;
            float t = Mathf.Clamp01(elapsed / duration);
            pamObject.localScale = Vector3.Lerp(fromScale, toScale, t);
            pamObject.position = Vector3.Lerp(fromPos, toPos, t);
            yield return null;
        }

        pamObject.localScale = toScale;
        pamObject.position = toPos;
    }

    private IEnumerator MoveTransform(Transform target, Vector3 from, Vector3 to, float duration)
    {
        if (target == null)
        {
            yield break;
        }

        if (duration <= 0f)
        {
            target.position = to;
            yield break;
        }

        float elapsed = 0f;
        while (elapsed < duration)
        {
            elapsed += Time.deltaTime;
            float t = Mathf.Clamp01(elapsed / duration);
            target.position = Vector3.Lerp(from, to, t);
            yield return null;
        }

        target.position = to;
    }

    private IEnumerator ScaleTransform(Transform target, Vector3 from, Vector3 to, float duration)
    {
        if (target == null)
        {
            yield break;
        }

        if (duration <= 0f)
        {
            target.localScale = to;
            yield break;
        }

        float elapsed = 0f;
        while (elapsed < duration)
        {
            elapsed += Time.deltaTime;
            float t = Mathf.Clamp01(elapsed / duration);
            target.localScale = Vector3.Lerp(from, to, t);
            yield return null;
        }

        target.localScale = to;
    }

    private IEnumerator FadePanel(CanvasGroup panel, float from, float to, float duration)
    {
        if (panel == null)
        {
            yield break;
        }

        panel.gameObject.SetActive(true);

        if (duration <= 0f)
        {
            panel.alpha = to;
            yield break;
        }

        float elapsed = 0f;
        while (elapsed < duration)
        {
            elapsed += Time.deltaTime;
            float t = Mathf.Clamp01(elapsed / duration);
            panel.alpha = Mathf.Lerp(from, to, t);
            yield return null;
        }

        panel.alpha = to;
    }

    private void Cleanup()
    {
        DestroyIfSafe(text1 != null ? text1.gameObject : null);
        DestroyIfSafe(text2 != null ? text2.gameObject : null);
        DestroyIfSafe(explosionEffect);

        if (createdGoldEffects != null)
        {
            for (int i = 0; i < createdGoldEffects.Count; i++)
            {
                DestroyIfSafe(createdGoldEffects[i]);
            }
        }

        DestroyIfSafe(pamObject != null ? pamObject.gameObject : null);
        DestroyIfSafe(fadeCanvasObject);
        DestroyIfSafe(fadePanel != null ? fadePanel.gameObject : null);

        DestroyIfSafe(gameObject);
    }

    private void DestroyIfSafe(GameObject obj)
    {
        if (obj == null)
        {
            return;
        }

        if (IsOrRelatedTo(obj, music1) || IsOrRelatedTo(obj, music2))
        {
            return;
        }

        if (IsInMusic1Objects(obj))
        {
            return;
        }

        Destroy(obj);
    }

    private bool IsInMusic1Objects(GameObject obj)
    {
        if (objectsEnabledWithMusic1 == null)
        {
            return false;
        }

        for (int i = 0; i < objectsEnabledWithMusic1.Length; i++)
        {
            if (IsOrRelatedTo(obj, objectsEnabledWithMusic1[i]))
            {
                return true;
            }
        }

        return false;
    }

    private bool IsOrRelatedTo(GameObject obj, GameObject target)
    {
        if (target == null)
        {
            return false;
        }

        return obj == target || obj.transform.IsChildOf(target.transform) || target.transform.IsChildOf(obj.transform);
    }

    private void SetTextActive(TMP_Text text, bool active)
    {
        if (text == null)
        {
            return;
        }

        text.gameObject.SetActive(active);
    }

    private Vector3 GetPosition(Transform target)
    {
        return target != null ? target.position : Vector3.zero;
    }
}
