namespace FirstLab.Menu;

public class PrintAllMeasurementsItem : MenuItem
{
    public PrintAllMeasurementsItem()
        : base("Вывести все измерения")
    {
    }

    public override void Run()
    {
        Program.PrintAllMeasurements();
    }
}
