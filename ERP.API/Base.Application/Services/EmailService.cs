using System.Net;
using System.Net.Mail;
using System.Net.Security;
using System.Security.Cryptography.X509Certificates;
using Base.Application.DTOs;
using Base.Application.Services.Interfaces;
using Base.Domain.Entities.System;
using Microsoft.Extensions.Options;

namespace Base.Application.Services;

public class EmailService(
    IOptions<EmailSettings> appSettings /*, ILoggingService loggingService = null*/
) : IEmailService
{
    public async Task SendMail(
        List<string> recipientList,
        string subject,
        string body,
        bool isBodyHTML = false,
        List<string> ccList = null,
        List<string> bccList = null
    )
    {
        var log = new EmailLog();
        log.Subject = subject;
        log.Recipients = string.Join(',', recipientList);
        if (ccList != null)
            log.AdditionalRecipients = string.Join(',', ccList);

        try
        {
            var mail = new MailMessage();
            foreach (var email in recipientList)
            {
                mail.To.Add(email);
            }
            if (ccList != null)
            {
                foreach (var cc in ccList)
                {
                    mail.CC.Add(cc);
                }
            }
            if (bccList != null)
            {
                foreach (var bcc in bccList)
                {
                    mail.CC.Add(bcc);
                }
            }

            mail.Subject = subject;
            mail.IsBodyHtml = isBodyHTML;
            mail.Body = body;
            if (string.IsNullOrEmpty(appSettings.Value.OnBehalfOf))
            {
                mail.From = new MailAddress(appSettings.Value.From, appSettings.Value.FromName);
            }
            else
            {
                mail.From = new MailAddress(
                    appSettings.Value.OnBehalfOf,
                    appSettings.Value.OnBehalfOfName
                );
                mail.Sender = new MailAddress(appSettings.Value.From, appSettings.Value.FromName);
            }

            var client = new SmtpClient();
            client.UseDefaultCredentials = true;
            client.Host = appSettings.Value.Server;
            client.Port = appSettings.Value.Port;
            client.Credentials = new NetworkCredential(
                appSettings.Value.UserName,
                appSettings.Value.Password
            );
            client.EnableSsl = appSettings.Value.SSLEnabled;

            ServicePointManager.ServerCertificateValidationCallback = delegate(
                object s,
                X509Certificate certificate,
                X509Chain chain,
                SslPolicyErrors sslPolicyErrors
            )
            {
                return true;
            };
            await client.SendMailAsync(mail);
        }
        catch (Exception ex)
        {
            log.ErrorResponse = ex.Message;
            throw ex;
        }
        finally
        {
            //if (_loggingService != null)
            //    _ = Task.Run(() => LogIntoDatabase(log));
        }
    }

    //private async Task LogIntoDatabase(EmailLog log)
    //{
    //    await _loggingService.AddEmailLog(log);
    //}
}
