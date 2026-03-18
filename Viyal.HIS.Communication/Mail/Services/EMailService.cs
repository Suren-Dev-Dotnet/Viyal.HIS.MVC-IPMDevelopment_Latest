
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using System.Net.Mail;
using Viyal.HIS.Communication.Mail.Model;
using MailKitSmtp = MailKit.Net.Smtp;
namespace Viyal.HIS.Communication.Mail.Services;

public class EMailService : IEmailService
{
    private readonly SmtpConfiguration? _configuration;
    private readonly ILogger _logger;

    public EMailService(ILogger<EMailService> logger, IOptions<SmtpConfiguration> options)
    {
        _logger = logger;
        _configuration = options.Value;
    }

    public async Task<bool> SendEmailAsync(SmtpCredential smtpClient, EMailMessage message, MailClient client, MailAddress from, params MailAddress[] recipients)
    {
        return client switch
        {
            MailClient.MailKit => await SendMailkitEmailAsync(smtpClient, message, from, recipients),
            _ => await SendSystemEmailAsync(smtpClient, message, from, recipients),
        };
    }

    public async Task<bool> SendSimpleEmailAsync(EMailMessage message)
    {
        var credential = _configuration?.GetConfiguration(_configuration.Default);

        if (credential == null)
            return false;
        return await SendMailkitEmailAsync(credential, message);
    }

    public async Task<bool> SendMailkitEmailAsync(EMailMessage message, MailAddress from, params MailAddress[] recipients)
    {
        var credential = _configuration?.GetConfiguration(_configuration.Default);

        if (credential == null)
            return false;
        return await SendMailkitEmailAsync(credential, message, from, recipients);
    }

    protected async Task<bool> SendSystemEmailAsync(SmtpCredential smtpClient, EMailMessage eMail, MailAddress from, params MailAddress[] recipients)
    {
        try
        {
            var client = new SmtpClient
            {
                Host = smtpClient.Host!,
                Port = smtpClient.Port,
                EnableSsl = smtpClient.SecureSocketOptions == MailKit.Security.SecureSocketOptions.SslOnConnect,
                Credentials = new System.Net.NetworkCredential(smtpClient.UserName, smtpClient.Password),
                DeliveryMethod = SmtpDeliveryMethod.Network
            };

            await client.SendMailAsync(eMail.ToMailMessage(from, recipients));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex.Message);
            return false;
        }
        return true;
    }

    protected async Task<bool> SendMailkitEmailAsync(SmtpCredential smtpClient, EMailMessage eMail, MailAddress from, params MailAddress[] recipients)
    {
        try
        {
            using var client = new MailKitSmtp.SmtpClient();
            client.Connect(smtpClient.Host, smtpClient.Port, smtpClient.SecureSocketOptions ?? MailKit.Security.SecureSocketOptions.Auto);
            client.Authenticate(smtpClient.UserName, smtpClient.Password);
            var result = await client.SendAsync(eMail.ToMailKitMessage(from, recipients));
            await client.DisconnectAsync(true);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex.Message);
            return false;
        }
        return true;
    }

    protected async Task<bool> SendMailkitEmailAsync(SmtpCredential smtpClient, EMailMessage eMail)
    {
        try
        {
            using var client = new MailKitSmtp.SmtpClient();
            client.Connect(smtpClient.Host, smtpClient.Port, smtpClient.SecureSocketOptions ?? MailKit.Security.SecureSocketOptions.Auto);
            client.Authenticate(smtpClient.UserName, smtpClient.Password);
            var result = await client.SendAsync(eMail.ToMailKitMessage());
            await client.DisconnectAsync(true);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex.Message);
            return false;
        }
        return true;
    }
}
