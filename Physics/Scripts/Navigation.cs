using System;
using Kans;
namespace PhysicsSample;

public sealed class SceneNavigator : Script
{
    static readonly string[] scenes = { "Hub", "RigidBodies", "Queries", "CharacterController", "Joints", "Ragdoll", "Vehicle", "Fields" };
    static readonly string[] shortcuts = { "RigidBodies", "Queries", "CharacterController", "Joints", "Ragdoll", "Vehicle", "Fields", "Hub" };
    readonly InputAction home = new InputAction("Home").Bind(KeyCode.Escape);
    readonly InputAction previous = new InputAction("Previous").Bind(KeyCode.Left);
    readonly InputAction next = new InputAction("Next").Bind(KeyCode.Right);
    readonly InputAction[] select = Array.ConvertAll(shortcuts,
        name => new InputAction(name).Bind(KeyCode.D1 + Array.IndexOf(shortcuts, name)));

    protected override void Update()
    {
        int index = Array.IndexOf(scenes, SceneManager.Current.Name);
        if (index < 0) return;
        string target = scenes[index];
        if (home.Pressed) target = scenes[0];
        if (previous.Pressed) target = scenes[(index + scenes.Length - 1) % scenes.Length];
        if (next.Pressed) target = scenes[(index + 1) % scenes.Length];
        if (index == 0)
            foreach (var action in select)
                if (action.Pressed) target = action.Name;
        if (target != scenes[index]) SceneManager.Load($"assets/scenes/{target}.kans");
    }
}
