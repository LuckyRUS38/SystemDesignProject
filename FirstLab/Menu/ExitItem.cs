namespace FirstLab.Menu;

public class ExitItem : MenuItem
{
    public ExitItem()
        : base("Выйти")
    {
    }

    public override void Run()
    {
        Environment.Exit(0);
    }
}
