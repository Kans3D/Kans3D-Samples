using System;
using Kans;
namespace PhysicsSample;

public sealed class Driver : Script
{
    public Transform Camera = null!;
    [Range(0, 1), Tooltip("Throttle during the demonstration")] public float Cruise = .7f;
    readonly InputAction drive = new InputAction("Drive", InputValueType.Vector2)
        .Composite(KeyCode.A, KeyCode.D, KeyCode.S, KeyCode.W);
    bool manual, turning;

    protected override void Start() => After(4, () => turning = true);

    protected override void FixedUpdate()
    {
        var car = GetComponent<Vehicle>()!;
        var input = drive.ReadVector2();
        manual |= input != default;
        car.Throttle = manual ? MathF.Max(0, input.Y) : Cruise;
        car.Brake = MathF.Max(0, -input.Y);
        car.Steer = manual ? input.X : turning ? -.4f : 0;
    }

    protected override void LateUpdate()
    {
        if (!manual) return;
        var forward = Transform.Forward * -1;
        Camera.Position = Transform.Position - forward * 7 + new Vector3(0, 2.5f, 0);
        Camera.LookAt(Transform.Position + forward * 6);
    }
}
