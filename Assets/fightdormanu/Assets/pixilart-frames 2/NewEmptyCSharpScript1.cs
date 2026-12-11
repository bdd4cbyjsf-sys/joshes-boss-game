using UnityEngine;
using UnityEngine.UI;

public class ButtonToggleImage : MonoBehaviour
{
    [SerializeField] private GameObject imageObject;
    [SerializeField] private GameObject object3;

    public void DisableImage()
    {
        imageObject.SetActive(false);
    }

    private void OnEnable()
    {
        if (object3 != null && imageObject != null)
        {
            imageObject.SetActive(true);
        }
    }
}