using System.Collections.Generic;
using System;
using Kans;
namespace PhysicsSample;

public class PendulumMotion : Script
{
    public Transform Anchor = null!, Distance = null!, Rope = null!;
    protected override void Start()
    {
        var t=Transform;var start=t.Position;
        var anchor=Anchor.Position;
        t.Position=anchor;
        Distance.Position=anchor+new Vector3(0,.00001f,0);
        _=GetComponent<Rigidbody>()!.IsSleeping;
        t.Position=start;
    }
    protected override void Update()
    {
        var top=Anchor.Position;
        var p=Transform.Position;
        var d=p+top*-1;float length=MathF.Sqrt(d.X*d.X+d.Y*d.Y+d.Z*d.Z);
        var rope=Rope;rope.Position=(p+top)*.5f;
        rope.EulerAngles = new Vector3(MathF.Asin(d.Z/length),0,-MathF.Atan2(d.X,d.Y)) * Mathf.Rad2Deg;
        
    }
}
