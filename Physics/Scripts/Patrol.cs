using System;
using Kans;
namespace PhysicsSample;

public sealed class Patrol : Script
{
    public Transform Camera = null!;
    [Range(1, 5), Tooltip("Walking speed in metres per second")] public float Speed = 2.2f;
    [Range(1, 10), Tooltip("Upward speed on takeoff")] public float JumpSpeed = 6;
    readonly InputAction walk = new InputAction("Walk", InputValueType.Vector2)
        .Composite(KeyCode.A, KeyCode.D, KeyCode.W, KeyCode.S);
    readonly InputAction jump = new InputAction("Jump").Bind(KeyCode.Space);
    bool manual;
    float vertical;

    protected override void FixedUpdate()
    {
        var controller = GetComponent<CharacterController>()!;
        var direction = walk.ReadVector2();
        manual |= direction != default || jump.Held;
        if (!manual) direction = GetComponent<StationTour>()!.Direction(Transform.Position);
        vertical = controller.IsGrounded
            ? (jump.Held ? JumpSpeed : -1)
            : vertical - 9.81f * Time.DeltaTime;
        controller.Move(new Vector3(direction.X * Speed, vertical, direction.Y * Speed) * Time.DeltaTime);
    }

    protected override void LateUpdate()
    {
        if (!manual) return;
        Camera.Position = Transform.Position + new Vector3(0, 3, 6);
        Camera.LookAt(Transform.Position + new Vector3(0, .9f, 0));
    }
}
