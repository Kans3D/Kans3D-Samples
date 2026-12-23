using System;
using Kans;
namespace Sample;

public class Gusts : Script
{
    [Range(.1f, 10), Tooltip("Seconds between gusts")] public float Period = 3;
    float age;
    protected override void Update()
    {
        age += Time.DeltaTime;
        GetComponent<WindZone>()!.Strength = .8f + .2f * MathF.Sin(age * MathF.Tau / Period);
    }
}

public class WalkCircle : Script
{
    [Range(0, 2), Tooltip("Radians per second")] public float Speed = .45f;
    float age;
    protected override void Update()
    {
        age += Time.DeltaTime;
        float a = age * Speed;
        var t = Transform;
        // A four metre diameter circle, beginning at the authored (2, 0, -2).
        t.Position = new Vector3(2 * MathF.Cos(a), 0, -2 + 2 * MathF.Sin(a));
        // Face the tangent: local -Z is forward and the cape hangs at local +Z.
        t.EulerAngles = new Vector3(0, MathF.PI - a, 0) * Mathf.Rad2Deg;
    }
}

public class RollThrough : Script
{
    protected override async void Start()
    {
        await Wait.Seconds(.5);
        age = Time.DeltaTime;
        rolling = true;
    }
    bool rolling;
    float age;
    protected override void Update()
    {
        if (rolling) age += Time.DeltaTime;
        float travel = Math.Min(age, 3);
        var t = Transform;
        t.Position = new Vector3(6, .6f, -6.4f + 2.4f * travel);
        t.EulerAngles = new Vector3(4 * travel, 0, 0) * Mathf.Rad2Deg;
    }
}

public class HeadTurn : Script
{
    float age;
    protected override void Update()
    {
        age += Time.DeltaTime;
        Transform.EulerAngles = new Vector3(0, MathF.PI / 3 * MathF.Sin(MathF.PI * age), 0) * Mathf.Rad2Deg;
    }
}

public class ShakeBase : Script
{
    float age; Vector3 start;
    protected override void Start() => start = Transform.Position;
    protected override void Update()
    {
        age += Time.DeltaTime;
        var t = Transform;
        t.Position = start + new Vector3(.15f * MathF.Sin(age * 5), 0, 0);
        t.EulerAngles = new Vector3(0, 0, .22f * MathF.Sin(age * 5)) * Mathf.Rad2Deg;
    }
}
