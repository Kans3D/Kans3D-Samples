using System.Collections.Generic;
using System;
using Kans;
namespace PhysicsSample;

public abstract class ManifestProbe : Script
{
    readonly Dictionary<string,double> last = new();
    protected void Report(string field, double value)
    {
        if (last.TryGetValue(field, out var old) && old == value) return;
        last[field] = value;
        Log.Info(FormattableString.Invariant($"SampleField {Entity.ID} {field} {value}"));
    }
}

[ExecutionOrder(100)]
public sealed class SceneCheck : ManifestProbe
{
    protected override void LateUpdate()
    {
        if (HasComponent<RotateIcon>()) Report("Degrees", Transform.EulerAngles.Y);
        if (TryGetComponent<Vehicle>(out var car)) Report("Throttle",car.Throttle);
        if (TryGetComponent<PendulumMotion>(out var rope))
            Report("RopeLength",(rope.Anchor.Position - Transform.Position).Length());
        if (GetComponent<Tumble>()?.Released == true)
        {
            var p = GetComponent<Ragdoll>()!.GetBodyPosition("Pelvis");
            Report("Released",1);
            Report("PelvisY",p.Y);
            Report("PelvisZ",p.Z);
        }
        if (TryGetComponent<StationTour>(out var tour))
        {
            var p = Transform.Position;
            if (tour.Finished) Report("Pushed", 1);
            if (tour.Climbing)
            {
                if (tour.Station == 0 && p.Y > 1.15f) Report("Reached20", 1);
                if (tour.Station == 1 && p.Y > 2.05f) Report("Reached40", 1);
                if (tour.Station == 2 && tour.ClimbTime > 4 && p.Y < 1 && p.Z > -.8f) Report("Blocked55", 1);
                if (tour.Station == 3 && p.Y > 1.05f) Report("SmallSteps", 1);
                if (tour.Station == 4 && tour.ClimbTime > 4 && p.Y < .5f) Report("HighStepsBlocked", 1);
            }
        }
        if (TryGetComponent<Queries>(out var queries))
        {
            Report("QueryFrames", queries.QueryFrames);
            Report("RayHits", queries.RayHits);
            Report("SphereHits", queries.SphereHits);
        }
        if (TryGetComponent<Events>(out var events))
        {
            Report("EnterCount", events.EnterCount);
            Report("ExitCount", events.ExitCount);
        }
    }
}
public class BounceWatch : ManifestProbe
{
    int Bounces;
    bool descending;
    protected override void FixedUpdate()
    {
        float v=GetComponent<Rigidbody>()!.LinearVelocity.Y;
        if(v<-.3f)descending=true;
        if (descending && v > .3f)
        {
            descending = false;
            Report("Bounces", ++Bounces);
        }
    }
}
public class SleepWatch : ManifestProbe
{
    protected override void Update()=>Report("Sleeping",GetComponent<Rigidbody>()!.IsSleeping?1:0);
}
