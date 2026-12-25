using OrderManagement.Models;
using OrderManagement.Validation;

namespace OrderManagement.Tests;

public class OrderValidatorTests
{
    private readonly OrderValidator _validator = new();

    private static OrderRequest ValidRequest() =>
        new()
        {
            Items = new List<OrderItem> { new() { ProductName = "Mouse", Price = 100, Quantity = 1, AvailableStock = 1 } },
            CustomerName = "Rahul",
            Email = "rahul@example.com",
            Address = "Patna",
            PaymentMethod = "Cash"
        };

    private static OrderRequest With(
        List<OrderItem>? items = null, string? name = "Rahul", string? email = "a@b.com",
        string? address = "Patna", string? payment = "Cash", bool nullItems = false) =>
        new()
        {
            Items = nullItems ? null : items ?? ValidRequest().Items,
            CustomerName = name,
            Email = email,
            Address = address,
            PaymentMethod = payment
        };

    private void AssertRejected(OrderRequest request, string expectedMessage)
    {
        var exception = Assert.Throws<OrderValidationException>(() => _validator.Validate(request));
        Assert.Equal(expectedMessage, exception.Message);
    }

    [Fact]
    public void Validate_ValidRequest_DoesNotThrow() => _validator.Validate(ValidRequest());

    [Fact]
    public void Validate_NullItems_Rejected() =>
        AssertRejected(With(nullItems: true), "Order items cannot be empty.");

    [Fact]
    public void Validate_EmptyItems_Rejected() =>
        AssertRejected(With(items: new List<OrderItem>()), "Order items cannot be empty.");

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    public void Validate_MissingCustomerName_Rejected(string? name) =>
        AssertRejected(With(name: name), "Customer name is required.");

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    public void Validate_MissingEmail_Rejected(string? email) =>
        AssertRejected(With(email: email), "Email is required.");

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    public void Validate_MissingAddress_Rejected(string? address) =>
        AssertRejected(With(address: address), "Address is required.");

    [Theory]
    [InlineData(null)]
    [InlineData("cash")]
    [InlineData("Bitcoin")]
    public void Validate_UnsupportedPaymentMethod_Rejected(string? payment) =>
        AssertRejected(With(payment: payment), "Invalid payment method.");

    [Theory]
    [InlineData(0, 100)]
    [InlineData(-1, 100)]
    [InlineData(1, 0)]
    [InlineData(1, -5)]
    public void Validate_InvalidQuantityOrPrice_Rejected(int quantity, decimal price)
    {
        var items = new List<OrderItem> { new() { ProductName = "X", Price = price, Quantity = quantity, AvailableStock = 10 } };

        AssertRejected(With(items: items), "Invalid product details.");
    }

    [Fact]
    public void Validate_QuantityAboveStock_RejectedWithProductName()
    {
        var items = new List<OrderItem> { new() { ProductName = "Mouse", Price = 10, Quantity = 3, AvailableStock = 2 } };

        AssertRejected(With(items: items), "Insufficient stock for Mouse");
    }

    [Fact]
    public void Validate_QuantityEqualToStock_Accepted()
    {
        var items = new List<OrderItem> { new() { ProductName = "Mouse", Price = 10, Quantity = 2, AvailableStock = 2 } };

        _validator.Validate(With(items: items));
    }
}
