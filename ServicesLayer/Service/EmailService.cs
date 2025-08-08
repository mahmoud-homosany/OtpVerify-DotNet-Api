using MimeKit;
using Services.Dto;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Mail;
using System.Text;
using System.Threading.Tasks;
using MailKit.Net.Smtp;
using MailKit.Security;
namespace Services.Service
{
    public class EmailService : IEmailService
    {


        public async Task SendEmailAsync(SendMail mail)
        {

            try
            {
                var email = new MimeMessage();
                email.From.Add(MailboxAddress.Parse("mahmoudhomosany6@gmail.com"));
                email.To.Add(MailboxAddress.Parse(mail.ToMail));
                email.Subject = mail.Subject;

                email.Body = new TextPart(MimeKit.Text.TextFormat.Html)
                {
                    Text = mail.Body
                };

                using var smtp = new MailKit.Net.Smtp.SmtpClient();
                await smtp.ConnectAsync("smtp-relay.brevo.com", 587, SecureSocketOptions.StartTls);
                Console.WriteLine("Connected");
                string smtpEmail = "940c3f001@smtp-brevo.com";
                var smtpKey  = "xsmtpsib-c55dd1acae3cf5c05688a0932c4ca4c31b6d9109923cd85587bd61181b1dd8e2-1FCtRxA3c0V4nOaZ";
                await smtp.AuthenticateAsync(smtpEmail, smtpKey);
                Console.WriteLine("Authenticated");

                await smtp.SendAsync(email);
                Console.WriteLine("Email Sent");

                await smtp.DisconnectAsync(true);
                Console.WriteLine("Disconnected");
            }
            catch (Exception ex)
            {
                Console.WriteLine("SendEmailAsync ERROR: " + ex.Message);
                throw; 
            }
        }
    }
}
