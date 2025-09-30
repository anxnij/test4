using PR555;
using System.Buffers;

namespace PR555.NUnitTests
{
    [TestFixture]
    public class Tests
    {
        private Operations _operations;
        [SetUp]
        public void Setup()
        {
            _operations = new Operations();
        }

        [Test]
        [TestCase(10, 2, 5)]
        [TestCase(9, 3, 3)]
        [TestCase(15, 5, 3)]
        public void Divide_WithValidParameters_ReturnCorrectResult(double x, double y, double expected)
        {
            double result = _operations.Divide(x, y);
            Assert.AreEqual(expected, result, $"ƒеление {x} на {y} должно быть равно {expected}");
        }
        [Test]
        public void Divide_ByZero_ThrowsDivideByZeroException()
        {
            double x = 10;
            double y = 0;

            Assert.Throws<DivideByZeroException>(() => _operations.Divide(x, y), "ƒолжно быть выброшено исключение DivideByZeroException при делении на ноль");
        }
        [Test]
        [TestCase(4,2)]
        [TestCase(9,3)]
        [TestCase(100,10)]
        public void Sqrt_WithValidParameters_ReturnCorrectResult(double x, double expected)
        {
            double result = _operations.Sqrt(x);
            double delta = 0.0001;
            Assert.AreEqual(expected, result, delta, $" вадратный корень из {x} должен быть равен {expected}, но получено {result}");
        }
        [Test]
        [TestCase(-1)]
        [TestCase(0)]
        public void Sqrt_WithNegativeParameters_ThrowsArgumentException(double x)
        {
            Assert.Throws<ArgumentException>(() => _operations.Sqrt(x), "ƒолжно быть выброшено исключение ArgumentException дл€ отрицательных чисел или чисел равных нулю");
        }
    }
}