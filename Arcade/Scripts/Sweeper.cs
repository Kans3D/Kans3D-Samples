using System;
using Kans;
namespace Arcade;

public sealed class Sweeper : Script
{
    protected override void OnEnable() => Entity.TriggerEnter += Cross;
    protected override void OnDisable() => Entity.TriggerEnter -= Cross;
    void Cross(Entity other) => other.GetComponent<Run>()?.Recover();

    [Range(.5f, 2), Tooltip("Sideways reach in metres")] public float Reach = .75f;
    [Range(.1f, 5), Tooltip("Angular speed in radians per second")] public float Frequency = 2;
    Rigidbody body = null!;
    Vector3 origin;

    protected override void Start()
    {
        body = GetComponent<Rigidbody>()!;
        origin = Transform.Position;
    }

    protected override void FixedUpdate()
    {
        float x = Reach * MathF.Sin((float)Time.Time * Frequency + origin.Z);
        body.MovePosition(origin + new Vector3(x, 0, 0));
    }
}
