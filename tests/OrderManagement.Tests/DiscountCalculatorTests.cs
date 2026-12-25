using OrderManagement.Pricing;

namespace OrderManagement.Tests;

public class DiscountCalculatorTests
{
    private readonly DiscountCalculator _calculator = new();

    [Theory]
    [InlineData("SAVE10", 1000, 100)]
    [InlineData("SAVE20", 1000, 200)]
    [InlineData("WELCOME", 1000, 50)]
    [InlineData("save10", 1000, 0)]
    [InlineData("", 1000, 0)]
    [InlineData(null, 1000, 0)]
    public void Calculate_ReturnsExpectedDiscount(string? code, decimal subtotal, decimal expected)
    {
        Assert.Equal(expected, _calculator.Calculate(subtotal, code));
    }
}
