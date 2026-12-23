using System.Collections.Generic;
using System;
using Kans;
namespace PhysicsSample;

public sealed class RotateIcon : Script
{
    [Range(-90, 90), Tooltip("Degrees per second")] public float Speed = 20;
    protected override void Update() => Transform.EulerAngles += new Vector3(0, Speed * Time.DeltaTime, 0);
}

public sealed class Swing : Script
{
    protected override void Start() => After(.5, () =>
        GetComponent<Rigidbody>()!.AddForce(new Vector3(1.5f,0,0),ForceMode.Impulse));
}

public sealed class DoorPush : Script
{
    protected override void Start() => After(.5, () =>
        GetComponent<Rigidbody>()!.AddTorque(new Vector3(0,.8f,0),ForceMode.Impulse));
}

public sealed class Tumble : Script
{
    [Range(0, 10), Tooltip("Seconds before the doll goes limp")] public float Delay = .5f;
    [Range(0, 600), Tooltip("Impulse down the stairs in newton seconds")] public float Push = 260;
    internal bool Released;
    protected override async void Start()
    {
        await Wait.Seconds(Delay);
        var body = GetComponent<Ragdoll>()!;
        body.Simulate();
        Released = true;
        await Wait.FixedUpdate();
        await Wait.FixedUpdate();
        body.AddForce("Pelvis", new Vector3(0, Push * .2f, Push), ForceMode.Impulse);
        body.AddForce("Chest", new Vector3(0, 0, Push * .5f), ForceMode.Impulse);
    }
}

public sealed class IceLoop : Script
{
    [Range(1, 30), Tooltip("Seconds between runs")] public float Period = 9;
    protected override void Start()
    {
        var start = Transform.Position;
        var rotation = Transform.Rotation;
        var body = GetComponent<Rigidbody>()!;
        Every(Period, () =>
        {
            Transform.Position = start;
            Transform.Rotation = rotation;
            body.LinearVelocity = default;
            body.AngularVelocity = default;
            body.WakeUp();
        });
    }
}
