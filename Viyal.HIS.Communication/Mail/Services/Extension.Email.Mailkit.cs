using MimeKit;
using System.Net.Mail;
using Viyal.HIS.Communication.Mail.Model;

namespace Viyal.HIS.Communication.Mail.Services;

public static partial class Extension
{
    public static BodyBuilder BuildBody(this EMailMessage message)
    {
        var bodyBuilder = new BodyBuilder();

        if (message.IsBodyHtml)
            bodyBuilder.HtmlBody = message.Body;
        else
            bodyBuilder.TextBody = message.Body;
        return bodyBuilder;
    }
    public static MimeMessage ToMailKitMessage(this EMailMessage message, MailAddress from, params MailAddress[] recipients)
    {
        var msg = new MimeMessage();
        msg.From.Add(new MailboxAddress(from.DisplayName, from.Address));
        msg.Body = message.BuildBody().ToMessageBody();
        msg.Subject = message.Subject;
        msg.To.AddRange(recipients.Select(p => new MailboxAddress(p.DisplayName, p.Address)));
        return msg;
    }

    public static MimeMessage ToMailKitMessage(this EMailMessage message)
    {
        if (message.From == null)
            throw new ArgumentNullException(nameof(message.From));

        if (message.Recipients == null)
            throw new ArgumentNullException(nameof(message.Body));
        if (message.cc == null)
            throw new ArgumentNullException(nameof(message.Body));


        var msg = new MimeMessage();
        msg.From.Add(new MailboxAddress(message.From.DisplayName, message.From.Address));
        msg.Body = message.BuildBody().ToMessageBody();
        msg.Subject = message.Subject;
        msg.To.AddRange(message.Recipients.Select(p => new MailboxAddress(p.DisplayName, p.Address)));
        msg.Cc.AddRange(message.cc.Select(p => new MailboxAddress(p.DisplayName, p.Address)));
        return msg;
    }

    public static SmtpCredential? GetConfiguration(this SmtpConfiguration configuration, string? identifier)
    {
        return configuration.Configurations?.FirstOrDefault(p => p.Identifier == identifier);
    }
}


