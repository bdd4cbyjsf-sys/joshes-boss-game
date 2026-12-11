using UnityEngine;

public class tvmovement : MonoBehaviour
{
    public Vector3 pos1;
    public Vector3 pos2 = new Vector3(1f, 0f, 0f);
    public float speed = 4f;
    public GameObject[] speedChangeObjects;
    public float alternateSpeed = 8f;

    private bool headingToPos2 = true;
    private float baseScaleX;

    private void Awake()
    {
        baseScaleX = Mathf.Abs(transform.localScale.x);
    }

    private void Update()
    {
        float currentSpeed = AnySpeedChangeObjectActive()
            ? alternateSpeed
            : speed;

        Vector3 target = headingToPos2 ? pos2 : pos1;
        transform.position = Vector3.MoveTowards(transform.position, target, currentSpeed * Time.deltaTime);

        if ((transform.position - target).sqrMagnitude <= 0.0001f)
        {
            headingToPos2 = !headingToPos2;
            ApplyFacing();
        }
    }

    private bool AnySpeedChangeObjectActive()
    {
        if (speedChangeObjects == null)
            return false;

        for (int i = 0; i < speedChangeObjects.Length; i++)
        {
            if (speedChangeObjects[i] != null && speedChangeObjects[i].activeInHierarchy)
                return true;
        }

        return false;
    }

    private void ApplyFacing()
    {
        Vector3 scale = transform.localScale;
        scale.x = headingToPos2 ? baseScaleX : -baseScaleX;
        transform.localScale = scale;
    }
}
