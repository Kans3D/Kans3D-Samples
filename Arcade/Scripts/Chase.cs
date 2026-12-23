using System;
using Kans;
namespace Arcade;

public sealed class Chase : Script
{
    public Entity Target = null!;
    [Range(1, 6), Tooltip("Camera height above pivot in metres")] public float Height = 3;
    [Range(5, 12), Tooltip("Follow distance in metres")] public float Distance = 8;
    const float gateSpacingMetres = 120;
    const float clearanceMetres = 1.1f;
    const float approachMetres = 4;
    float lift;

    public void Pulse(float metres) => lift = metres;

    protected override void LateUpdate()
    {
        var pivot = Target.Transform.Position + new Vector3(0, 1, 0);
        lift *= MathF.Exp(-10 * Time.DeltaTime);
        // The crossbars are decorative and do not participate in the sphere cast.
        float cameraZ = pivot.Z + Distance;
        float fromGate = MathF.IEEERemainder(cameraZ, gateSpacingMetres);
        float near = MathF.Max(0, 1 - MathF.Abs(fromGate) / approachMetres);
        float dip = clearanceMetres * near * near * (3 - 2 * near);
        var offset = new Vector3(0, Height + lift - dip, Distance);
        var direction = offset / offset.Length();
        var filter = new QueryFilter { IgnoreEntity = Target, Triggers = QueryTriggerInteraction.Ignore };
        if (Physics.SphereCast(pivot, .25f, direction, offset.Length(), out var hit, filter))
            offset = direction * Math.Max(.25f, hit.Distance - .1f);
        Transform.Position = pivot + offset;
        Transform.LookAt(pivot + new Vector3(0, 0, -2));
    }
}
