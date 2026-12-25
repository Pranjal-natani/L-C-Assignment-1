namespace OrderManagement.Validation;

public class OrderValidationException : Exception
{
    public OrderValidationException(string message) : base(message)
    {
    }
}
