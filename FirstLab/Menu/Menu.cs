namespace FirstLab.Menu;

public class Menu
{
    private readonly List<MenuItem> _menuItems;

    private Menu(List<MenuItem> menuItems)
    {
        _menuItems = menuItems;
    }

    public static Menu Create()
    {
        var menuItems = new List<MenuItem>
        {
            new PrintAllMeasurementsItem(),
            new ExitItem()
        };

        return new Menu(menuItems);
    }

    public void Print()
    {
        Console.WriteLine();
        Console.WriteLine("=-=-=-=-=-=- Меню -=-=-=-=-=-=");

        for (var i = 0; i < _menuItems.Count; i++)
        {
            Console.WriteLine($"{i + 1}. {_menuItems[i].Text}");
        }

        Console.WriteLine("-=-=-=-=-=-=-=-=-=-=-=-=-=-=-");
    }

    public void Select()
    {
        Console.Write("Выберите пункт: ");
        var input = Console.ReadLine();

        if (!int.TryParse(input, out var selectedNumber))
        {
            Console.WriteLine("Введите номер пункта.");
            return;
        }

        var index = selectedNumber - 1;

        if (index < 0 || index >= _menuItems.Count)
        {
            Console.WriteLine("Такого пункта нет.");
            return;
        }

        _menuItems[index].Run();
    }
}
