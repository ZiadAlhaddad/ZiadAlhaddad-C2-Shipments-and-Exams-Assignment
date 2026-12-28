using System.Text;
using BenchmarkDotNet.Attributes;
using BenchmarkDotNet.Running;

BenchmarkRunner.Run<ShipmentListBenchmarks>();

[MemoryDiagnoser]
public class ShipmentListBenchmarks
{
    private const string ShipmentLine =
        "SH-1001 | Ahmed Mostafa | Berlin to Cairo | Delivered Late";

    [Params(10, 100, 1000)]
    public int LineCount { get; set; }

    [Benchmark(Baseline = true)]
    public string StringConcat()
    {
        string result = "";

        for (int i = 0; i < LineCount; i++)
        {
            result += ShipmentLine + Environment.NewLine;
        }

        return result;
    }

    [Benchmark]
    public string Builder()
    {
        StringBuilder builder = new StringBuilder();

        for (int i = 0; i < LineCount; i++)
        {
            builder.AppendLine(ShipmentLine);
        }

        return builder.ToString();
    }

    [Benchmark]
    public string BuilderWithCapacity()
    {
        int lineLength =
            ShipmentLine.Length + Environment.NewLine.Length;

        int totalCapacity = LineCount * lineLength;
        StringBuilder builder = new StringBuilder(totalCapacity);

        for (int i = 0; i < LineCount; i++)
        {
            builder.AppendLine(ShipmentLine);
        }

        return builder.ToString();
    }
}
