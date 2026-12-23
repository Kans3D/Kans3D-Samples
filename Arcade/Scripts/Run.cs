using Kans;
namespace Arcade;

public sealed class Run : Script
{
    public UIScreenComponent Screen = null!;
    public bool Moving { get; private set; }
    [Range(0, 10), Tooltip("Fall penalty in seconds")] public int Penalty = 2;
    const int countdown = 3;
    const double tickSeconds = 1, savedSeconds = .8, recoverySeconds = .65, holdSeconds = .9;
    const float brakeSeconds = 1.35f;
    Vector3 spawn;
    Records score = null!;
    Rigidbody body = null!;
    Sparkles feedback = null!;
    UIWidget badge = null!;
    UIText callout = null!;

    void Announce(string message)
    {
        callout.Text = message;
        badge.Visible = message.Length > 0;
    }

    protected override async void Start()
    {
        score = Services.Get<Records>();
        body = GetComponent<Rigidbody>()!;
        feedback = GetComponent<Sparkles>()!;
        var page = Screen.Root!.Find("Page")!;
        badge = page.Find("Badge")!;
        callout = page.Find("Callout")!.As<UIText>()!;
        score.Gold = score.Falls = 0;
        score.TimeTaken = 0;
        spawn = Transform.Position;
        for (int count = countdown; count > 0; count--)
        {
            Announce(count.ToString());
            await Wait.Seconds(tickSeconds);
        }
        Announce("");
        Moving = true;
    }

    protected override void FixedUpdate()
    {
        if (Moving) score.TimeTaken += Time.DeltaTime;
    }

    public void SavePoint(float z)
    {
        spawn = new Vector3(0, .65f, z - 1);
        feedback.Save();
        Announce("SAVED");
        After(savedSeconds, () => { if (Moving) Announce(""); });
    }

    public async void Recover()
    {
        if (!Moving) return;
        Moving = false;
        feedback.Fall();
        score.Falls++;
        score.TimeTaken += Penalty;
        Announce($"+{Penalty} s");
        body.Type = RigidbodyType.Kinematic;
        await Wait.Seconds(recoverySeconds);
        body.MovePosition(spawn);
        await Wait.FixedUpdate();
        await Wait.FixedUpdate();
        body.Type = RigidbodyType.Dynamic;
        body.LinearVelocity = body.AngularVelocity = default;
        Announce("");
        Moving = true;
    }

    public async void Complete()
    {
        if (!Moving) return;
        Moving = false;
        score.Finish();
        feedback.Finish();
        Announce("FINISH");
        float speed = -body.LinearVelocity.Z;
        for (float remaining = brakeSeconds; remaining > 0; remaining -= Time.DeltaTime)
        {
            body.LinearVelocity = new Vector3(0, body.LinearVelocity.Y, -speed * remaining / brakeSeconds);
            await Wait.FixedUpdate();
        }
        body.LinearVelocity = body.AngularVelocity = default;
        body.Type = RigidbodyType.Kinematic;
        await Wait.Seconds(holdSeconds);
        Log.Info($"Finish {score.TimeTaken:F2} gold {score.Gold} falls {score.Falls}");
        Transition.Open(Screen, "Results");
    }
}
