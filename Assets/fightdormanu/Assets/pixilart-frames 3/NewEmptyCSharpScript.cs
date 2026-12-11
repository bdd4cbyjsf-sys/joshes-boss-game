
using System.Collections;
using UnityEngine;

public class obejct55 : MonoBehaviour
{
    public GameObject object5;

    [Header("Settings")]
    public float waitTime = 20f;

    private void OnEnable()
    {
        StartCoroutine(SwitchObjects());
    }

    private IEnumerator SwitchObjects()
    {
        yield return new WaitForSeconds(waitTime);

        if (object5 != null)
        {
            object5.SetActive(true);
        }

        gameObject.SetActive(false);
    }
}
