using UnityEngine;

public class RandomColorChanger : MonoBehaviour
{
    public float changeInterval = 2f;  // Time in seconds between color changes

    private SpriteRenderer spriteRenderer;
    private float timer;

    void Start()
    {
        spriteRenderer = GetComponent<SpriteRenderer>();
        timer = changeInterval;
    }

    void Update()
    {
        timer -= Time.deltaTime;

        if (timer <= 0f)
        {
            ChangeColor();
            timer = changeInterval;
        }
    }

    void ChangeColor()
    {
        spriteRenderer.color = new Color(Random.value, Random.value, Random.value);
    }
}
