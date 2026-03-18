namespace Viyal.HIS.Email;

public class SMTPConfiguration
{
    public string? Identifier { get; set; }
    public string? UserName { get; set; }
    public string? Password { get; set; }
    public string? DeliveryMethod { get; set; }
    public string? EnableSSL { get; set; }
    public int? Port { get; set; }
}
