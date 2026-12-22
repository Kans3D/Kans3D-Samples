using System;
using Kans;
namespace PhysicsSample;

// Scene switching for every scene of the sample: Esc returns to the hub and Left/Right step to the
// previous or next scene; in the hub the number keys open the scenes listed on its panel.
public abstract class SceneNavigator : Entity
{
    // Left/Right order; the first entry is the hub.
    static readonly string[] Order = { "Hub", "RigidBodies", "Queries", "CharacterController", "Joints", "Ragdoll", "Vehicle", "Fields" };
    // Number key 1, 2, ... in the hub.
    static readonly string[] NumberKeys = { "RigidBodies", "Queries", "CharacterController", "Joints", "Ragdoll", "Vehicle", "Fields", "Hub" };
    static readonly KeyCode[] Keys = { KeyCode.Escape, KeyCode.Left, KeyCode.Right, KeyCode.D1, KeyCode.D2, KeyCode.D3,
                                       KeyCode.D4, KeyCode.D5, KeyCode.D6, KeyCode.D7, KeyCode.D8 };
    readonly bool[] held = new bool[Keys.Length];
    protected abstract int Current { get; }
    static string Path(string scene) => "assets/scenes/" + scene + ".kans";
    // A key still held from the scene that loaded this one must be released before it acts again.
    protected override void OnCreate()
    {
        for (int i = 0; i < Keys.Length; ++i)
            held[i] = Input.IsKeyPressed(Keys[i]);
    }
    bool Pressed(int i)
    {
        bool now = Input.IsKeyPressed(Keys[i]), edge = now && !held[i];
        held[i] = now;
        return edge;
    }
    protected override void OnUpdate(float dt)
    {
        string? next = null;
        if (Pressed(0)) next = Order[0];
        if (Pressed(1)) next = Order[(Current + Order.Length - 1) % Order.Length];
        if (Pressed(2)) next = Order[(Current + 1) % Order.Length];
        for (int k = 0; k < 8; ++k)
            if (Pressed(3 + k) && Current == 0 && k < NumberKeys.Length) next = NumberKeys[k];
        if (next != null && next != Order[Current]) SceneManager.Load(Path(next));
    }
}
public class NavHub : SceneNavigator { protected override int Current => 0; }
public class NavRigidBodies : SceneNavigator { protected override int Current => 1; }
public class NavQueries : SceneNavigator { protected override int Current => 2; }
public class NavCharacterController : SceneNavigator { protected override int Current => 3; }
public class NavJoints : SceneNavigator { protected override int Current => 4; }
public class NavRagdoll : SceneNavigator { protected override int Current => 5; }
public class NavVehicle : SceneNavigator { protected override int Current => 6; }
public class NavFields : SceneNavigator { protected override int Current => 7; }

// Right-drag orbits the main camera about the point it looks at, the wheel zooms and F returns to the
// authored pose. Without input the camera keeps its authored pose.
public class OrbitCamera : Entity
{
    Vector3 homePosition, homeRotation, pivot;
    float homeDistance, distance, pitch, yaw;
    bool resetHeld;
    // The view direction of a pitch/yaw camera rotation, as Rotation = (pitch, yaw, 0) is authored.
    static Vector3 Forward(float p, float y) =>
        new(-MathF.Sin(y) * MathF.Cos(p), MathF.Sin(p), -MathF.Cos(y) * MathF.Cos(p));
    protected override void OnCreate()
    {
        var t = GetComponent<TransformComponent>()!;
        homePosition = t.Translation;
        homeRotation = t.Rotation;
        pitch = homeRotation.X;
        yaw = homeRotation.Y;
        var f = Forward(pitch, yaw);
        // Orbit about the point where the view meets the height of the demo stations (1 m).
        homeDistance = Math.Clamp(f.Y < -0.05f ? (homePosition.Y - 1) / -f.Y : 10, 2, 40);
        distance = homeDistance;
        pivot = homePosition + f * distance;
        resetHeld = Input.IsKeyPressed(KeyCode.F);
    }
    protected override void OnUpdate(float dt)
    {
        var t = GetComponent<TransformComponent>()!;
        bool reset = Input.IsKeyPressed(KeyCode.F);
        if (reset && !resetHeld)
        {
            pitch = homeRotation.X;
            yaw = homeRotation.Y;
            distance = homeDistance;
            t.Translation = homePosition;
            t.Rotation = homeRotation;
        }
        resetHeld = reset;
        bool changed = false;
        if (Input.IsMouseButtonPressed(MouseButton.Right))
        {
            var delta = Input.GetMouseDelta();
            if (delta.X != 0 || delta.Y != 0)
            {
                yaw -= delta.X * 0.005f;
                pitch = Math.Clamp(pitch - delta.Y * 0.005f, -1.45f, 1.2f);
                changed = true;
            }
        }
        var scroll = Input.GetMouseScroll();
        if (scroll.Y != 0)
        {
            distance = Math.Clamp(distance * MathF.Pow(0.9f, scroll.Y), 1, 80);
            changed = true;
        }
        if (!changed) return;
        // Stay above the floor: the camera height is pivot.Y - sin(pitch) * distance.
        pitch = MathF.Min(pitch, MathF.Asin(Math.Clamp((pivot.Y - 0.3f) / distance, -1f, 1f)));
        t.Translation = pivot + Forward(pitch, yaw) * -distance;
        t.Rotation = new Vector3(pitch, yaw, 0);
    }
}
