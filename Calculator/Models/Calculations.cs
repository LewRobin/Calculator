namespace Calculator.Models
{
    public class CalculationRequest
    {
        public double FirstInput { get; set; }
        public double SecondInput { get; set; }
        public string Operation { get; set; } = string.Empty;
    }

    public class ScientificCalculationRequest
    {
        public double Input { get; set; }
        public string Operation { get; set; } = string.Empty;
    }

    public class CalculationResult
    {
        public double Result { get; set; }
        public bool Success { get; set; }
        public string ErrorMessage { get; set; } = string.Empty;
        public string Operation { get; set; } = string.Empty;
        public double FirstInput { get; set; }
        public double SecondInput { get; set; }
    }
}