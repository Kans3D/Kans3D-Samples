using System;
using System.Collections.Generic;
using System.Globalization;
using Kans;
namespace PhysicsSample;

static class Demo
{
    public static readonly Vector4 Orange = new(232/255f,120/255f,58/255f,1);
    public static readonly Vector4 Slate = new(91/255f,107/255f,122/255f,1);
    public static readonly Vector4 Green = new(76/255f,175/255f,106/255f,1);
    public static TransformComponent Transform(ulong id) => new Entity(id).GetComponent<TransformComponent>()!;
    public static void AimCamera(ulong id, Vector3 position, Vector3 target)
    {
        var camera=Transform(id);
        var d=target+position*-1;
        camera.Translation=position;
        camera.Rotation=new Vector3(MathF.Atan2(d.Y,MathF.Sqrt(d.X*d.X+d.Z*d.Z)),MathF.Atan2(-d.X,-d.Z),0);
    }
    static readonly Dictionary<(ulong,string),double> values=new();
    public static void Report(ulong id, string field, double value)
    {
        if(values.TryGetValue((id,field),out double previous) && previous==value)return;
        values[(id,field)]=value;Log.Info(FormattableString.Invariant($"SampleField {id} {field} {value}"));
    }
}

public class RotateIcon : Entity
{
    protected override void OnUpdate(float dt)
    {
        var t=GetComponent<TransformComponent>()!;
        var r=t.Rotation;r.Y+=dt*20*MathF.PI/180;t.Rotation=r;Demo.Report(ID,"Degrees",r.Y*180/MathF.PI);
    }
}

// Kinematic suspension preserves the exact authored release height without early gravity.
public class Release : Entity
{
    protected virtual float Delay => 0;
    protected virtual float Period => 0;
    protected virtual int ActiveLayer => 0;
    float age; bool released; Vector3 start;
    void Layer(int layer)
    {
        if(HasComponent<SphereColliderComponent>())GetComponent<SphereColliderComponent>()!.Layer=layer;
        if(HasComponent<CapsuleColliderComponent>())GetComponent<CapsuleColliderComponent>()!.Layer=layer;
        if(HasComponent<BoxColliderComponent>())GetComponent<BoxColliderComponent>()!.Layer=layer;
    }
    protected override void OnCreate() => start=GetComponent<TransformComponent>()!.Translation;
    protected override void OnFixedUpdate(float dt)
    {
        age+=dt;
        var body=GetComponent<RigidBodyComponent>()!;
        if(Period>0 && age>=Period){age-=Period;released=false;Layer(31);body.Type=RigidBodyType.Kinematic;GetComponent<TransformComponent>()!.Translation=start;}
        if(!released && age+0.0001f>=Delay){released=true;Layer(ActiveLayer);body.Type=RigidBodyType.Dynamic;body.WakeUp();}
    }
}

public class Queries : Entity
{
    float age;
    public int QueryFrames, RayHits, SphereHits, OverlapHits;
    protected override void OnUpdate(float dt)
    {
        age+=dt;
        float a=age*MathF.Tau/6;
        var origin=GetComponent<TransformComponent>()!.Translation;
        GetComponent<TransformComponent>()!.Rotation=new Vector3(0,a,0);
        var direction=new Vector3(MathF.Sin(a),0,-MathF.Cos(a));
        var filter=new QueryFilter { IgnoreEntity=new Entity(Refs.Pillar) };
        bool hit=Physics.Raycast(origin,direction,8,out var ray,filter);
        if(hit)RayHits++;
        for(int i=0;i<Refs.RaySegments.Length;++i)
        {
            var e=new Entity(Refs.RaySegments[i]);
            e.GetComponent<TransformComponent>()!.Translation=origin+direction*((i+.5f)*.25f);
            e.GetComponent<TransformComponent>()!.Rotation=new Vector3(0,-a,0);
            e.SetMaterialParameter("BaseColor",hit && (i+.5f)*.25f>ray.Distance?new Vector4(217/255f,71/255f,63/255f,1):new Vector4(242/255f,193/255f,78/255f,1));
            e.SetMaterialParameter("EmissiveColor",hit && (i+.5f)*.25f>ray.Distance?new Vector3(.51f,.17f,.15f):new Vector3(.57f,.45f,.18f));
        }
        Demo.Transform(Refs.RayHit).Translation=hit?ray.Point:new Vector3(0,-5,0);
        a-=MathF.PI/4;
        bool sphere=Physics.SphereCast(origin,.3f,new Vector3(MathF.Sin(a),0,-MathF.Cos(a)),8,out var cast,filter);
        if(sphere)SphereHits++;
        Demo.Transform(Refs.Ghost).Translation=sphere?cast.Point:new Vector3(0,-5,0);
        var overlaps=Physics.OverlapSphere(new Vector3(0,0,-2),1.5f);
        var inside=new HashSet<ulong>();foreach(var e in overlaps)inside.Add(e.ID);
        foreach(var id in Refs.Targets){var e=new Entity(id);if(inside.Contains(id)){e.SetMaterialParameter("BaseColor",Demo.Green);OverlapHits++;}else e.ClearMaterialParameter("BaseColor");}
        QueryFrames++;
        Demo.Report(ID,"QueryFrames",QueryFrames);Demo.Report(ID,"RayHits",RayHits);Demo.Report(ID,"SphereHits",SphereHits);
    }
}

public class Events : Entity
{
    // The 2 m visual box reaches the floor. Its trigger uses the upper band
    // (y = 1.6..2.0), allowing real Exit events before balls rest on the floor.
    public int EnterCount, ExitCount;
    readonly Queue<string> recent=new();
    float flash;
    void Event(string phase,Entity other)
    {
        var line=$"Trigger {phase}: ball {other.ID}";Log.Info(line);recent.Enqueue(line);while(recent.Count>5)recent.Dequeue();flash=.2f;
        var screen=new Entity(90).GetComponent<UIScreenComponent>();
        var text=screen?.Root?.Find("Events/Log")?.As<UIText>();if(text!=null)text.Text=string.Join("\n",recent);
    }
    protected override void OnTriggerEnter(Entity other){EnterCount++;Event("Enter",other);Demo.Report(ID,"EnterCount",EnterCount);}
    protected override void OnTriggerExit(Entity other){ExitCount++;Event("Exit",other);Demo.Report(ID,"ExitCount",ExitCount);}
    protected override void OnUpdate(float dt){flash=MathF.Max(0,flash-dt);SetMaterialParameter("EmissiveIntensity",flash>0?1.8f:.6f);}
}

public class BallContacts : Release
{
    // Falling balls ignore each other so each drop passes the sensor and reaches the floor.
    protected override int ActiveLayer => 1;
    protected override void OnCollisionEnter(Collision c)=>Log.Info($"Contact Enter {ID} / {c.OtherEntity.ID}");
    protected override void OnCollisionExit(Collision c)=>Log.Info($"Contact Exit {ID} / {c.OtherEntity.ID}");
}

public class Patrol : Entity
{
    float age,vertical; int station,phase; bool manual;
    public int Reached20, Reached40, Blocked55, SmallSteps, HighStepsBlocked, Pushed;
    readonly float[] xs={-8,-4,1,4,7};
    float stationAge; int pushPhase;
    protected override void OnUpdate(float dt)
    {
        if(!manual)return;
        var p=GetComponent<TransformComponent>()!.Translation;
        Demo.AimCamera(Refs.CharacterCamera,p+new Vector3(0,3,6),p+new Vector3(0,.9f,0));
    }
    protected override void OnFixedUpdate(float dt)
    {
        age+=dt;
        var cc=GetComponent<CharacterControllerComponent>()!;var t=GetComponent<TransformComponent>()!;
        float x=(Input.IsKeyPressed(KeyCode.D)?1:0)-(Input.IsKeyPressed(KeyCode.A)?1:0),z=(Input.IsKeyPressed(KeyCode.S)?1:0)-(Input.IsKeyPressed(KeyCode.W)?1:0);
        bool input=x!=0 || z!=0 || Input.IsKeyPressed(KeyCode.Space);if(input)manual=true;
        if(cc.IsGrounded)vertical=Input.IsKeyPressed(KeyCode.Space)?6:-1;else vertical-=9.81f*dt;
        if(!manual)
        {
            var p=t.Translation;
            if(station<5)
            {
                if(phase==0){x=0;z=Math.Clamp((4.6f-p.Z)*3,-1,1);if(MathF.Abs(4.6f-p.Z)<.08f)phase=4;}
                else if(phase==4){x=Math.Clamp((xs[station]-p.X)*3,-1,1);z=0;if(MathF.Abs(xs[station]-p.X)<.08f)phase=5;}
                else if(phase==5){x=0;z=-1;if(p.Z<=3){phase=1;stationAge=0;}}
                else if(phase==1)
                {
                    stationAge+=dt;x=0;z=-1;
                    if(station==0 && p.Y>1.15f)Reached20=1;
                    if(station==1 && p.Y>2.05f)Reached40=1;
                    if(station==2 && stationAge>4 && p.Y<1.0f && p.Z>-.8f)Blocked55=1;
                    if(station==3 && p.Y>1.05f)SmallSteps=1;
                    if(station==4 && stationAge>4 && p.Y<.5f)HighStepsBlocked=1;
                    float endZ=station==0?-3.65f:station==1?-3.35f:station==3?-2.9f:-5;
                    if(p.Z<endZ || stationAge>5){phase=2;}
                }
                else{x=0;z=1;if(p.Z>=4.6f){station++;phase=0;}}
            }
            else
            {
                if(pushPhase==0){x=Math.Clamp((-2-p.X)*3,-1,1);z=Math.Clamp((4.6f-p.Z)*3,-1,1);if(MathF.Abs(-2-p.X)<.08f)pushPhase=1;}
                else if(pushPhase==1){x=0;z=-1;if(p.Z<=3)pushPhase=2;}
                else{x=1;z=0;if(Demo.Transform(Refs.PushBox).Translation.X>=1.98f){Pushed=1;pushPhase=3;}}
                if(pushPhase==3){x=0;z=0;}

            }
        }
        cc.Move(new Vector3(x*2.2f*dt,vertical*dt,z*2.2f*dt));
        Demo.Report(ID,"Reached20",Reached20);Demo.Report(ID,"Reached40",Reached40);Demo.Report(ID,"Blocked55",Blocked55);Demo.Report(ID,"SmallSteps",SmallSteps);Demo.Report(ID,"HighStepsBlocked",HighStepsBlocked);Demo.Report(ID,"Pushed",Pushed);
    }
}

public class Swing : Entity
{
    float age;bool fired;
    protected override void OnFixedUpdate(float dt){age+=dt;if(!fired && age>=.5f){fired=true;GetComponent<RigidBodyComponent>()!.AddForce(new Vector3(1.5f,0,0),ForceMode.Impulse);}}
}
public class DoorPush : Entity
{
    float age;bool fired;
    protected override void OnFixedUpdate(float dt){age+=dt;if(!fired && age>=.5f){fired=true;GetComponent<RigidBodyComponent>()!.AddTorque(new Vector3(0,.8f,0),ForceMode.Impulse);}}
}
public class Tumble : Entity
{
    float age;bool fired,impulse;
    protected override void OnFixedUpdate(float dt){age+=dt;if(!fired && age>=.5f){fired=true;GetComponent<RagdollComponent>()!.Simulate();Demo.Report(ID,"Released",1);}
        // Simulate rebuilds the kinematic actors as an articulation on the next physics step.
        else if(fired && !impulse){impulse=true;GetComponent<RagdollComponent>()!.AddForce("Pelvis",new Vector3(0,0,90),ForceMode.Impulse);}
        if(fired){var p=GetComponent<RagdollComponent>()!.GetBodyPosition("Pelvis");Demo.Report(ID,"PelvisY",p.Y);Demo.Report(ID,"PelvisZ",p.Z);}}
}
// Capture coincident body anchors before restoring the authored 60 degree release pose.
// The native JointComponent exposes one shared world frame, rather than separate local anchors.
public class PendulumMotion : Entity
{
    protected override void OnCreate()
    {
        var t=GetComponent<TransformComponent>()!;var start=t.Translation;
        var anchor=Demo.Transform(Refs.PendulumAnchor).Translation;
        t.Translation=anchor;
        Demo.Transform(Refs.Distance).Translation=anchor+new Vector3(0,.00001f,0);
        _=GetComponent<RigidBodyComponent>()!.IsSleeping;
        t.Translation=start;
    }
    protected override void OnUpdate(float dt)
    {
        var top=Demo.Transform(Refs.PendulumAnchor).Translation;
        var p=GetComponent<TransformComponent>()!.Translation;
        var d=p+top*-1;float length=MathF.Sqrt(d.X*d.X+d.Y*d.Y+d.Z*d.Z);
        var rope=Demo.Transform(Refs.Rope);rope.Translation=(p+top)*.5f;
        rope.Rotation=new Vector3(MathF.Asin(d.Z/length),0,-MathF.Atan2(d.X,d.Y));
        Demo.Report(ID,"RopeLength",length);
    }
}
public class Driver : Entity
{
    float age;bool manual;
    protected override void OnUpdate(float dt)
    {
        if(!manual)return;
        var t=GetComponent<TransformComponent>()!;
        var p=t.Translation;
        var forward=new Vector3(MathF.Sin(t.Rotation.Y),0,MathF.Cos(t.Rotation.Y));
        Demo.AimCamera(Refs.VehicleCamera,p+forward*-7+new Vector3(0,2.5f,0),p+forward*6);
    }
    protected override void OnFixedUpdate(float dt)
    {
        age+=dt;var car=GetComponent<VehicleComponent>()!;
        bool w=Input.IsKeyPressed(KeyCode.W),s=Input.IsKeyPressed(KeyCode.S),a=Input.IsKeyPressed(KeyCode.A),d=Input.IsKeyPressed(KeyCode.D);
        bool input=w||s||a||d;
        if(input)manual=true;
        car.Throttle=s?0:w?1:manual?0:.7f;car.Brake=s?1:0;car.Steer=(d?1:0)-(a?1:0);if(!manual && age>4)car.Steer=-.4f;
        Demo.Report(ID,"Throttle",car.Throttle);Demo.Report(ID,"Gear",car.CurrentGear);
    }
}
// Repeat the friction demonstration so the slippery cube stays visible during long play sessions.
public class IceLoop : Entity
{
    float age;
    Vector3 start, rotation;
    protected override void OnCreate()
    {
        var t=GetComponent<TransformComponent>()!;
        start=t.Translation;rotation=t.Rotation;
    }
    protected override void OnFixedUpdate(float dt)
    {
        age+=dt;
        if(age<9)return;
        age-=9;
        var t=GetComponent<TransformComponent>()!;
        var body=GetComponent<RigidBodyComponent>()!;
        t.Translation=start;t.Rotation=rotation;
        body.LinearVelocity=new Vector3(0,0,0);
        body.AngularVelocity=new Vector3(0,0,0);
        body.WakeUp();
    }
}
public class BounceWatch : Entity
{
    public int Bounces;bool descending;
    protected override void OnFixedUpdate(float dt)
    {
        float v=GetComponent<RigidBodyComponent>()!.LinearVelocity.Y;
        if(v<-.3f)descending=true;
        if(descending && v>.3f){Bounces++;descending=false;Demo.Report(ID,"Bounces",Bounces);}
    }
}
public class SleepWatch : Entity
{
    protected override void OnUpdate(float dt)=>Demo.Report(ID,"Sleeping",GetComponent<RigidBodyComponent>()!.IsSleeping?1:0);
}
