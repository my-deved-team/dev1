using Calculator.Interfaces;

namespace Calculator.Core;

public class CalculatorEngine
{
    private readonly IOperation[] _operations =
        { new Addition(), new Subtraction(), new Multiplication(), new Division() };

    public double Calculate(double a, char symbol, double b)
    {
        var operation = _operations.FirstOrDefault(o => o.Symbol == symbol)
            ?? throw new ArgumentException($"Невідома операція: {symbol}");
        return operation.Execute(a, b);
    }
}
