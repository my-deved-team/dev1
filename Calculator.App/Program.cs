using System.Globalization;
using System.Text;
using Calculator.Core;

Console.OutputEncoding = Encoding.UTF8;
var engine = new CalculatorEngine();
HEAD
Console.WriteLine("Калькулятор. Приклад: 8 - 1 (порожній рядок - вихід)");
conflict-demo

while (true)
{
    Console.Write("> ");
    var line = Console.ReadLine();
    if (string.IsNullOrWhiteSpace(line)) break;

    var parts = line.Replace(',', '.').Split(' ', StringSplitOptions.RemoveEmptyEntries);
    if (parts.Length != 3 || parts[1].Length != 1 ||
        !double.TryParse(parts[0], CultureInfo.InvariantCulture, out var a) ||
        !double.TryParse(parts[2], CultureInfo.InvariantCulture, out var b))
    {
        Console.WriteLine("Формат: число операція число (через пробіли)");
        continue;
    }

    try { Console.WriteLine($"= {engine.Calculate(a, parts[1][0], b)}"); }
    catch (Exception ex) when (ex is DivideByZeroException or ArgumentException)
    {
        Console.WriteLine(ex.Message);
    }
}
