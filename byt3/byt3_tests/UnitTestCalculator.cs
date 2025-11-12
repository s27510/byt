using NUnit.Framework;
using System;
using byt3_calculator;

namespace byt3_calculator_tests
{
    [TestFixture]
    public class CalculatorTests
    {
        [Test]
        public void TestAddition()
        {
            var calc = new Calculator(5, 3, '+');
            Assert.That(calc.Calculate(), Is.EqualTo(8));
        }

        [Test]
        public void TestSubtraction()
        {
            var calc = new Calculator(5, 3, '-');
            Assert.That(calc.Calculate(), Is.EqualTo(2));
        }

        [Test]
        public void TestMultiplication()
        {
            var calc = new Calculator(5, 3, '*');
            Assert.That(calc.Calculate(), Is.EqualTo(15));
        }

        [Test]
        public void TestDivision()
        {
            var calc = new Calculator(9, 3, '/');
            Assert.That(calc.Calculate(), Is.EqualTo(3));
        }

        [Test]
        public void TestDivisionByZero()
        {
            var calc = new Calculator(10, 0, '/');
            Assert.Throws<DivideByZeroException>(() => calc.Calculate());
        }

        [Test]
        public void TestInvalidOperation()
        {
            var calc = new Calculator(5, 5, '%');
            Assert.Throws<InvalidOperationException>(() => calc.Calculate());
        }

        [Test]
        public void TestNegativeNumbers()
        {
            var calc = new Calculator(-4, -6, '+');
            Assert.That(calc.Calculate(), Is.EqualTo(-10));
        }

        [Test]
        public void TestFloatingPointNumbers()
        {
            var calc = new Calculator(5.5, 2.2, '/');
            Assert.That(calc.Calculate(), Is.EqualTo(2.5).Within(0.001));
        }
    }
}