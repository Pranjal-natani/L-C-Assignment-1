namespace OrderManagement.Pricing;

public class DiscountCalculator
{
    private const decimal Save10Rate = 0.10m;
    private const decimal Save20Rate = 0.20m;
    private const decimal WelcomeRate = 0.05m;

    public decimal Calculate(decimal subtotal, string? discountCode)
    {
        return discountCode switch
        {
            "SAVE10" => subtotal * Save10Rate,
            "SAVE20" => subtotal * Save20Rate,
            "WELCOME" => subtotal * WelcomeRate,
            _ => 0m
        };
    }
}
