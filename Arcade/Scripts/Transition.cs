using Kans;
namespace Arcade;

public static class Transition
{
    public static async void Open(UIScreenComponent screen, string scene)
    {
        var root = screen.Root!;
        root.Find("Page")!.Visible = false;
        const double fadeSeconds = .14, minimumSeconds = .8;
        var caption = root.Find("Loading")!.As<UIText>()!;
        var bar = root.Find("Fill")!;
        var shade = root.Find("Shade")!;
        shade.Visible = true;
        double start = Time.UnscaledTime;
        while (Time.UnscaledTime - start < fadeSeconds)
        {
            shade.Opacity = (float)((Time.UnscaledTime - start) / fadeSeconds);
            await Wait.NextFrame();
        }
        shade.Opacity = 1;
        var track = root.Find("Track")!;
        track.Visible = true;
        bar.Visible = caption.Visible = true;

        var load = SceneManager.LoadAsync($"assets/scenes/{scene}.kans", false);
        double earliest = Time.UnscaledTime + minimumSeconds;
        int shown = -1;
        while (!load.IsReady && !load.IsDone)
        {
            int percent = (int)(load.Progress * 100);
            if (shown != percent)
            {
                shown = percent;
                caption.Text = $"LOADING    /    {percent}%";
                var size = track.Size;
                bar.Size = new Vector2(1 + (size.X - 1) * load.Progress, size.Y);
            }
            await Wait.NextFrame();
        }
        if (load.Error != null)
        {
            caption.Text = load.Error;
            return;
        }
        caption.Text = "READY    /    100%";
        bar.Size = track.Size;
        await Wait.Until(() => Time.UnscaledTime >= earliest);
        load.Activate();
    }
}
