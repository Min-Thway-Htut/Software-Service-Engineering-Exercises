
using Xunit;
using CalculatorClass = global::Calculator.Calculator;

namespace Calculator.Tests
{
    public class CalculatorTests
    {
        [Fact]
        public void Multiply_TwoNumbers_ReturnsProduct()
        {
            // Arrange
            var calculator = new CalculatorClass();

            // Act
            double result = calculator.Multiply(5.5, 2.0);

            // Assert
            Assert.Equal(11.0, result);
        }

        [Fact]
        public void Divide_TwoNumbers_ReturnsQuotient()
        {
            // Arrange
            var calculator = new CalculatorClass();

            // Act
            double result = calculator.Divide(10.0, 2.0);

            // Assert
            Assert.Equal(5.0, result);
        }

        [Fact]
        public void Divide_ByZero_ReturnsNaN()
        {
            // Arrange
            var calculator = new CalculatorClass();

            // Act
            double result = calculator.Divide(10.0, 0.0);

            // Assert
            Assert.True(double.IsNaN(result));
        }
    }
}
