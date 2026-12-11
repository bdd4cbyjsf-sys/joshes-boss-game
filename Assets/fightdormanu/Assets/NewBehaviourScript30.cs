using UnityEngine;

public class ClickSequenceActions : MonoBehaviour
{
    public GameObject object1;
    public GameObject object2;
    public GameObject object3;

    public SpriteRenderer object4Sprite; // SpriteRenderer
    public SpriteRenderer object5Sprite; // SpriteRenderer

    private int clickCount = 0;

    // Assign this in the UI Button's OnClick() event
    public void OnButtonClick()
    {
        clickCount++;

        // --- AFTER 3 CLICKS ---
        if (clickCount == 3)
        {
            object2.SetActive(true);
            object1.SetActive(false);
        }

        // --- AFTER 5 CLICKS ---
        if (clickCount == 5)
        {
            object2.SetActive(false);
            object3.SetActive(true);
        }

        // --- AFTER 7 CLICKS ---
        if (clickCount == 7)
        {
            object4Sprite.color = Color.red;
            object5Sprite.color = Color.red;
        }

        // --- AFTER 9+ CLICKS → RANDOM COLORS ---
        if (clickCount >= 9)
        {
            object4Sprite.color = Random.ColorHSV();
            object5Sprite.color = Random.ColorHSV();
        }
    }
}
