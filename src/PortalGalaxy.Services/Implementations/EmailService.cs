using System.Net;
using System.Net.Mail;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using PortalGalaxy.Common.Configuration;
using PortalGalaxy.Services.Interfaces;

namespace PortalGalaxy.Services.Implementations;

public class EmailService : IEmailService
{
    private readonly ILogger<EmailService> _logger;
    private  readonly SmtpConfiguration _smtpConfiguration;

    public EmailService(ILogger<EmailService> logger, IOptions<AppSettings> options)
    {
        _logger = logger;
        _smtpConfiguration = options.Value.SmtpConfiguration;
    }
    public async Task SendEmailAsync(string email, string subject, string body)
    {
        try
        {
            _logger.LogInformation("Enviando correo a {email}", email);
            _logger.LogInformation("Configuración SMTP: {@smtpConfiguration}", _smtpConfiguration);

            using var smtpClient = new SmtpClient(_smtpConfiguration.Servidor, _smtpConfiguration.Puerto)
            {
                Credentials = new NetworkCredential(_smtpConfiguration.Usuario, _smtpConfiguration.Password),
                EnableSsl = _smtpConfiguration.UsarSsl
            };
            //Remitente y datos del correo
            var mailMessage = new MailMessage
            {
                From = new MailAddress(_smtpConfiguration.Usuario, _smtpConfiguration.Remitente),
                Subject = subject,
                Body = body,
                IsBodyHtml = true
            };

            //Destinatario
            mailMessage.To.Add(email);
            //mailMessage.CC.Add(_smtpConfiguration.Usuario); //Enviar copia a
            //mailMessage.Bcc.Add(_smtpConfiguration.Usuario);  //Copia oculta

            //Enviar correo
            await smtpClient.SendMailAsync(mailMessage);
            _logger.LogInformation("Correo enviado a {email}", email);
        }
        catch (SmtpException ex)
        {
            _logger.LogError(ex, "Error al enviar correo a {email}", email);
        }
        catch (Exception ex)
        {
            _logger.LogCritical(ex, "Error inesperado al enviar correo a {email}", email);
        }
    }
}
