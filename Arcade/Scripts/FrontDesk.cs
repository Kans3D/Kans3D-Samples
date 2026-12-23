using Kans;
namespace Arcade;

public sealed class FrontDesk : Script
{
    readonly InputAction start = new InputAction("Play").Bind(KeyCode.Enter).Bind(GamepadButton.A);
    bool loading;
    UIScreenComponent screen = null!;
    UIButton button = null!;

    protected override void Start()
    {
        screen = GetComponent<UIScreenComponent>()!;
        button = screen.Root!.Find("Page")!.Find("Launch")!.As<UIButton>()!;
        button.Clicked += Launch;
        button.Focus();
    }

    protected override void Update()
    {
        if (start.Pressed) Launch();
    }

    protected override void OnDestroy() => button.Clicked -= Launch;

    void Launch() => Open("Course");

    public void Open(string scene)
    {
        if (loading) return;
        loading = true;
        Transition.Open(screen, scene);
    }
}
