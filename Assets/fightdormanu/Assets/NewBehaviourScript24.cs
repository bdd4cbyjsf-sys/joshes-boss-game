using UnityEngine;
using UnityEngine.UI;

public class RandomPanelSprite : MonoBehaviour
{
    [Header("Assign UI Image Component")]
    public Image panelImage;    // Drag your UI Image here

    [Header("3 Possible Sprites")]
    public Sprite[] spriteOptions = new Sprite[3]; // Put 3 sprites in Inspector

    void Start()
    {
        SetRandomSprite();
    }

    public void SetRandomSprite()
    {
        if (spriteOptions.Length == 0) return;

        // Pick random index between 0 and spriteOptions.Length - 1
        int randomIndex = Random.Range(0, spriteOptions.Length);

        // Assign sprite to image
        panelImage.sprite = spriteOptions[randomIndex];
    }
}
