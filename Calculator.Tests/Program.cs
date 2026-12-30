using System.Text;
using Calculator.Core;

Console.OutputEncoding = Encoding.UTF8;
var engine = new CalculatorEngine();
var failed = 0;

void Check(string name, bool ok)
{
    Console.WriteLine($"{(ok ? "PASS" : "FAIL")}  {name}");
    if (!ok) failed++;
}

bool Throws<T>(Action action) where T : Exception
{
    try { action(); return false; }
    catch (T) { return true; }
}

Check("2 + 3 = 5", engine.Calculate(2, '+', 3) == 5);
Check("10 - 4 = 6", engine.Calculate(10, '-', 4) == 6);
Check("6 * 7 = 42", engine.Calculate(6, '*', 7) == 42);
Check("8 / 2 = 4", engine.Calculate(8, '/', 2) == 4);
Check("ділення на нуль", Throws<DivideByZeroException>(() => engine.Calculate(1, '/', 0)));
Check("невідома операція", Throws<ArgumentException>(() => engine.Calculate(1, '^', 2)));

return failed;
