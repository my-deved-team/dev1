namespace Calculator.Interfaces;

public interface IOperation
{
    char Symbol { get; }
    double Execute(double a, double b);
}
