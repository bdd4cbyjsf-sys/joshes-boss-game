

using UnityEngine;

public class ResetParticlesOnDisable : MonoBehaviour
{
    [Header("Main Object")]
    public GameObject mainObject;

    private ParticleSystem[] particleSystems;

    private void Awake()
    {
        particleSystems = GetComponentsInChildren<ParticleSystem>(true);
    }

    private void OnEnable()
    {
        if (mainObject != null)
        {
            mainObject.SetActive(true);
        }
    }

    private void Update()
    {
        if (mainObject != null && !mainObject.activeInHierarchy)
        {
            gameObject.SetActive(false);
        }
    }

    private void OnDisable()
    {
        foreach (ParticleSystem ps in particleSystems)
        {
            if (ps != null)
            {
                ps.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);
                ps.Clear(true);
            }
        }
    }
}
