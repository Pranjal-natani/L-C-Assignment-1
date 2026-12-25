using OrderManagement.Models;

namespace OrderManagement.Validation;

public class OrderValidator
{
    private static readonly string[] SupportedPaymentMethods = { "Cash", "Card", "UPI" };

    public void Validate(OrderRequest request)
    {
        if (request.Items == null || request.Items.Count == 0)
            throw new OrderValidationException("Order items cannot be empty.");

        if (string.IsNullOrEmpty(request.CustomerName))
            throw new OrderValidationException("Customer name is required.");

        if (string.IsNullOrEmpty(request.Email))
            throw new OrderValidationException("Email is required.");

        if (string.IsNullOrEmpty(request.Address))
            throw new OrderValidationException("Address is required.");

        if (!SupportedPaymentMethods.Contains(request.PaymentMethod))
            throw new OrderValidationException("Invalid payment method.");

        foreach (var item in request.Items)
            ValidateItem(item);
    }

    private static void ValidateItem(OrderItem item)
    {
        if (item.Quantity <= 0 || item.Price <= 0)
            throw new OrderValidationException("Invalid product details.");

        if (item.Quantity > item.AvailableStock)
            throw new OrderValidationException($"Insufficient stock for {item.ProductName}");
    }
}
