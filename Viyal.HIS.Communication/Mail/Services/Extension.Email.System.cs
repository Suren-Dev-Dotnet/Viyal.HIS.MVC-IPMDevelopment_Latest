using System.Net.Mail;
using Viyal.HIS.Communication.Mail.Model;

namespace Viyal.HIS.Communication.Mail.Services;

public static partial class Extension
{
    public static MailMessage ToMailMessage(this EMailMessage message, MailAddress from, params MailAddress[] recipients)
    {
        var msg = new MailMessage
        {
            From = from,
            Body = message.Body,
            Subject = message.Subject,
            IsBodyHtml = message.IsBodyHtml,
        };

        foreach (var item in recipients)
            msg.To.Add(item);

        return msg;
    }
}
