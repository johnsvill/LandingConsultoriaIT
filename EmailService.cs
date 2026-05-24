using System;
using System.Net;
using System.Net.Mail;
using System.Threading.Tasks;

namespace Yottabit.Landing.Services
{
    public interface IEmailService
    {
        Task<bool> SendContactEmailAsync(string name, string email, string message);
    }

    public class EmailService : IEmailService
    {        
        private const string SmtpServer = "smtp.tu-servidor.com";
        private const int SmtpPort = 587;                        
        private const string SmtpUser = "tu-correo@yottabit.com"; 
        private const string SmtpPass = "tu-contraseña";        

        public async Task<bool> SendContactEmailAsync(string name, string email, string message)
        {
            try
            {
                using (var smtp = new SmtpClient(SmtpServer, SmtpPort))
                {
                    smtp.Credentials = new NetworkCredential(SmtpUser, SmtpPass);
                    smtp.EnableSsl = true;

                    var mail = new MailMessage();
                    mail.From = new MailAddress(SmtpUser, "Yottabit Consultoría");
                    mail.To.Add("contacto@yottabit.com");
                    mail.Subject = $"[NUEVO LEAD] Solicitud de Consultoría - {name}";

                    mail.Body = $@"
                    <h3>Nuevo Desafío Técnico Recibido</h3>
                    <p><strong>Nombre:</strong> {name}</p>
                    <p><strong>Email:</strong> {email}</p>
                    <p><strong>Mensaje / Requerimiento:</strong></p>
                    <p style='background-color: #f3f4f6; padding: 15px; border-left: 4px solid #2563eb;'>{message}</p>
                    <br>
                    <hr>
                    <p style='font-size: 11px; color: #6b7280;'>Este es un correo automático generado desde la Landing Page de Yottabit.</p>";

                    mail.IsBodyHtml = true;

                    await smtp.SendMailAsync(mail);
                }
                return true;
            }
            catch (Exception ex)
            {              
                Console.WriteLine($"Error en EmailService: {ex.Message}");
                return false;
            }
        }
    }
}