namespace Project.V12.Lib.Models
{
/// <summary>Один столбец диаграммы: подпись и числовое значение.</summary>
public sealed class ChartPoint
{
    public ChartPoint()
    {
    }

    public ChartPoint(string label, double value)
    {
        Label = label;
        Value = value;
    }

    public string Label { get; set; } = string.Empty;
    public double Value { get; set; }
}
}
