using FirstLab;
using FirstLab.Models;

namespace FirstLab.Tests;

public class MeasurementBatchLoaderTests
{
    [Fact]
    public void ParseText_ValidLines_ReturnsAllMeasurementsWithoutErrors()
    {
        var text = "measure 01.01.2024 1 1\nstation 02.01.2024 2 2 Pulkovo 59 30 false";

        var result = MeasurementBatchLoader.ParseText(text);

        Assert.Equal(2, result.Measurements.Count);
        Assert.Empty(result.Errors);
        Assert.IsType<PressureMeasurement>(result.Measurements[0]);
        Assert.IsType<StationPressureMeasurement>(result.Measurements[1]);
    }

    [Fact]
    public void ParseText_EmptyText_ReturnsEmptyResult()
    {
        var result = MeasurementBatchLoader.ParseText(string.Empty);

        Assert.Empty(result.Measurements);
        Assert.Empty(result.Errors);
    }

    [Fact]
    public void ParseText_BlankLinesAndComments_AreSkipped()
    {
        var text = "# comment\n\n   \nmeasure 01.01.2024 1 1\n  # indented comment";

        var result = MeasurementBatchLoader.ParseText(text);

        Assert.Single(result.Measurements);
        Assert.Empty(result.Errors);
    }

    [Fact]
    public void ParseText_WindowsLineEndings_AreHandled()
    {
        var text = "measure 01.01.2024 1 1\r\nmeasure 02.01.2024 2 2\r\n";

        var result = MeasurementBatchLoader.ParseText(text);

        Assert.Equal(2, result.Measurements.Count);
        Assert.Empty(result.Errors);
    }

    [Fact]
    public void ParseText_InvalidLineInTheMiddle_IsReportedAndOthersStillParsed()
    {
        var text = "measure 01.01.2024 1 1\nbroken line here\nmeasure 03.01.2024 3 3";

        var result = MeasurementBatchLoader.ParseText(text);

        Assert.Equal(2, result.Measurements.Count);
        var error = Assert.Single(result.Errors);
        Assert.StartsWith("Строка 2:", error);
    }

    [Fact]
    public void ParseText_AllLinesInvalid_ReturnsOnlyErrors()
    {
        var result = MeasurementBatchLoader.ParseText("x\ny\nz");

        Assert.Empty(result.Measurements);
        Assert.Equal(3, result.Errors.Count);
    }

    [Fact]
    public void ParseFile_ExistingFile_ParsesContent()
    {
        var path = Path.GetTempFileName();
        try
        {
            File.WriteAllText(path, "measure 01.01.2024 1 1\nstation 99.99.9999 broken\n");

            var result = MeasurementBatchLoader.ParseFile(path);

            Assert.Single(result.Measurements);
            Assert.Single(result.Errors);
        }
        finally
        {
            File.Delete(path);
        }
    }

    [Fact]
    public void ParseFile_MissingFile_ThrowsFileNotFoundException()
    {
        var path = Path.Combine(Path.GetTempPath(), Guid.NewGuid() + ".txt");

        Assert.Throws<FileNotFoundException>(() => MeasurementBatchLoader.ParseFile(path));
    }
}
