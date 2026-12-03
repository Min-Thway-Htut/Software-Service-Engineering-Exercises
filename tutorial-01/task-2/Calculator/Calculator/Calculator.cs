namespace Calculator
{
    public class Calculator
    {
        private readonly ICalculationResultWriter _writer;

        public Calculator(ICalculationResultWriter writer)
        {
            _writer = writer;
        }

        public double Multiply(double a, double b)
        {
            double result = a * b;

            _writer.WriteResult(
                "Multiplication", a, b, result
            );

            return result;
        }

        public double Divide(double a, double b)
        {
            double result;

            if (b == 0)
            {
                result = double.NaN;
            }
            else
            {
                result = a / b;
            }

            _writer.WriteResult(
                "Division", a, b, result
            );

            return result;
        }
    }
}