namespace FirstLab.Menu;

public class MenuItem
{
    public string Name { get; }
    public virtual void Run() {}

    public MenuItem(string text)
    {
        Name = text;
    }
}