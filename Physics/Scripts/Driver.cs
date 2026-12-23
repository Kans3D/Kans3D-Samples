using System;
using Kans;
namespace PhysicsSample;

public sealed class Driver : Script
{
    public Transform Camera = null!;
    [Range(0, 1), Tooltip("Throttle during the demonstration")] public float Cruise = .7f;
    [Tooltip("Keep the camera behind the car")] public bool Follow = true;
    readonly InputAction drive = new InputAction("Drive", InputValueType.Vector2)
        .Composite(KeyCode.A, KeyCode.D, KeyCode.S, KeyCode.W);
    [Tooltip("Centre of the skid pad the car circles after the straight")] public Vector3 Pad = new(-7.5f, 0, -18);
    [Range(2, 20), Tooltip("Radius of the circle in metres")] public float PadRadius = 7.5f;
    [Range(1, 30), Tooltip("Speed on the skid pad in metres per second")] public float PadSpeed = 5;
    bool manual, circling;
    Vector3 last;

    protected override void Start() => last = Transform.Position;

    protected override void FixedUpdate()
    {
        var car = GetComponent<Vehicle>()!;
        var input = drive.ReadVector2();
        manual |= input != default;
        car.Throttle = manual ? MathF.Max(0, input.Y) : Cruise;
        car.Brake = MathF.Max(0, -input.Y);
        car.Steer = -input.X; // positive steering turns towards +X of a car that drives along +Z: its left
        if (!manual) Demonstrate(car);
        last = Transform.Position;
    }

    void Demonstrate(Vehicle car)
    {
        var fromPad = Transform.Position - Pad;
        if (fromPad.Z > 11 && !circling) return;
        float speed = (Transform.Position - last).Length() / Time.FixedDeltaTime;
        car.Throttle = speed < PadSpeed ? Cruise : 0;
        car.Brake = speed > PadSpeed + 1.5f ? .6f : 0;
        circling |= fromPad.Z < 2.5f;
        if (!circling) return;
        // Aim along the circle and back towards it when the car drifts off.
        float distance = MathF.Max(.1f, MathF.Sqrt(fromPad.X * fromPad.X + fromPad.Z * fromPad.Z));
        float x = fromPad.X / distance, z = fromPad.Z / distance, pull = Math.Clamp((distance - PadRadius) * .2f, -.6f, .6f);
        float wantX = z - x * pull, wantZ = -x - z * pull;
        var heading = Transform.Forward * -1;
        float turn = (heading.X * wantZ - heading.Z * wantX) / MathF.Sqrt(wantX * wantX + wantZ * wantZ);
        car.Steer = Math.Clamp(-turn * 2.5f, -1, 1);
    }

    protected override void LateUpdate()
    {
        if (!Follow && !manual) return;
        var forward = Transform.Forward * -1;
        var side = Vector3.Cross(forward, Vector3.Up);
        var target = Transform.Position - forward * 6.5f + side * 2.2f + new Vector3(0, 2.4f, 0);
        Camera.Position = Vector3.Lerp(Camera.Position, target, 1 - MathF.Exp(-3 * Time.DeltaTime));
        Camera.LookAt(Transform.Position + forward * 3);
    }
}
