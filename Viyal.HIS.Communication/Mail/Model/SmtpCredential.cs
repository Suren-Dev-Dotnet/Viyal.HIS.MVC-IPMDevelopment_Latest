using MailKit.Security;
using System.Net.Mail;

namespace Viyal.HIS.Communication.Mail.Model;

public class SmtpCredential
{
    public string? Identifier { get; set; }
    public string? Host { get; set; }
    public int Port { get; set; }

    public string? UserName { get; set; }
    public string? Password { get; set; }
    public SecureSocketOptions? SecureSocketOptions { get; set; }
    public SmtpDeliveryMethod? DeliveryMethod { get; set; }
}
