
using System.Net;
using System.Net.Mail;

namespace CinemaTecikets.Api.Utility
{
    public class EmailSendr : IEmailSender
    {
        public Task SendEmailAsync(string email, string subject, string htmlMessage)
        {
            var claint = new SmtpClient("smtp.gmail.com",
                587)
            {
                EnableSsl = true,
                UseDefaultCredentials = false,
                Credentials = new NetworkCredential("bodyzakria09@gmail.com",
                "txga arjt gwti dvde")
            };


            return claint.SendMailAsync(new
                MailMessage(from: "bodyzakria09@gmail.com",
                to: email,
                subject: subject,
                htmlMessage)

            {
                IsBodyHtml = true
            });



        }
    }
}
