using Hangfire;
using System.Net;
using System.Net.Mail;

namespace WebApplicationOdev.Models.Mail
{
    public class MailSender
    {
        private readonly string _smtpHost;
        private readonly int _smtpPort;
        private readonly string _smtpUser;
        private readonly string _smtpPass;

        public MailSender()
        {
            _smtpHost = "smtp.gmail.com";
            _smtpPort = 587;
            _smtpUser = "ardaisk7@gmail.com";
            _smtpPass = "ggpxquzgkvoytiyf";
        }

        /// <summary>
        /// Mail gönderir.
        /// </summary>
        /// <param name="toEmail">Alıcı mail</param>
        /// <param name="toName">Alıcı isim</param>
        /// <param name="subject">Mail konusu</param>
        /// <param name="customBody">Her mail için özel içerik</param>
        /// <returns></returns>
        public async Task SendMailAsync(string toEmail, string toName, string subject, string customBody)
        {
            string body = $@"
                <p>Sayın {toName},</p>
                <p>{customBody}</p>
                <p>Saygılarımızla,<br/>Atakent Kuaför</p>
            ";

            using (var message = new MailMessage())
            {
                message.From = new MailAddress(_smtpUser, "Atakent Kuaför");
                message.To.Add(new MailAddress(toEmail, toName));
                message.Subject = subject;
                message.Body = body;
                message.IsBodyHtml = true;

                using (var client = new SmtpClient(_smtpHost, _smtpPort))
                {
                    client.Credentials = new NetworkCredential(_smtpUser, _smtpPass);
                    client.EnableSsl = true;
                    await client.SendMailAsync(message);
                }
            }
        }

        /// <summary>
        /// Belirli bir tarihten 1 saat sonra mail gönderir
        /// </summary>
        public void ScheduleMail(string toEmail, string toName, string subject, string customBody, DateTime scheduledDate)
        {
            DateTime sendTime = scheduledDate.AddHours(1);

            BackgroundJob.Schedule(
                () => SendMailAsync(toEmail, toName, subject, customBody),
                sendTime
            );
        }
    }
}
