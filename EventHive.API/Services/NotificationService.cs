using Microsoft.Extensions.Configuration;

namespace EventHive.Api.Services
{
    public class NotificationService
    {
        private readonly IConfiguration _cfg;
        public NotificationService(IConfiguration cfg) => _cfg = cfg;

        public Task SendEmailAsync(string to, string subject, string body)
        {
            Console.WriteLine($"[EMAIL → {to}] {subject}\n{body}");
            return Task.CompletedTask;
        }

        public Task SendSmsAsync(string to, string message)
        {
            // If Twilio keys absent, just log
            Console.WriteLine($"[SMS → {to}] {message}");
            return Task.CompletedTask;
        }
    }
}
