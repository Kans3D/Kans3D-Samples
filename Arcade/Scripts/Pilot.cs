using System;
using Kans;
namespace Arcade;

public sealed class Pilot : Script
{
    [Range(4, 9), Tooltip("Forward speed in metres per second")] public float Speed = 6;
    [Tooltip("Recover below this world height in metres")] public float RecoveryHeight = -3;
    readonly InputAction steer = new InputAction("Steer", InputValueType.Axis)
        .Composite(KeyCode.A, KeyCode.D, KeyCode.S, KeyCode.W)
        .Bind(new InputBinding(InputControl.LeftStick, 0, new Vector2(1, 0), .15f));

    Rigidbody body = null!;
    Run run = null!;

    protected override void Start()
    {
        body = GetComponent<Rigidbody>()!;
        run = GetComponent<Run>()!;
    }

    protected override void FixedUpdate()
    {
        if (!run.Moving) return;
        float side = Math.Clamp(steer.ReadAxis(), -1, 1);
        body.LinearVelocity = new Vector3(side * Speed, body.LinearVelocity.Y, -Speed);
        if (Transform.Position.Y < RecoveryHeight) run.Recover();
    }
}
