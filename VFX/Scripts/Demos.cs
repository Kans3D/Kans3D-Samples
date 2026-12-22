using System;
using Kans;
namespace Sample;

public class RibbonSource : Entity
{
    float age; Vector3 start;
    protected override void OnCreate() => start = GetComponent<TransformComponent>()!.Translation;
    protected override void OnUpdate(float dt)
    {
        age += dt;
        GetComponent<TransformComponent>()!.Translation = start + new Vector3(.7f * MathF.Sin(age * 4), .55f * MathF.Sin(age * 3), .45f * MathF.Cos(age * 4));
    }
}

public class RotateTorus : Entity
{
    float age;
    protected override void OnUpdate(float dt)
    {
        age += dt;
        GetComponent<TransformComponent>()!.Rotation = new Vector3(age * .3f, age * .6f, 0);
    }
}

public class SmokePass : Entity
{
    float age;
    protected override void OnFixedUpdate(float dt)
    {
        age += dt;
        float phase = age % 4;
        GetComponent<RigidBodyComponent>()!.MovePosition(new Vector3(-5 + phase, 1.2f, -2));
    }
}

public class TimelineControls : Entity
{
    bool space, one, two, three;
    protected override void OnUpdate(float dt)
    {
        var timeline = GetComponent<TimelinePlayerComponent>()!;
        bool next = Input.IsKeyPressed(KeyCode.Space);
        if (next && !space) { if (timeline.IsPlaying) timeline.Pause(); else timeline.Play(); }
        space = next;
        next = Input.IsKeyPressed(KeyCode.D1); if (next && !one) timeline.Seek(1); one = next;
        next = Input.IsKeyPressed(KeyCode.D2); if (next && !two) timeline.Seek(3); two = next;
        next = Input.IsKeyPressed(KeyCode.D3); if (next && !three) timeline.Seek(6); three = next;
    }
}
