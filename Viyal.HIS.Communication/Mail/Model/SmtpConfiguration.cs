namespace Viyal.HIS.Communication.Mail.Model;

public class ConfigurationScope
{
    public string? Identifier { get; set; }
    public string? Scope { get; set; }
}

public class SmtpConfiguration
{
    public const string SectionName = "smtp";

    public string? Default { get; set; }
    public SmtpCredential[]? Configurations { get; set; }
}
