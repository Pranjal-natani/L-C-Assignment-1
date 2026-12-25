using OrderManagement.Models;
using OrderManagement.Pricing;
using OrderManagement.Services;
using OrderManagement.Validation;

namespace OrderManagement.Tests;

public class OrderProcessorTests
{
    private readonly StringWriter _output = new();
    private readonly FakeOrderLogStore _logStore = new();
    private readonly FakeEmailSender _emailSender = new();
    private readonly OrderProcessor _processor;

    public OrderProcessorTests()
    {
        _processor = new OrderProcessor(
            new OrderValidator(),
            new DiscountCalculator(),
            new OrderConsolePrinter(_output),
            _logStore,
            _emailSender);
    }

    private static OrderItem Item(string name = "Laptop", decimal price = 50000, int quantity = 1, int stock = 5) =>
        new() { ProductName = name, Price = price, Quantity = quantity, AvailableStock = stock };

    private static OrderRequest ValidRequest(
        List<OrderItem>? items = null,
        string discountCode = "SAVE10",
        string paymentMethod = "UPI",
        bool sendEmail = true,
        bool updateInventory = true) =>
        new()
        {
            Items = items ?? new List<OrderItem> { Item(), Item("Mouse", 1000, 2, 10) },
            CustomerName = "Rahul",
            Email = "rahul@example.com",
            Address = "Patna, Bihar",
            PaymentMethod = paymentMethod,
            DiscountCode = discountCode,
            SendConfirmationEmail = sendEmail,
            UpdateInventory = updateInventory
        };

    [Fact]
    public void ProcessOrder_ValidOrderWithSave10_ReturnsDiscountedTotal()
    {
        var total = _processor.ProcessOrder(ValidRequest());

        Assert.Equal(46800m, total);
    }

    [Theory]
    [InlineData("SAVE10", 46800)]
    [InlineData("SAVE20", 41600)]
    [InlineData("WELCOME", 49400)]
    [InlineData("UNKNOWN", 52000)]
    [InlineData(null, 52000)]
    public void ProcessOrder_AppliesDiscountByCode(string? code, decimal expectedTotal)
    {
        var request = ValidRequest(discountCode: code!);

        Assert.Equal(expectedTotal, _processor.ProcessOrder(request));
    }

    [Fact]
    public void ProcessOrder_UpdateInventoryTrue_ReducesStock()
    {
        var items = new List<OrderItem> { Item(quantity: 1, stock: 5), Item("Mouse", 1000, 2, 10) };

        _processor.ProcessOrder(ValidRequest(items));

        Assert.Equal(4, items[0].AvailableStock);
        Assert.Equal(8, items[1].AvailableStock);
    }

    [Fact]
    public void ProcessOrder_UpdateInventoryFalse_LeavesStockUnchanged()
    {
        var items = new List<OrderItem> { Item(quantity: 1, stock: 5) };

        _processor.ProcessOrder(ValidRequest(items, updateInventory: false));

        Assert.Equal(5, items[0].AvailableStock);
    }

    [Fact]
    public void ProcessOrder_SendEmailTrue_SendsConfirmationToCustomer()
    {
        _processor.ProcessOrder(ValidRequest(sendEmail: true));

        Assert.Equal(new[] { "rahul@example.com" }, _emailSender.Recipients);
    }

    [Fact]
    public void ProcessOrder_SendEmailFalse_SendsNothing()
    {
        _processor.ProcessOrder(ValidRequest(sendEmail: false));

        Assert.Empty(_emailSender.Recipients);
    }

    [Fact]
    public void ProcessOrder_ValidOrder_WritesEntryToLogStore()
    {
        _processor.ProcessOrder(ValidRequest());

        var entry = Assert.Single(_logStore.Entries);
        Assert.Equal("Rahul", entry.CustomerName);
        Assert.Equal("rahul@example.com", entry.Email);
        Assert.Equal(46800m, entry.TotalAmount);
    }

    [Fact]
    public void ShowOrderHistory_AfterOrder_PrintsOrderIdCustomerAndTotal()
    {
        _processor.ProcessOrder(ValidRequest());
        var orderId = _logStore.Entries[0].OrderId;

        _processor.ShowOrderHistory();

        Assert.Contains("ORDER HISTORY", _output.ToString());
        Assert.Contains($"{orderId} - Rahul - 46800.00", _output.ToString());
    }

    [Fact]
    public void ShowOrderHistory_RejectedOrder_DoesNotListOrder()
    {
        _processor.ProcessOrder(ValidRequest(paymentMethod: "Bitcoin"));

        _processor.ShowOrderHistory();

        var lines = _output.ToString().Split(Environment.NewLine);
        Assert.Equal("ORDER HISTORY", lines[^2]);
    }

    [Theory]
    [InlineData("Cash")]
    [InlineData("Card")]
    [InlineData("UPI")]
    public void ProcessOrder_SupportedPaymentMethod_PrintsSelection(string method)
    {
        _processor.ProcessOrder(ValidRequest(paymentMethod: method));

        Assert.Contains($"{method} payment selected.", _output.ToString());
    }

    [Fact]
    public void ProcessOrder_ValidOrder_PrintsReceiptLines()
    {
        _processor.ProcessOrder(ValidRequest());

        var text = _output.ToString();
        Assert.Contains("Laptop | 1 | 50000 | 50000", text);
        Assert.Contains("Mouse | 2 | 1000 | 2000", text);
        Assert.Contains("Subtotal: 52000", text);
        Assert.Contains("Discount: 5200.00", text);
        Assert.Contains("Final Amount: 46800.00", text);
        Assert.Contains("Order processed successfully.", text);
    }

    [Fact]
    public void ProcessOrder_InvalidOrder_ReturnsZeroAndHasNoSideEffects()
    {
        var items = new List<OrderItem> { Item(quantity: 1, stock: 5) };

        var total = _processor.ProcessOrder(ValidRequest(items, paymentMethod: "Bitcoin"));

        Assert.Equal(0m, total);
        Assert.Equal(5, items[0].AvailableStock);
        Assert.Empty(_logStore.Entries);
        Assert.Empty(_emailSender.Recipients);
    }

    [Fact]
    public void ProcessOrder_ShortStock_StopsBeforeChangingAnyStock()
    {
        var items = new List<OrderItem> { Item("Laptop", 50000, 1, 5), Item("Mouse", 1000, 11, 10) };

        var total = _processor.ProcessOrder(ValidRequest(items));

        Assert.Equal(0m, total);
        Assert.Equal(5, items[0].AvailableStock);
        Assert.Contains("Insufficient stock for Mouse", _output.ToString());
    }
}
