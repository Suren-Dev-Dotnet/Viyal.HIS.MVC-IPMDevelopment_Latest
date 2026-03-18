using System.Net.Mail;
using Viyal.HIS.Communication.Mail.Model;

namespace Viyal.HIS.Communication.Mail.Services;

public enum MailClient
{
    SystemNet,
    MailKit
}
public interface IEmailService
{
    Task<bool> SendEmailAsync(SmtpCredential smtpClient, EMailMessage message, MailClient client, MailAddress from, params MailAddress[] recipients);
    Task<bool> SendMailkitEmailAsync(EMailMessage eMail, MailAddress from, params MailAddress[] recipients);
    Task<bool> SendSimpleEmailAsync(EMailMessage message);
}
