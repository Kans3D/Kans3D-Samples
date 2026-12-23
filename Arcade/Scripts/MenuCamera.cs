using Kans;
namespace Arcade;

public sealed class MenuCamera : Script
{
    Camera camera = null!;
    Vector3 origin;

    protected override void Start()
    {
        camera = GetComponent<Camera>()!;
        origin = Transform.Position;
    }

    protected override void LateUpdate()
    {
        float aspect = camera.AspectRatio;
        Transform.Position = new Vector3(origin.X * System.Math.Min(1, aspect / 1.65f), origin.Y, origin.Z);
    }
}
