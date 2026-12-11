using System.Collections;
using UnityEngine;

public class ClawAttack : MonoBehaviour
{
    [Header("References")]
    [Tooltip("The point the claw moves to before swapping sprites.")]
    public Transform point2;

    [Tooltip("Optional home point. Leave empty to use the claw's starting position.")]
    public Transform originPoint;

    [Tooltip("SpriteRenderer whose sprite is swapped. Auto-finds one on this object if empty.")]
    public SpriteRenderer spriteRenderer;

    [Tooltip("Sprite shown for the hold duration.")]
    public Sprite attackSprite;

    [Header("Timing")]
    public float moveSpeed = 6f;

    [Min(0f)]
    public float attackSpriteDuration = 2f;

    [Min(0f)]
    public float waitAfterRevert = 1f;

    [Header("Reset")]
    [Tooltip("Snap back to the origin before every attack and whenever this object is disabled.")]
    public bool resetToOriginOnEnable = true;

    private Vector3 originalLocalPosition;
    private Sprite originalSprite;
    private Coroutine routine;

    private Vector3 OriginPosition
    {
        get
        {
            if (originPoint != null)
            {
                return originPoint.position;
            }

            return transform.parent != null
                ? transform.parent.TransformPoint(originalLocalPosition)
                : originalLocalPosition;
        }
    }

    private void Awake()
    {
        originalLocalPosition = transform.localPosition;

        if (spriteRenderer == null)
        {
            spriteRenderer = GetComponent<SpriteRenderer>();
        }

        if (spriteRenderer != null)
        {
            originalSprite = spriteRenderer.sprite;
        }
    }

    private void OnEnable()
    {
        if (routine != null)
        {
            StopCoroutine(routine);
        }

        if (resetToOriginOnEnable)
        {
            SnapToOrigin();
        }

        routine = StartCoroutine(AttackRoutine());
    }

    private void OnDisable()
    {
        if (routine != null)
        {
            StopCoroutine(routine);
            routine = null;
        }

        SnapToOrigin();
    }

    private void SnapToOrigin()
    {
        transform.position = OriginPosition;

        if (spriteRenderer != null)
        {
            spriteRenderer.sprite = originalSprite;
        }
    }

    private IEnumerator AttackRoutine()
    {
        if (point2 != null)
        {
            yield return MoveTo(point2.position);
        }

        if (spriteRenderer != null && attackSprite != null)
        {
            spriteRenderer.sprite = attackSprite;
            yield return new WaitForSeconds(attackSpriteDuration);
            spriteRenderer.sprite = originalSprite;
        }

        yield return new WaitForSeconds(waitAfterRevert);
        yield return MoveTo(OriginPosition);

        routine = null;
    }

    private IEnumerator MoveTo(Vector3 destination)
    {
        while ((transform.position - destination).sqrMagnitude > 0.0001f)
        {
            transform.position = Vector3.MoveTowards(
                transform.position,
                destination,
                moveSpeed * Time.deltaTime
            );

            yield return null;
        }

        transform.position = destination;
    }
}
