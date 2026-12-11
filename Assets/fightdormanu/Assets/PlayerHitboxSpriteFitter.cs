using UnityEngine;

[DisallowMultipleComponent]
public class PlayerHitboxSpriteFitter : MonoBehaviour
{
    [SerializeField] private string playerTag = "Player";
    [SerializeField] private bool fitOnEnable = true;
    [SerializeField] private bool continuous = true;
    [SerializeField] private bool preserveAspect = true;
    [SerializeField] private float padding = 1.5f;

    private SpriteRenderer spriteRenderer;
    private Collider2D primaryHitbox;
    private Vector3 baseScale;
    private Vector3 lastAppliedScale;
    private Sprite lastSprite;
    private Vector2 targetWorldHitboxSize;
    private bool hasTarget;

    private void Awake()
    {
        baseScale = transform.localScale;
        lastAppliedScale = baseScale;
        CacheRefs();
        if (fitOnEnable) FitNow();
    }

    private void OnEnable()
    {
        CacheRefs();
        if (fitOnEnable) FitNow();
    }

    private void LateUpdate()
    {
        if (!continuous) return;
        FitNow();
    }

    public void Configure(string tagName)
    {
        if (!string.IsNullOrEmpty(tagName)) playerTag = tagName;
        CacheRefs();
        hasTarget = false;
        FitNow();
    }

    public void FitNow()
    {
        if (!isActiveAndEnabled) return;
        if (!IsPlayerObject()) return;

        CacheRefs();
        if (spriteRenderer == null || spriteRenderer.sprite == null || primaryHitbox == null) return;

        if (!hasTarget)
        {
            targetWorldHitboxSize = GetWorldHitboxSize(primaryHitbox);
            hasTarget = targetWorldHitboxSize.x > 0.0001f && targetWorldHitboxSize.y > 0.0001f;
            if (!hasTarget) return;
        }

        Vector2 spriteSize = spriteRenderer.sprite.bounds.size;
        if (spriteSize.x <= 0.0001f || spriteSize.y <= 0.0001f) return;

        if (spriteRenderer.sprite == lastSprite && hasAppliedScale()) return;

        Transform visualTransform = spriteRenderer.transform;
        Vector3 visualLossy = visualTransform.lossyScale;

        float fitX = (targetWorldHitboxSize.x / Mathf.Max(0.0001f, spriteSize.x)) * Mathf.Max(0.01f, padding);
        float fitY = (targetWorldHitboxSize.y / Mathf.Max(0.0001f, spriteSize.y)) * Mathf.Max(0.01f, padding);

        float signX = Mathf.Sign(visualLossy.x == 0f ? visualTransform.localScale.x : visualLossy.x);
        float signY = Mathf.Sign(visualLossy.y == 0f ? visualTransform.localScale.y : visualLossy.y);
        if (signX == 0f) signX = 1f;
        if (signY == 0f) signY = 1f;

        Vector3 desiredWorld;
        if (preserveAspect)
        {
            float uniform = Mathf.Min(fitX, fitY);
            desiredWorld = new Vector3(uniform * signX, uniform * signY, visualLossy.z == 0f ? 1f : visualLossy.z);
        }
        else
        {
            desiredWorld = new Vector3(fitX * signX, fitY * signY, visualLossy.z == 0f ? 1f : visualLossy.z);
        }

        ApplyVisualScale(visualTransform, desiredWorld);

        lastAppliedScale = visualTransform.localScale;
        lastSprite = spriteRenderer.sprite;
    }

    private void ApplyVisualScale(Transform visualTransform, Vector3 desiredWorld)
    {
        // Snapshot direct children so scaling this transform doesn't move/resize anything inside the player.
        int childCount = visualTransform.childCount;
        Vector3[] childPositions = null;
        Vector3[] childLossyScales = null;
        Transform[] children = null;
        if (childCount > 0)
        {
            childPositions = new Vector3[childCount];
            childLossyScales = new Vector3[childCount];
            children = new Transform[childCount];
            for (int i = 0; i < childCount; i++)
            {
                Transform child = visualTransform.GetChild(i);
                children[i] = child;
                childPositions[i] = child.position;
                childLossyScales[i] = child.lossyScale;
            }
        }

        Vector3 oldLossy = visualTransform.lossyScale;
        visualTransform.localScale = WorldScaleToLocalScale(visualTransform, desiredWorld);
        Vector3 newLossy = visualTransform.lossyScale;

        if (visualTransform == transform)
        {
            // Keep the player's hitbox the same world size/position when the root transform is the visual.
            CompensateColliderSizes(oldLossy, newLossy);
        }

        if (children == null) return;

        for (int i = 0; i < children.Length; i++)
        {
            Transform child = children[i];
            if (child == null) continue;
            child.position = childPositions[i];
            child.localScale = WorldScaleToLocalScale(child, childLossyScales[i]);
        }
    }

    private bool hasAppliedScale()
    {
        if (spriteRenderer == null) return false;
        Vector3 s = spriteRenderer.transform.localScale;
        return Mathf.Abs(s.x - lastAppliedScale.x) <= 0.0005f &&
               Mathf.Abs(s.y - lastAppliedScale.y) <= 0.0005f &&
               Mathf.Abs(s.z - lastAppliedScale.z) <= 0.0005f;
    }

    private void CacheRefs()
    {
        if (spriteRenderer == null) spriteRenderer = GetComponent<SpriteRenderer>();
        if (spriteRenderer == null) spriteRenderer = GetComponentInChildren<SpriteRenderer>(true);
        if (primaryHitbox == null) primaryHitbox = FindPrimaryHitbox();
    }

    private Collider2D FindPrimaryHitbox()
    {
        Collider2D[] colliders = GetComponents<Collider2D>();
        Collider2D fallback = null;
        for (int i = 0; i < colliders.Length; i++)
        {
            Collider2D col = colliders[i];
            if (col == null || !col.enabled) continue;
            if (!col.isTrigger) return col;
            if (fallback == null) fallback = col;
        }

        if (fallback != null) return fallback;

        colliders = GetComponentsInChildren<Collider2D>(true);
        for (int i = 0; i < colliders.Length; i++)
        {
            Collider2D col = colliders[i];
            if (col == null || !col.enabled) continue;
            if (!col.isTrigger) return col;
            if (fallback == null) fallback = col;
        }

        return fallback;
    }

    private void CompensateColliderSizes(Vector3 oldLossy, Vector3 newLossy)
    {
        Collider2D[] colliders = GetComponents<Collider2D>();
        for (int i = 0; i < colliders.Length; i++)
            CompensateCollider(colliders[i], targetWorldHitboxSize, oldLossy, newLossy);
    }

    private static void CompensateCollider(Collider2D col, Vector2 targetWorldSize, Vector3 oldLossy, Vector3 newLossy)
    {
        if (col == null) return;
        Vector2 lossy = AbsVec2(col.transform.lossyScale);

        BoxCollider2D box = col as BoxCollider2D;
        if (box != null)
        {
            box.size = new Vector2(targetWorldSize.x / SafeDenom(lossy.x), targetWorldSize.y / SafeDenom(lossy.y));
            box.offset = ScaleOffset(box.offset, oldLossy, newLossy);
            return;
        }

        CircleCollider2D circle = col as CircleCollider2D;
        if (circle != null)
        {
            float diameter = Mathf.Min(targetWorldSize.x / SafeDenom(lossy.x), targetWorldSize.y / SafeDenom(lossy.y));
            circle.radius = Mathf.Max(0.0001f, diameter * 0.5f);
            circle.offset = ScaleOffset(circle.offset, oldLossy, newLossy);
            return;
        }

        CapsuleCollider2D capsule = col as CapsuleCollider2D;
        if (capsule != null)
        {
            capsule.size = new Vector2(targetWorldSize.x / SafeDenom(lossy.x), targetWorldSize.y / SafeDenom(lossy.y));
            capsule.offset = ScaleOffset(capsule.offset, oldLossy, newLossy);
        }
    }

    private static Vector2 ScaleOffset(Vector2 offset, Vector3 oldLossy, Vector3 newLossy)
    {
        return new Vector2(
            offset.x * (SafeDenom(oldLossy.x) / SafeDenom(newLossy.x)),
            offset.y * (SafeDenom(oldLossy.y) / SafeDenom(newLossy.y)));
    }

    private static Vector2 GetWorldHitboxSize(Collider2D col)
    {
        BoxCollider2D box = col as BoxCollider2D;
        if (box != null)
            return Vector2.Scale(AbsVec2(box.size), AbsVec2(box.transform.lossyScale));

        CircleCollider2D circle = col as CircleCollider2D;
        if (circle != null)
        {
            float d = circle.radius * 2f;
            Vector2 s = AbsVec2(circle.transform.lossyScale);
            return new Vector2(d * s.x, d * s.y);
        }

        CapsuleCollider2D capsule = col as CapsuleCollider2D;
        if (capsule != null)
            return Vector2.Scale(AbsVec2(capsule.size), AbsVec2(capsule.transform.lossyScale));

        Vector3 b = col.bounds.size;
        return new Vector2(Mathf.Abs(b.x), Mathf.Abs(b.y));
    }

    private static Vector3 WorldScaleToLocalScale(Transform target, Vector3 desiredWorldScale)
    {
        if (target == null) return desiredWorldScale;
        Transform parent = target.parent;
        if (parent == null) return desiredWorldScale;

        Vector3 parentLossy = parent.lossyScale;
        return new Vector3(
            desiredWorldScale.x / SafeDenom(parentLossy.x),
            desiredWorldScale.y / SafeDenom(parentLossy.y),
            desiredWorldScale.z / SafeDenom(parentLossy.z));
    }

    private static float SafeDenom(float value)
    {
        if (Mathf.Abs(value) < 0.0001f) return 1f;
        return value;
    }

    private bool IsPlayerObject()
    {
        if (string.IsNullOrEmpty(playerTag)) return true;

        try
        {
            if (CompareTag(playerTag)) return true;
        }
        catch
        {
            // Tag may not exist in this project.
        }

        Transform root = transform.root;
        if (root != null)
        {
            try
            {
                if (root.CompareTag(playerTag)) return true;
            }
            catch
            {
            }
        }

        return false;
    }

    private static Vector2 AbsVec2(Vector2 value)
    {
        return new Vector2(Mathf.Abs(value.x), Mathf.Abs(value.y));
    }
}
