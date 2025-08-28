namespace Calculator.Services
{
    public interface ICalculatorService
    {
        double Add(double a, double b);
        double Subtract(double a, double b);
        double Multiply(double a, double b);
        double Divide(double a, double b);
        double SquareRoot(double a);
        double Square(double a);
        double Sine(double a);
        double Cosine(double a);
        double Tangent(double a);
        double Logarithm(double a);
        double NaturalLogarithm(double a);
        bool IsValidOperation(string operation);
        bool IsValidScientificOperation(string operation);
    }
}