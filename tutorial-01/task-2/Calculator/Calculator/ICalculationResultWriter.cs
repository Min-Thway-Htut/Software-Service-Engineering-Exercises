namespace Calculator
{
    public interface ICalculationResultWriter
    {
        void WriteResult(
            string operation,
            double a,
            double b,
            double result
        );
    }
}