using NUnit.Framework;
using Module.Core;

namespace Module.Tests;

[TestFixture]
public class CalculatorTests
{
    private Calculator _calc;

    [SetUp]
    public void SetUp() => _calc = new Calculator();

    [TearDown]
    public void TearDown() => _calc = null;

    [Test] public void Add_2_3_Returns5() => Assert.AreEqual(5, _calc.Add(2, 3));
    [Test] public void Subtract_5_3_Returns2() => Assert.AreEqual(2, _calc.Subtract(5, 3));
    [Test] public void Multiply_4_5_Returns20() => Assert.AreEqual(20, _calc.Multiply(4, 5));
    [Test] public void Divide_10_2_Returns5() => Assert.AreEqual(5.0, _calc.Divide(10, 2), 0.001);

    [Test]
    public void Divide_ByZero_Throws()
    {
        Assert.Throws<DivideByZeroException>(() => _calc.Divide(1, 0));
    }

    [TestCase(1, 1, 2)]
    [TestCase(-1, 1, 0)]
    [TestCase(0, 0, 0)]
    public void Add_Parameterized(int a, int b, int expected)
        => Assert.AreEqual(expected, _calc.Add(a, b));
}