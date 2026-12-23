using System.Collections.Generic;
using System;
using Kans;
namespace PhysicsSample;

public sealed class Release : Script
{
    [Range(0, 8), Tooltip("Seconds until gravity takes over")] public float Delay;
    [Range(0, 30), Tooltip("Seconds per cycle, zero for one drop")] public float Period;
    [Range(0, 30), Tooltip("Collision layer during the fall")] public int ActiveLayer;

    protected override async void Start()
    {
        var origin = Transform.Position;
        var body = GetComponent<Rigidbody>()!;
        Collider collider = (Collider?)GetComponent<SphereCollider>() ??
            (Collider?)GetComponent<CapsuleCollider>() ?? GetComponent<BoxCollider>()!;
        while (true)
        {
            if (Delay > 0) await Wait.Seconds(Math.Max(0, Delay - Time.FixedDeltaTime));
            collider.Layer = ActiveLayer;
            body.Type = RigidbodyType.Dynamic;
            body.WakeUp();
            if (Period <= Delay) return;
            await Wait.Seconds(Period - Delay + Time.FixedDeltaTime);
            collider.Layer = 31;
            body.Type = RigidbodyType.Kinematic;
            Transform.Position = origin;
        }
    }
}

public sealed class BallContacts : Script
{
    protected override void OnEnable()
    {
        Entity.CollisionEnter += Enter;
        Entity.CollisionExit += Exit;
    }
    protected override void OnDisable()
    {
        Entity.CollisionEnter -= Enter;
        Entity.CollisionExit -= Exit;
    }
    void Enter(CollisionEvent hit) => Log.Info($"Contact Enter {Name} / {hit.OtherEntity.Name}");
    void Exit(CollisionEvent hit) => Log.Info($"Contact Exit {Name} / {hit.OtherEntity.Name}");
}
