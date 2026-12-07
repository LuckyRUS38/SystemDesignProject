namespace FirstLab.Menu;

public class LoadFileItem : MenuItem
{
    public LoadFileItem()
        : base("Загрузить измерения из файла")
    {
    }

    public override void Run()
    {
        Console.Write("Введите путь к файлу: ");
        var path = Console.ReadLine();

        if (!string.IsNullOrWhiteSpace(path))
        {
            Program.HandleFileInput($"/file {path}");
        }
    }
}
