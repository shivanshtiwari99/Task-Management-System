using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Mail;
using System.Net;
using System.Text;
using System.Threading.Tasks;

namespace Application_Layer.Sevices
{
    public class EmailService
    {
        public void SendEmail(string toEmail, string empName, string password)
        {
            MailMessage mail = new MailMessage();
            mail.From = new MailAddress("shivanshtiwai@gmail.com");
            mail.To.Add(toEmail);

            mail.Subject = "Your Task Management Account";

            mail.Body = $"Hello {empName},\n\n" +
                        $"Your account has been created successfully.\n\n" +
                        $"Login Details:\n" +
                        $"Email: {toEmail}\n" +
                        $"Password: {password}\n\n" +
                        $"Please change your password after login.\n\n" +
                        $"Regards\nTask Management Team";

            SmtpClient smtp = new SmtpClient("smtp.gmail.com", 587);
            smtp.Credentials = new NetworkCredential("shivanshtiwai@gmail.com", "kqwqnkmamihwykzv");
            smtp.EnableSsl = true;

            smtp.Send(mail);
        }
    }
}
