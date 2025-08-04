using MailKit.Net.Smtp;
using Microsoft.AspNetCore.Identity.UI.Services;
using Microsoft.Extensions.Options;
using MimeKit;
using MimeKit.Text;
using System;
using System.Threading.Tasks;

namespace Services
{
    public class EmailSender : IEmailSender
    {
        private readonly MailKitEmailSenderOptions Options;

        public EmailSender(IOptions<MailKitEmailSenderOptions> optionsAccessor)
        {
            Options = optionsAccessor.Value;
        }

        public Task SendEmailAsync(string email, string subject, string message)
        {
            return Execute(email, subject, message);
        }

        public Task Execute(string to, string subject, string message)
        {
            var emailMessage = new MimeMessage();

            var senderAddress = new MailboxAddress(Options.Sender_Name, Options.Sender_EMail);
            emailMessage.Sender = senderAddress;
            emailMessage.From.Add(senderAddress);
            emailMessage.To.Add(MailboxAddress.Parse(to));
            emailMessage.Subject = subject;
            emailMessage.Body = new TextPart(TextFormat.Html)
            {
                Text = message
            };

            try
            {
                using var smtp = new SmtpClient();

                //Log SMTP response after message is sent
                smtp.MessageSent += (sender, args) =>
                {
                    Console.WriteLine("SMTP Response: " + args.Response);
                };

                smtp.Connect(Options.Host_Address, Options.Host_Port, Options.Host_SecureSocketOptions);
                smtp.Authenticate(Options.Host_Username, Options.Host_Password);
                smtp.Send(emailMessage);
                smtp.Disconnect(true);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error sending email: {ex}");
                throw;
            }

            return Task.FromResult(true);
        }
    }
}
