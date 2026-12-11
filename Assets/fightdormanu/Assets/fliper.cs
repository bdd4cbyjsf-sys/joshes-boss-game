using UnityEngine;

public class FlipSpriteEverySeconds : MonoBehaviour
{
    public float flipInterval = 3.35f;

    private float timer;
    private Vector3 originalScale;

    void Start()
    {
        timer = flipInterval;
        originalScale = transform.localScale;
    }

    void Update()
    {
        timer -= Time.deltaTime;
        if (timer <= 0f)
        {
            Flip();
            timer = flipInterval;
        }
    }

    void Flip()
    {
        Vector3 scale = transform.localScale;
        scale.x = -scale.x;  // flip x scale to mirror
        transform.localScale = scale;
    }
}
