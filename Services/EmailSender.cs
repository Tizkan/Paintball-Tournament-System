namespace Paintball.Web.Services;

public interface IEmailSender
{
    Task SendAsync(string email, string subject, string body);
}

public sealed class EmailDeliveryException(string message) : Exception(message);
