namespace FirstLab.Menu;

public abstract class MenuItem
{
    public string Text { get; }

    protected MenuItem(string text)
    {
        Text = text;
    }

    public abstract void Run();
}
