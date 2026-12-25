namespace OrderManagement.Infrastructure;

public interface IConfirmationEmailSender
{
    void Send(string email);
}
