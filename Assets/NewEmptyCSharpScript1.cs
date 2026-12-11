
using UnityEngine;
using UnityEngine.UI;

public class UIRandomColour : MonoBehaviour
{
    [SerializeField] private GameObject targetObject;
    [SerializeField] private float changeInterval = 0.3f;

    private Image targetImage;
    private float timer;

    private void Awake()
    {
        targetImage = targetObject.GetComponent<Image>();
    }

    private void Update()
    {
        timer += Time.unscaledDeltaTime;

        if (timer >= changeInterval)
        {
            timer = 0f;
            targetImage.color = new Color(
                Random.value,
                Random.value,
                Random.value,
                1f
            );
        }
    }
}
