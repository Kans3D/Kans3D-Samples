using System;
using Kans;
namespace Arcade;

public sealed class Ferry : Script
{
    [Range(.5f, 3), Tooltip("Sideways travel in metres")] public float Reach = 2;
    [Range(.1f, 5), Tooltip("Angular speed in radians per second")] public float Frequency = 1.4f;
    Rigidbody body = null!;
    Vector3 origin;

    protected override void Start()
    {
        body = GetComponent<Rigidbody>()!;
        origin = Transform.Position;
    }

    protected override void FixedUpdate()
    {
        float x = Reach * MathF.Sin((float)Time.Time * Frequency);
        body.MovePosition(origin + new Vector3(x, 0, 0));
    }
}
