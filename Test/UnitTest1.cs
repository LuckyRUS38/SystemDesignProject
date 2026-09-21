namespace Test;

public class UnitTest1
{
    [Fact]
    public void InvertFill_PaintsConnectedNeighborsWithSameSymbol()
    {
        char[][] grid = new char[][]
        {
            new char[] { '#', '#', '.' },
            new char[] { '#', '#', '.' },
            new char[] { '.', '.', '.' },
        };
        
        char[][] result = FloodFill.InvertFill(grid, 0, 0);
        
        char[][] expected = new char[][]
        {
            new char[] { '.', '.', '.' },
            new char[] { '.', '.', '.' },
            new char[] { '.', '.', '.' },
        };
 
        Assert.Equal(expected, result);
    }
}
}