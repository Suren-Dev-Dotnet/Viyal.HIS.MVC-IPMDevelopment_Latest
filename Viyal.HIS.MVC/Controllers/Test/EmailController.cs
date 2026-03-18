using Microsoft.AspNetCore.Mvc;
using System.Net.Mail;
using Viyal.HIS.Communication.Mail.Model;
using Viyal.HIS.Communication.Mail.Services;

namespace Viyal.HIS.MVC.Controllers.Test;

[ApiController]
[Route("/test/[controller]")]
public class EmailController : ControllerBase
{
    private readonly IEmailService _emailService;
    public EmailController(IEmailService emailService)
    {
        _emailService = emailService;
    }

    [HttpGet]
    public async Task<string> Send(string key)
    {
        return await _emailService.SendSimpleEmailAsync(new EMailMessage
        {
            From = new MailAddress("balamurugan.velusamy@viyaltech.com", "Bala Murugan"),
            Recipients = new[] { new MailAddress("firemechbalamurugan@live.com", "Balagan") },
            Body = "<h1>Welcome Email</h1>",
            IsBodyHtml = true,
            Subject = "Testing E-Mail"

        }) ? "Send Successfully" : "Sending failed";
    }
}
