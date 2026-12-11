using UnityEngine;

public class RandomCanvasPosition : MonoBehaviour
{
    [SerializeField] private RectTransform canvasRect;
    [SerializeField] private RectTransform objectRect;

    private void OnDisable()
    {
        if (canvasRect == null || objectRect == null)
            return;

        float x = Random.Range(
            -canvasRect.rect.width / 2f,
            canvasRect.rect.width / 2f
        );

        float y = Random.Range(
            -canvasRect.rect.height / 2f,
            canvasRect.rect.height / 2f
        );

        objectRect.anchoredPosition = new Vector2(x, y);
    }
}