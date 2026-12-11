
using UnityEngine;

public class VoidScytheOrbit : MonoBehaviour
{
    private Vector2 lockedCentre;

    private float angle;
    private float radius;
    private float speed;

    public void Initialise(
        Transform target,
        float startingAngle,
        float orbitRadius,
        float orbitSpeed)
    {
        // Save the position once
        if (target != null)
            lockedCentre = target.position;

        angle = startingAngle;
        radius = orbitRadius;
        speed = orbitSpeed;
    }

    public void SetOrbitCentre(Vector2 centre)
    {
        lockedCentre = centre;
    }

    private void Update()
    {
        // Rotate around the original position
        angle += speed * Time.deltaTime;

        float radians = angle * Mathf.Deg2Rad;

        Vector2 offset = new Vector2(
            Mathf.Cos(radians),
            Mathf.Sin(radians)
        ) * radius;

        transform.position = lockedCentre + offset;
    }
}
