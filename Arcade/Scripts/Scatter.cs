using Kans;
namespace Arcade;

public sealed class Scatter : Script
{
    public Entity Pickup = null!;
    const float firstZ = -8, spacingMetres = 15;
    const int sections = 6;

    protected override void Start()
    {
        Pickup.Transform.Position = new Vector3(0, .9f, firstZ);
        for (int section = 0; section < sections; ++section)
        {
            float side = section % 2 == 0 ? 1 : -1;
            float[] lanes = { 0, 2.5f * side, 0, section == 2 ? 0 : -2.5f * side, 3 * side, 0, 0, 0 };
            // The authored prefab instance occupies the first slot.
            for (int i = section == 0 ? 1 : 0; i < lanes.Length; ++i)
            {
                float z = firstZ - (section * lanes.Length + i) * spacingMetres;
                Scene.Instantiate(Pickup, position: new Vector3(lanes[i], .9f, z));
            }
        }
    }
}
