using Kans;
namespace Arcade;

public sealed class Dashboard : Script
{
    readonly InputAction pause = new InputAction("Pause").Bind(KeyCode.Escape).Bind(GamepadButton.Start);
    readonly InputAction mute = new InputAction("Sound").Bind(KeyCode.M).Bind(GamepadButton.Y);
    UIText score = null!;

    UIWidget panel = null!, title = null!, resume = null!;
    Records records = null!;
    int previous = -1;
    protected override void Start()
    {
        records = Services.Get<Records>();
        var root = GetComponent<UIScreenComponent>()!.Root!.Find("Page")!;
        panel = root.Find("PausePanel")!;
        title = root.Find("PauseTitle")!;
        resume = root.Find("Resume")!;
        score = root.Find("Score")!.As<UIText>()!;
    }

    protected override void Update()
    {
        bool togglePause = pause.Pressed;
        bool toggleMute = mute.Pressed;
        if (togglePause)
        {
            Time.TimeScale = Time.TimeScale == 0 ? 1 : 0;
            panel.Visible = title.Visible = resume.Visible = Time.TimeScale == 0;
        }
        if (toggleMute)
        {
            records.Silent = !records.Silent;
            AudioBus.SetMuted(Sparkles.Bus, records.Silent);
        }
        int tick = (int)(records.TimeTaken * 10);
        if (tick == previous && !togglePause && !toggleMute) return;
        previous = tick;
        score.Text = $"{records.TimeTaken:000.0} s    /    {records.Gold} GOLD" + (records.Silent ? "    MUTE" : "");
    }

    protected override void OnDestroy() => Time.TimeScale = 1;
}
