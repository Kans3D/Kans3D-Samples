using System;
using Kans;
namespace Sample;

public class Gusts : Entity
{
    float age;
    protected override void OnUpdate(float dt)
    {
        age += dt;
        GetComponent<WindZoneComponent>()!.Strength = .8f + .2f * MathF.Sin(age * 2 * MathF.PI / 3);
    }
}

public class WalkCircle : Entity
{
    float age;
    protected override void OnUpdate(float dt)
    {
        age += dt;
        float a = age * .45f;
        var t = GetComponent<TransformComponent>()!;
        // A four metre diameter circle, beginning at the authored (2, 0, -2).
        t.Translation = new Vector3(2 * MathF.Cos(a), 0, -2 + 2 * MathF.Sin(a));
        // Face the tangent: local -Z is forward and the cape hangs at local +Z.
        t.Rotation = new Vector3(0, MathF.PI - a, 0);
    }
}

public class RollThrough : Entity
{
    float age;
    protected override void OnUpdate(float dt)
    {
        age += dt;
        float travel = Math.Clamp(age - .5f, 0, 3);
        var t = GetComponent<TransformComponent>()!;
        t.Translation = new Vector3(6, .6f, -6.4f + 2.4f * travel);
        t.Rotation = new Vector3(4 * travel, 0, 0);
    }
}

public class HeadTurn : Entity
{
    float age;
    protected override void OnUpdate(float dt)
    {
        age += dt;
        GetComponent<TransformComponent>()!.Rotation = new Vector3(0, MathF.PI / 3 * MathF.Sin(MathF.PI * age), 0);
    }
}

public class ShakeBase : Entity
{
    float age; Vector3 start;
    protected override void OnCreate() => start = GetComponent<TransformComponent>()!.Translation;
    protected override void OnUpdate(float dt)
    {
        age += dt;
        var t = GetComponent<TransformComponent>()!;
        t.Translation = start + new Vector3(.15f * MathF.Sin(age * 5), 0, 0);
        t.Rotation = new Vector3(0, 0, .22f * MathF.Sin(age * 5));
    }
}
