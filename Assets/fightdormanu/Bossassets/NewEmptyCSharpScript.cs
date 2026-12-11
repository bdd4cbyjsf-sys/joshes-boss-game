
using UnityEngine;

[RequireComponent(typeof(ParticleSystem))]
public class SmokeEffect : MonoBehaviour
{
    private ParticleSystem smoke;

    void Awake()
    {
        smoke = GetComponent<ParticleSystem>();

        var main = smoke.main;
        main.loop = true;
        main.playOnAwake = true;
        main.simulationSpace = ParticleSystemSimulationSpace.World;
        main.startLifetime = 2.5f;
        main.startSpeed = 0.7f;
        main.startSize = 0.3f;
        main.startColor = new Color(0.5f, 0.5f, 0.5f, 0.5f);
        main.maxParticles = 100;

        var emission = smoke.emission;
        emission.rateOverTime = 15f;

        var shape = smoke.shape;
        shape.enabled = true;
        shape.shapeType = ParticleSystemShapeType.Circle;
        shape.radius = 0.15f;

        var velocity = smoke.velocityOverLifetime;
        velocity.enabled = true;
        velocity.y = new ParticleSystem.MinMaxCurve(0.4f);

        var size = smoke.sizeOverLifetime;
        size.enabled = true;

        AnimationCurve sizeCurve = new AnimationCurve(
            new Keyframe(0f, 0.3f),
            new Keyframe(1f, 2f)
        );
        size.size = new ParticleSystem.MinMaxCurve(1f, sizeCurve);

        var color = smoke.colorOverLifetime;
        color.enabled = true;
        Gradient gradient = new Gradient();
        gradient.SetKeys(
            new GradientColorKey[]
            {
                new GradientColorKey(Color.gray, 0f),
                new GradientColorKey(Color.gray, 1f)
            },
            new GradientAlphaKey[]
            {
                new GradientAlphaKey(0.5f, 0f),
                new GradientAlphaKey(0f, 1f)
            }
        );
        color.color = gradient;

        smoke.Play();
    }
}
