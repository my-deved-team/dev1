using Calculator.Interfaces;

namespace Calculator.Core;

public class Addition : IOperation
{
    public char Symbol => '+';
    public double Execute(double a, double b) => a + b;
}

public class Subtraction : IOperation
{
    public char Symbol => '-';
    public double Execute(double a, double b) => a - b;
}

public class Multiplication : IOperation
{
    public char Symbol => '*';
    public double Execute(double a, double b) => a * b;
}

public class Division : IOperation
{
    public char Symbol => '/';
    public double Execute(double a, double b) =>
        b == 0 ? throw new DivideByZeroException("Ділення на нуль неможливе") : a / b;
}
