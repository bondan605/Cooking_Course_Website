using AutoMapper;
using System.Net;
using System.Net.Mail;
using Microsoft.Extensions.Options;
using MimeKit;
using MailKit.Net.Smtp;

namespace MyApp.WebAPI.Services
{
    public class EmailService : IEmailService
    {
        private readonly IConfiguration _configuration;
        private readonly IMapper _mapper;
        private readonly ILogger<EmailService> _logger;

        public EmailService(IConfiguration configuration, IMapper mapper, ILogger<EmailService> logger)
        {
            _configuration = configuration;
            _mapper = mapper;
            _logger = logger;
        }

        public async Task SendEmailAsync(string toEmail, string subject, string body)
        {
            var from = _configuration["EmailSettings:From"];
            var smtpServer = _configuration["EmailSettings:SmtpServer"];
            var port = int.Parse(_configuration["EmailSettings:Port"]!);
            var username = _configuration["EmailSettings:Username"];
            var password = _configuration["EmailSettings:Password"];

            var message = new MimeMessage();
            message.From.Add(new MailboxAddress("Soup App Support", from!));
            message.To.Add(MailboxAddress.Parse(toEmail));
            message.Subject = subject;

            var bodyBuilder = new BodyBuilder
            {
                HtmlBody = body
            };
            message.Body = bodyBuilder.ToMessageBody();

            using var client = new MailKit.Net.Smtp.SmtpClient();
            try
            {
                await client.ConnectAsync(smtpServer, port, MailKit.Security.SecureSocketOptions.StartTls);

                await client.AuthenticateAsync(username, password);

                await client.SendAsync(message);
            }
            catch (Exception)
            {
                // Tangani dan lemparkan kembali (diterima oleh ForgotPasswordService)
                throw;
            }
            finally
            {
                await client.DisconnectAsync(true);
            }

        }
    }
}