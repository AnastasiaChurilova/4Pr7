// AUTO-GENERATED TESTS. DO NOT EDIT MANUALLY.
// Source: spec/calculator.yaml
// Generator: gen_tests.py v1.0
using System;
using NUnit.Framework;
using Module.Core;

namespace Module.Tests
{
    [TestFixture]
    [Description("Автоматически сгенерированные тесты для Calculator")]
    public class CalculatorGeneratedTests
    {
        private ICalculator _sut;

        [SetUp]
        public void SetUp()
        {
            _sut = new Calculator();
        }

        [Test]
        [Description("Класс эквивалентности: Положительные")]
        public void Test_Add_Положительные()
        {
            // Arrange
            // Pre: true
            // Expected: 5

            // Act
            var result = _sut.Add(2, 3);

            // Assert
            // Post: result == a + b
            Assert.AreEqual(5, result);
        }

        [Test]
        [Description("Класс эквивалентности: С нулём")]
        public void Test_Add_С_нулём()
        {
            // Arrange
            // Pre: true
            // Expected: 0

            // Act
            var result = _sut.Add(0, 0);

            // Assert
            // Post: result == a + b
            Assert.AreEqual(0, result);
        }

        [Test]
        [Description("Класс эквивалентности: Отрицательные")]
        public void Test_Add_Отрицательные()
        {
            // Arrange
            // Pre: true
            // Expected: 0

            // Act
            var result = _sut.Add(-1, 1);

            // Assert
            // Post: result == a + b
            Assert.AreEqual(0, result);
        }

        [Test]
        [Description("Класс эквивалентности: Положительные")]
        public void Test_Subtract_Положительные()
        {
            // Arrange
            // Pre: true
            // Expected: 2

            // Act
            var result = _sut.Subtract(5, 3);

            // Assert
            // Post: result == a - b
            Assert.AreEqual(2, result);
        }

        [Test]
        [Description("Класс эквивалентности: Отрицательный результат")]
        public void Test_Subtract_Отрицательный_результат()
        {
            // Arrange
            // Pre: true
            // Expected: -4

            // Act
            var result = _sut.Subtract(1, 5);

            // Assert
            // Post: result == a - b
            Assert.AreEqual(-4, result);
        }

        [Test]
        [Description("Класс эквивалентности: Положительные")]
        public void Test_Multiply_Положительные()
        {
            // Arrange
            // Pre: true
            // Expected: 20

            // Act
            var result = _sut.Multiply(4, 5);

            // Assert
            // Post: result == a * b
            Assert.AreEqual(20, result);
        }

        [Test]
        [Description("Класс эквивалентности: Умножение на ноль")]
        public void Test_Multiply_Умножение_на_ноль()
        {
            // Arrange
            // Pre: true
            // Expected: 0

            // Act
            var result = _sut.Multiply(0, 7);

            // Assert
            // Post: result == a * b
            Assert.AreEqual(0, result);
        }

        [Test]
        [Description("Класс эквивалентности: Делится нацело")]
        public void Test_Divide_Делится_нацело()
        {
            // Arrange
            // Pre: b != 0
            // Expected: 5.0

            // Act
            var result = _sut.Divide(10, 2);

            // Assert
            // Post: result == (double)a / b
            Assert.AreEqual(5.0, result, 0.0001);
        }

        [Test]
        [Description("Класс эквивалентности: Дробный результат")]
        public void Test_Divide_Дробный_результат()
        {
            // Arrange
            // Pre: b != 0
            // Expected: 3.5

            // Act
            var result = _sut.Divide(7, 2);

            // Assert
            // Post: result == (double)a / b
            Assert.AreEqual(3.5, result, 0.0001);
        }

        [Test]
        [Description("Класс эквивалентности: Деление на ноль (нарушение pre)")]
        public void Test_Divide_Деление_на_ноль__нарушение_pre_()
        {
            // Arrange
            // Pre: b != 0
            // Expected: DivideByZeroException

            // Act
            // act внутри Assert.Throws

            // Assert
            // Post: result == (double)a / b
            Assert.Throws<DivideByZeroException>(() => _sut.Divide(1, 0));
        }

    }
}
