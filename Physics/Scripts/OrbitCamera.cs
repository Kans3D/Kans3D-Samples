using System;
using Kans;
namespace PhysicsSample;

public class OrbitCamera : Script
{
    Vector3 homePosition, homeRotation, pivot;
    float homeDistance, distance, pitch, yaw;
    readonly InputAction reset = new InputAction("Reset").Bind(KeyCode.F);
    // The view direction of a pitch/yaw camera rotation, as Rotation = (pitch, yaw, 0) is authored.
    static Vector3 Forward(float p, float y) =>
        new(-MathF.Sin(y) * MathF.Cos(p), MathF.Sin(p), -MathF.Cos(y) * MathF.Cos(p));
    protected override void Start()
    {
        var t = Transform;
        homePosition = t.Position;
        homeRotation = t.EulerAngles * Mathf.Deg2Rad;
        pitch = homeRotation.X;
        yaw = homeRotation.Y;
        var f = Forward(pitch, yaw);
        // Orbit about the point where the view meets the height of the demo stations (1 m).
        homeDistance = Math.Clamp(f.Y < -0.05f ? (homePosition.Y - 1) / -f.Y : 10, 2, 40);
        distance = homeDistance;
        pivot = homePosition + f * distance;
    }
    protected override void Update()
    {
        var t = Transform;
        if (reset.Pressed)
        {
            pitch = homeRotation.X;
            yaw = homeRotation.Y;
            distance = homeDistance;
            t.Position = homePosition;
            t.EulerAngles = homeRotation * Mathf.Rad2Deg;
        }
        bool changed = false;
        if (Input.IsMouseButtonPressed(MouseButton.Right))
        {
            var delta = Input.MouseDelta;
            if (delta.X != 0 || delta.Y != 0)
            {
                yaw -= delta.X * 0.005f;
                pitch = Math.Clamp(pitch - delta.Y * 0.005f, -1.45f, 1.2f);
                changed = true;
            }
        }
        var scroll = Input.MouseScroll;
        if (scroll.Y != 0)
        {
            distance = Math.Clamp(distance * MathF.Pow(0.9f, scroll.Y), 1, 80);
            changed = true;
        }
        if (!changed) return;
        // Stay above the floor: the camera height is pivot.Y - sin(pitch) * distance.
        pitch = MathF.Min(pitch, MathF.Asin(Math.Clamp((pivot.Y - 0.3f) / distance, -1f, 1f)));
        t.Position = pivot + Forward(pitch, yaw) * -distance;
        t.EulerAngles = new Vector3(pitch, yaw, 0) * Mathf.Rad2Deg;
    }
}
