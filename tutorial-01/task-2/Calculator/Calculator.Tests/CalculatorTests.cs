using Xunit;

namespace Calculator.Tests
{
    public class CalculatorTests
    {
        [Fact]
        public void Multiply_TwoNumbers_ReturnsProduct()
        {
            var calculator = new Calculator();

            double result = calculator.Multiply(5.5, 2.0);

            Assert.Equal(11.0, result);
        }

        [Fact]
        public void Divide_TwoNumbers_ReturnsQuotient()
        {
            var calculator = new Calculator();

            double result = calculator.Divide(10.0, 2.0);

            Assert.Equal(5.0, result);   
        }

        [Fact]
        public void Divide_ByZero_ReturnsNan()
        {
            var calculator = new Calculator();

            double result = calculator.Divide(10.0, 0.0);

            Assert.True(double.IsNaN(result));
        }
    }
}