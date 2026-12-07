namespace FirstLab.Menu;

public class LoadBatchItem : MenuItem
{
    public LoadBatchItem()
        : base("Ввести несколько измерений")
    {
    }

    public override void Run()
    {
        Program.HandleBatchInput();
    }
}
