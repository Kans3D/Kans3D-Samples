using System;
using Kans;
namespace Arcade;

public sealed class Records : GameService
{
    public int Gold { get; set; }
    public int Falls { get; set; }
    public double TimeTaken { get; set; }
    public double Best { get; private set; }
    public bool NewBest { get; private set; }
    public bool Silent { get; set; }

    static string fileName => System.IO.Path.Combine(
        Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "SkySkip", "best.txt");

    protected override void Awake()
    {
        try
        {
            if (System.IO.File.Exists(fileName))
                Best = double.Parse(System.IO.File.ReadAllText(fileName), System.Globalization.CultureInfo.InvariantCulture);
        }
        catch (Exception error) { Log.Warn(error.Message); }
    }

    public void Finish()
    {
        NewBest = Best <= 0 || TimeTaken < Best;
        if (!NewBest) return;
        Best = TimeTaken;
        try
        {
            System.IO.Directory.CreateDirectory(System.IO.Path.GetDirectoryName(fileName)!);
            System.IO.File.WriteAllText(fileName, Best.ToString(System.Globalization.CultureInfo.InvariantCulture));
        }
        catch (Exception error) { Log.Warn(error.Message); }
    }
}
