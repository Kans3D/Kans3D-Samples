using Kans;
namespace Arcade;

public sealed class Pickup : Script
{
    protected override void OnEnable() => Entity.TriggerEnter += Collect;
    protected override void OnDisable() => Entity.TriggerEnter -= Collect;

    void Collect(Entity other)
    {
        if (!other.TryGetComponent<Sparkles>(out var feedback)) return;
        Services.Get<Records>().Gold++;
        feedback.Collect();
        Entity.Destroy();
    }
}
