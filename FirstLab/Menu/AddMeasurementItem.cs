namespace FirstLab.Menu;

public class AddMeasurementItem : MenuItem
{
    public AddMeasurementItem()
        : base("Добавить одно измерение")
    {
    }

    public override void Run()
    {
        Console.WriteLine("Введите измерение:");
        var input = Console.ReadLine();

        if (!string.IsNullOrWhiteSpace(input))
        {
            Program.HandleSingleLine(input);
        }
    }
}
