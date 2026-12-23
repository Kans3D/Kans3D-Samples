using System;
using Kans;
namespace Arcade;

public sealed class Finish : Script
{
    protected override void OnEnable() => Entity.TriggerEnter += Cross;
    protected override void OnDisable() => Entity.TriggerEnter -= Cross;
    void Cross(Entity other) => other.GetComponent<Run>()?.Complete();
}
