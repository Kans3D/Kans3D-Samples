using System;
using Kans;
namespace Sample;

public class RibbonSource : Script
{
    [Range(0, 5), Tooltip("Ribbon path radius in metres")] public float Radius = .7f;
    float age; Vector3 start;
    protected override void Start() => start = Transform.Position;
    protected override void Update()
    {
        age += Time.DeltaTime;
        Transform.Position = start + new Vector3(Radius * MathF.Sin(age * 4), .55f * MathF.Sin(age * 3), .45f * MathF.Cos(age * 4));
    }
}

public class RotateTorus : Script
{
    float age;
    protected override void Update()
    {
        age += Time.DeltaTime;
        Transform.EulerAngles = new Vector3(age * .3f, age * .6f, 0) * Mathf.Rad2Deg;
    }
}

public class SmokePass : Script
{
    [Range(1, 8), Tooltip("Seconds between passes")] public float Duration = 4;
    float age;
    protected override void FixedUpdate()
    {
        age += Time.DeltaTime;
        float phase = age % Duration;
        GetComponent<Rigidbody>()!.MovePosition(new Vector3(-5 + phase, 1.2f, -2));
    }
}

public class TimelineControls : Script
{
    readonly InputAction toggle = new InputAction("Play").Bind(KeyCode.Space);
    readonly InputAction first = new InputAction("First").Bind(KeyCode.D1);
    readonly InputAction second = new InputAction("Second").Bind(KeyCode.D2);
    readonly InputAction third = new InputAction("Third").Bind(KeyCode.D3);

    protected override void Update()
    {
        var timeline = GetComponent<TimelinePlayer>()!;
        if (toggle.Pressed)
        {
            if (timeline.IsPlaying) timeline.Pause();
            else timeline.Play();
        }
        if (first.Pressed) timeline.Seek(1);
        if (second.Pressed) timeline.Seek(3);
        if (third.Pressed) timeline.Seek(6);
    }
}
