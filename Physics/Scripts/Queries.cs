using System;
using System.Collections.Generic;
using Kans;
namespace PhysicsSample;

public sealed class Queries : Script
{
    public Entity Pillar = null!;
    public Transform RayHit = null!, Ghost = null!;
    public List<Entity> Segments = new();
    [Range(1, 12), Tooltip("Seconds per revolution")] public float Period = 6;
    internal int QueryFrames, RayHits, SphereHits;
    float angle;

    static Vector3 Direction(float yaw) => new(MathF.Sin(yaw), 0, -MathF.Cos(yaw));

    protected override void Update()
    {
        angle += Time.DeltaTime * MathF.Tau / Period;
        var origin = Transform.Position;
        Transform.EulerAngles = new Vector3(0, angle * Mathf.Rad2Deg, 0);
        var filter = new QueryFilter { IgnoreEntity = Pillar };
        var hidden = new Vector3(0, -5, 0);
        bool hit = Physics.Raycast(origin, Direction(angle), 8, out var ray, filter);
        if (hit) RayHits++;
        RayHit.Position = hit ? ray.Point : hidden;
        DrawRay(hit ? ray.Distance : 8);

        var diagonal = Direction(angle - MathF.PI / 4);
        bool sphere = Physics.SphereCast(origin, .3f, diagonal, 8, out var cast, filter);
        if (sphere) SphereHits++;
        Ghost.Position = sphere ? cast.Point : hidden;
        QueryFrames++;
    }

    void DrawRay(float distance)
    {
        for (int i = 0; i < Segments.Count; i++)
        {
            var part = Segments[i];
            float offset = (i + .5f) * 8 / Segments.Count;
            part.Transform.Position = Transform.Position + Direction(angle) * offset;
            part.Transform.EulerAngles = -1 * Transform.EulerAngles;
            bool blocked = offset > distance;
            part.SetMaterialParameter("BaseColor", blocked
                ? new Vector4(217/255f, 71/255f, 63/255f, 1)
                : new Vector4(242/255f, 193/255f, 78/255f, 1));
            part.SetMaterialParameter("EmissiveColor", blocked
                ? new Vector3(.51f, .17f, .15f) : new Vector3(.57f, .45f, .18f));
        }
    }
}

public sealed class HighlightOverlaps : Script
{
    public List<Entity> Targets = new();
    [Range(.1f, 5), Tooltip("Radius of the green test volume")] public float Radius = 1.5f;
    protected override void Update()
    {
        var overlaps = Physics.OverlapSphere(new Vector3(0, 0, -2), Radius);
        foreach (var target in Targets)
        {
            if (Array.IndexOf(overlaps, target) >= 0)
                target.SetMaterialParameter("BaseColor", new Vector4(76/255f, 175/255f, 106/255f, 1));
            else target.ClearMaterialParameter("BaseColor");
        }
    }
}

public sealed class Events : Script
{
    public UIScreenComponent Screen = null!;
    internal int EnterCount, ExitCount;
    readonly Queue<string> recent = new();
    TimerHandle? fade;

    protected override void OnEnable()
    {
        Entity.TriggerEnter += Enter;
        Entity.TriggerExit += Exit;
    }
    protected override void OnDisable()
    {
        Entity.TriggerEnter -= Enter;
        Entity.TriggerExit -= Exit;
    }
    void Enter(Entity other) { EnterCount++; Show("Enter", other); }
    void Exit(Entity other) { ExitCount++; Show("Exit", other); }

    void Show(string phase, Entity other)
    {
        recent.Enqueue($"Trigger {phase}: ball {other.ID}");
        if (recent.Count > 5) recent.Dequeue();
        if (Screen.Root?.Find("Events/Log")?.As<UIText>() is {} label)
            label.Text = string.Join("\n", recent);
        Entity.SetMaterialParameter("EmissiveIntensity", 1.8f);
        fade?.Cancel();
        fade = After(.2, () => Entity.SetMaterialParameter("EmissiveIntensity", .6f));
    }
}
