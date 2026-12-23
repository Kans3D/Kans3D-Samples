using Kans;
namespace Arcade;

public sealed class Results : Script
{
    readonly InputAction back = new InputAction("Menu").Bind(KeyCode.Escape).Bind(GamepadButton.B);

    protected override void Start()
    {
        var records = Services.Get<Records>();
        var page = GetComponent<UIScreenComponent>()!.Root!.Find("Page")!;
        page.Find("Summary")!.As<UIText>()!.Text =
            $"{records.TimeTaken:F2} s    /    {records.Gold} GOLD";
        page.Find("Record")!.As<UIText>()!.Text =
            $"{(records.NewBest ? "NEW BEST" : "BEST")}  {records.Best:F2} s     FALLS  {records.Falls}";
    }

    protected override void Update()
    {
        if (back.Pressed) GetComponent<FrontDesk>()!.Open("Menu");
    }
}
