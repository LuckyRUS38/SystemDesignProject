using FirstLab.Models;

namespace FirstLab.Tests;

public class PressureMeasurementTests
{
    private static readonly DateTime Date = new(2026, 9, 11);

    [Fact]
    public void ToString_BaseMeasurement_ContainsOnlyCommonFields()
    {
        var measurement = new PressureMeasurement(Date, 10, 760);

        var text = measurement.ToString();

        Assert.StartsWith("Pressure", text);
        Assert.Contains("Date: 11.09.2026", text);
        Assert.Contains("Value: 760", text);
        Assert.DoesNotContain("Latitude", text);
    }

    [Fact]
    public void ToString_StationMeasurementViaBaseReference_UsesOverriddenMembers()
    {
        PressureMeasurement measurement =
            new StationPressureMeasurement(Date, 10, 760, "Pulkovo", 59, 30, true);

        var text = measurement.ToString();

        Assert.Contains("Pressure from Station Pulkovo", text);
        Assert.Contains("Latitude:", text);
        Assert.Contains("Longitude:", text);
        Assert.Contains("IsAutomatic: True", text);
    }

    [Fact]
    public void Constructor_StationMeasurement_PassesCommonFieldsToBase()
    {
        var station = new StationPressureMeasurement(Date, 10.5, 760, "Pulkovo", 59, 30, false);

        Assert.Equal(Date, station.DateMeasure);
        Assert.Equal(10.5, station.Height);
        Assert.Equal(760, station.Value);
    }
}
