using System.Net.Mail;

namespace Viyal.HIS.Communication.Mail.Model;

public class EMailMessage
{
    public MailAddress? From { get; set; }
    public IEnumerable<MailAddress>? Recipients { get; set; }
    public string? Subject { get; set; }
    public string? Body { get; set; }
    public bool IsBodyHtml { get; set; }
    //public IEnumerable<MailAddress>? cc { get; set; }
    public IEnumerable<MailAddress> cc { get; set; } = new List<MailAddress>();
}
