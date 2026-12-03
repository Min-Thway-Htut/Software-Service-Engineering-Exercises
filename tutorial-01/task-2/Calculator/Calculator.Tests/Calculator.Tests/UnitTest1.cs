
using Xunit;
using Moq;
using System.IO;
using CalculatorClass = global::Calculator.Calculator;
using CalculatorWriter = global::Calculator.ICalculationResultWriter;

namespace Calculator.Tests
{
    public class CalculatorTests
    {
        [Fact]
        public void Multiply_SavesResultToFile()
        {
            var mockWriter = new Mock<CalculatorWriter>();
            var calculator = new CalculatorClass(mockWriter.Object);

            double result = calculator.Multiply(5.5, 2.0);

            Assert.Equal(11.0, result);

            mockWriter.Verify(
                x => x.WriteResult("Multiplication", 5.5, 2.0, 11.0),
                Times.Once
            );
        }

        [Fact]
        public void Divide_SavesResultToFile()
        {
            var mockWriter = new Mock<CalculatorWriter>();
            var calculator = new CalculatorClass(mockWriter.Object);

            double result = calculator.Divide(10.0, 2.0);

            Assert.Equal(5.0, result);

            mockWriter.Verify(
                x => x.WriteResult("Division", 10.0, 2.0, 5.0),
                Times.Once
            );
        }

        [Fact]
        public void Divide_ByZero_ReturnsNaN()
        {
            var mockWriter = new Mock<CalculatorWriter>();
            var calculator = new CalculatorClass(mockWriter.Object);

            double result = calculator.Divide(10.0, 0.0);

            Assert.True(double.IsNaN(result));

            mockWriter.Verify(
                x => x.WriteResult(
                    "Division",
                    10.0,
                    0.0,
                    It.Is<double>(r => double.IsNaN(r))
                ),
                Times.Once
            );
        }

        [Fact]
        public void Multiply_WhenDriveIsNotReady_ThrowsIOException()
        {
            var mockWriter = new Mock<CalculatorWriter>();

            mockWriter
                .Setup(x => x.WriteResult(
                    It.IsAny<string>(),
                    It.IsAny<double>(),
                    It.IsAny<double>(),
                    It.IsAny<double>()
                ))
                .Throws(new DriveNotFoundException("Drive is not ready"));

            var calculator = new CalculatorClass(mockWriter.Object);

            Assert.ThrowsAny<IOException>(
                () => calculator.Multiply(5.0, 2.0)
            );
        }

        [Fact]
        public void Divide_WhenFileIsLocked_ThrowsIOException()
        {
            var mockWriter = new Mock<CalculatorWriter>();

            mockWriter
                .Setup(x => x.WriteResult(
                    It.IsAny<string>(),
                    It.IsAny<double>(),
                    It.IsAny<double>(),
                    It.IsAny<double>()
                ))
                .Throws(new IOException("File is locked"));

            var calculator = new CalculatorClass(mockWriter.Object);

            Assert.ThrowsAny<IOException>(
                () => calculator.Divide(10.0, 2.0)
            );
        }
    }
}
