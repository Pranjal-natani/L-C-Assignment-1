using OrderManagement.Infrastructure;
using OrderManagement.Models;
using OrderManagement.Pricing;
using OrderManagement.Validation;

namespace OrderManagement.Services;

public class OrderProcessor
{
    private readonly OrderValidator _validator;
    private readonly DiscountCalculator _discountCalculator;
    private readonly OrderConsolePrinter _printer;
    private readonly IOrderLogStore _orderLogStore;
    private readonly IConfirmationEmailSender _emailSender;
    private readonly List<string> _orderHistory = new();

    public OrderProcessor(
        OrderValidator validator,
        DiscountCalculator discountCalculator,
        OrderConsolePrinter printer,
        IOrderLogStore orderLogStore,
        IConfirmationEmailSender emailSender)
    {
        _validator = validator;
        _discountCalculator = discountCalculator;
        _printer = printer;
        _orderLogStore = orderLogStore;
        _emailSender = emailSender;
    }

    /// <summary>
    /// Processes the order and returns the final amount, or 0 when the order is rejected.
    /// The console application reports rejections to the user instead of crashing.
    /// </summary>
    public decimal ProcessOrder(OrderRequest request)
    {
        _printer.PrintHeader();

        try
        {
            return PlaceOrder(request);
        }
        catch (OrderValidationException exception)
        {
            _printer.PrintMessage(exception.Message);
            return 0;
        }
    }

    public void ShowOrderHistory()
    {
        _printer.PrintOrderHistory(_orderHistory);
    }

    private decimal PlaceOrder(OrderRequest request)
    {
        _validator.Validate(request);

        var items = request.Items!;
        var subtotal = items.Sum(item => item.LineTotal);
        var discount = _discountCalculator.Calculate(subtotal, request.DiscountCode);
        var finalAmount = subtotal - discount;
        var orderId = Guid.NewGuid().ToString();

        _printer.PrintPaymentSelected(request.PaymentMethod!);
        _printer.PrintCustomerDetails(request);
        PrintItems(items);

        if (request.UpdateInventory)
            DeductStock(items);

        _printer.PrintSummary(subtotal, discount, finalAmount, orderId);

        RecordOrder(orderId, request, finalAmount);

        if (request.SendConfirmationEmail)
            _emailSender.Send(request.Email!);

        _printer.PrintSuccess();

        return finalAmount;
    }

    private void PrintItems(IEnumerable<OrderItem> items)
    {
        foreach (var item in items)
            _printer.PrintItem(item);
    }

    private static void DeductStock(IEnumerable<OrderItem> items)
    {
        foreach (var item in items)
            item.AvailableStock -= item.Quantity;
    }

    private void RecordOrder(string orderId, OrderRequest request, decimal finalAmount)
    {
        _orderHistory.Add($"{orderId} - {request.CustomerName} - {finalAmount}");
        _orderLogStore.Append(orderId, request.CustomerName!, request.Email!, finalAmount);
    }
}
