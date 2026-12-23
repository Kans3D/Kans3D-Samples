using Kans;
namespace Arcade;

public sealed class Beacon : Script
{
    protected override void OnEnable() => Entity.TriggerEnter += Cross;
    protected override void OnDisable() => Entity.TriggerEnter -= Cross;
    void Cross(Entity other) => other.GetComponent<Run>()?.SavePoint(Transform.Position.Z);
}
