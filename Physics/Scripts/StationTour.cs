using System;
using Kans;
namespace PhysicsSample;

public sealed class StationTour : Script
{
    public Transform PushBox = null!;
    enum Leg { Return, Align, Approach, Climb, Retreat, Push, Done }
    readonly float[] lanes = { -8, -4, 1, 4, 7, -2 };
    readonly float[] ends = { -3.65f, -3.35f, -5, -2.9f, -5 };
    Leg leg;
    internal int Station { get; private set; }
    internal float ClimbTime { get; private set; }
    internal bool Climbing => leg == Leg.Climb;
    internal bool Finished => leg == Leg.Done;

    static float Approach(float distance) => Math.Clamp(distance * 3, -1, 1);

    internal Vector2 Direction(Vector3 p)
    {
        float dx = lanes[Station] - p.X;
        float dz = 4.6f - p.Z;
        switch (leg)
        {
            case Leg.Return:
                if (MathF.Abs(dz) < .08f) leg = Leg.Align;
                return new Vector2(0, Approach(dz));
            case Leg.Align:
                if (MathF.Abs(dx) < .08f) leg = Leg.Approach;
                return new Vector2(Approach(dx), Station == ends.Length ? Approach(dz) : 0);
            case Leg.Approach:
                if (p.Z <= 3)
                {
                    leg = Station == ends.Length ? Leg.Push : Leg.Climb;
                    ClimbTime = 0;
                }
                return new Vector2(0, -1);
            case Leg.Climb:
                ClimbTime += Time.DeltaTime;
                if (p.Z < ends[Station] || ClimbTime > 5) leg = Leg.Retreat;
                return new Vector2(0, -1);
            case Leg.Retreat:
                if (p.Z >= 4.6f)
                {
                    Station++;
                    leg = Station == ends.Length ? Leg.Align : Leg.Return;
                }
                return new Vector2(0, 1);
            case Leg.Push:
                if (PushBox.Position.X < 1.98f) return new Vector2(1, 0);
                leg = Leg.Done;
                return default;
            default:
                return default;
        }
    }
}
