using FirstLab;
using FirstLab.Models;

namespace FirstLab.Tests;

public class PressureParserTests
{
    [Fact]
    public void Parse_ValidMeasureLine_ReturnsBaseMeasurement()
    {
        var result = PressureParser.Parse("measure 01.02.2024 750.5 760");

        Assert.Equal(typeof(PressureMeasurement), result.GetType());
        Assert.Equal(new DateTime(2024, 2, 1), result.DateMeasure);
        Assert.Equal(750.5, result.Height);
        Assert.Equal(760, result.Value);
    }

    [Fact]
    public void Parse_ValidStationLine_ReturnsStationMeasurementWithAllFields()
    {
        var result = PressureParser.Parse("station 02.01.2024 100.2 761 Pulkovo 59.8 30.2 true");

        var station = Assert.IsType<StationPressureMeasurement>(result);
        Assert.Equal("Pulkovo", station.StationName);
        Assert.Equal(59.8, station.Latitude);
        Assert.Equal(30.2, station.Longitude);
        Assert.True(station.IsAutomatic);
        Assert.Equal(761, station.Value);
    }

    [Theory]
    [InlineData("MEASURE 01.01.2024 1 1")]
    [InlineData("  measure   01.01.2024    1    1  ")]
    [InlineData("\tmeasure\t01.01.2024\t1\t1")]
    public void Parse_CaseAndWhitespaceVariations_AreAccepted(string line)
    {
        var result = PressureParser.Parse(line);

        Assert.Equal(new DateTime(2024, 1, 1), result.DateMeasure);
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("   ")]
    public void Parse_EmptyInput_ThrowsArgumentException(string? line)
    {
        Assert.ThrowsAny<ArgumentException>(() => PressureParser.Parse(line!));
    }

    [Theory]
    [InlineData("measure")]
    [InlineData("measure 01.01.2024")]
    [InlineData("measure 01.01.2024 1")]
    [InlineData("measure 01.01.2024 1 1 extra")]
    [InlineData("station 01.01.2024 1 1 Name 1 1")]
    [InlineData("station 01.01.2024 1 1 Name 1 1 true extra")]
    public void Parse_WrongNumberOfParts_ThrowsFormatException(string line)
    {
        Assert.Throws<FormatException>(() => PressureParser.Parse(line));
    }

    [Theory]
    [InlineData("unknown 01.01.2024 1 1")]
    [InlineData("01.01.2024 1 1 1")]
    public void Parse_UnknownType_ThrowsFormatException(string line)
    {
        var ex = Assert.Throws<FormatException>(() => PressureParser.Parse(line));

        Assert.Contains("тип", ex.Message, StringComparison.OrdinalIgnoreCase);
    }

    [Theory]
    [InlineData("measure 2024-01-01 1 1")]
    [InlineData("measure 31.02.2024 1 1")]
    [InlineData("measure 99.99.9999 1 1")]
    [InlineData("measure abc 1 1")]
    public void Parse_InvalidDate_ThrowsFormatException(string line)
    {
        var ex = Assert.Throws<FormatException>(() => PressureParser.Parse(line));

        Assert.Contains("date", ex.Message, StringComparison.OrdinalIgnoreCase);
    }

    [Theory]
    [InlineData("measure 01.01.2024 abc 1")]
    [InlineData("measure 01.01.2024 1,5,5 1")]
    [InlineData("measure 01.01.2024 NaN 1")]
    [InlineData("measure 01.01.2024 Infinity 1")]
    public void Parse_InvalidHeight_ThrowsFormatException(string line)
    {
        var ex = Assert.Throws<FormatException>(() => PressureParser.Parse(line));

        Assert.Contains("height", ex.Message, StringComparison.OrdinalIgnoreCase);
    }

    [Theory]
    [InlineData("measure 01.01.2024 1 abc")]
    [InlineData("measure 01.01.2024 1 7.5")]
    [InlineData("measure 01.01.2024 1 99999999999")]
    public void Parse_InvalidValue_ThrowsFormatException(string line)
    {
        var ex = Assert.Throws<FormatException>(() => PressureParser.Parse(line));

        Assert.Contains("pressure", ex.Message, StringComparison.OrdinalIgnoreCase);
    }

    [Theory]
    [InlineData("station 01.01.2024 1 1 Name abc 30 true", "latitude")]
    [InlineData("station 01.01.2024 1 1 Name 59 abc true", "longitude")]
    [InlineData("station 01.01.2024 1 1 Name 59 30 maybe", "isAutomatic")]
    public void Parse_InvalidStationField_ThrowsFormatExceptionNamingTheField(string line, string field)
    {
        var ex = Assert.Throws<FormatException>(() => PressureParser.Parse(line));

        Assert.Contains(field, ex.Message);
    }

    [Fact]
    public void Parse_DecimalSeparatorIsDot_RegardlessOfCurrentCulture()
    {
        var previous = Thread.CurrentThread.CurrentCulture;
        Thread.CurrentThread.CurrentCulture = new System.Globalization.CultureInfo("ru-RU");
        try
        {
            var result = PressureParser.Parse("measure 01.01.2024 12.5 1");

            Assert.Equal(12.5, result.Height);
        }
        finally
        {
            Thread.CurrentThread.CurrentCulture = previous;
        }
    }
}
