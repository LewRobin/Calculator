namespace Calculator.Services
{
    public class CalculatorService : ICalculatorService
    {
        public double Add(double a, double b)
        {
            return a + b;
        }

        public double Subtract(double a, double b)
        {
            return a - b;
        }

        public double Multiply(double a, double b)
        {
            return a * b;
        }

        public double Divide(double a, double b)
        {
            if (b == 0)
            {
                throw new DivideByZeroException("Cannot divide by zero");
            }
            return a / b;
        }

        public double SquareRoot(double a)
        {
            if (a < 0)
            {
                throw new ArgumentException("Cannot calculate square root of negative number");
            }
            return Math.Sqrt(a);
        }

        public double Square(double a)
        {
            return Math.Pow(a, 2);
        }

        public double Sine(double a)
        {
            return Math.Sin(a);
        }

        public double Cosine(double a)
        {
            return Math.Cos(a);
        }

        public double Tangent(double a)
        {
            return Math.Tan(a);
        }

        public double Logarithm(double a)
        {
            if (a <= 0)
            {
                throw new ArgumentException("Cannot calculate logarithm of zero or negative number");
            }
            return Math.Log10(a);
        }

        public double NaturalLogarithm(double a)
        {
            if (a <= 0)
            {
                throw new ArgumentException("Cannot calculate natural logarithm of zero or negative number");
            }
            return Math.Log(a);
        }

        public bool IsValidOperation(string operation)
        {
            return new[] { "add", "subtract", "multiply", "divide" }.Contains(operation?.ToLower());
        }

        public bool IsValidScientificOperation(string operation)
        {
            return new[] { "sqrt", "square", "sin", "cos", "tan", "log", "ln" }.Contains(operation?.ToLower());
        }
    }
}