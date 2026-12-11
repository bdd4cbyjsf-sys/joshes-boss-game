using UnityEngine;

public class CloneDiscipline : MonoBehaviour
{
    [Tooltip("Seconds a clone lives before it is removed.")]
    [Min(0f)]
    public float cloneLifetime = 10f;

    [Tooltip("When enabled, only instantiated copies (names containing '(Clone)') are removed. The original stays.")]
    public bool onlyRemoveClones = true;

    private void Awake()
    {
        if (onlyRemoveClones && !IsClone())
        {
            return;
        }

        Destroy(gameObject, cloneLifetime);
    }

    private bool IsClone()
    {
        return name.Contains("(Clone)");
    }
}
