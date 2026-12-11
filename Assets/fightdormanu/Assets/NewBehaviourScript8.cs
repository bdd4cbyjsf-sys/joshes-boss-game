using UnityEngine;

public class PlaySoundAfterFiveClicks : MonoBehaviour
{
    public AudioSource audioSource; // Assign in Inspector
    private int clickCount = 0;

    void Update()
    {
        if (Input.GetMouseButtonDown(0)) // Left mouse button clicked
        {
            clickCount++;

            if (clickCount == 23)
            {
                audioSource.Play();
                clickCount = 0; // Reset count if you want to repeat after every 5 clicks
            }
        }
    }
}
