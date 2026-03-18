using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;
using System.Text.Json;
using Viyal.HIS.MVC.Models.Configuration;
using Viyal.HIS.MVC.Services.PowerBi;

namespace Viyal.HIS.MVC.Controllers.PowerBI;

[Route("api/power-bi/[Controller]")]
[ApiController]
public class AuthController : ControllerBase
{
    private readonly PbiEmbedService pbiEmbedService;
    private readonly IOptions<AzureAd> azureAd;
    private readonly IOptions<PowerBIConfig> powerBI;

    public AuthController(PbiEmbedService pbiEmbedService, IOptions<AzureAd> azureAd, IOptions<PowerBIConfig> powerBI)
    {
        this.pbiEmbedService = pbiEmbedService;
        this.azureAd = azureAd;
        this.powerBI = powerBI;
    }

    /// <summary>
    /// Returns Embed token, Embed URL, and Embed token expiry to the client
    /// </summary>
    /// <returns>JSON containing parameters for embedding</returns>
    [HttpGet]
    public string GetEmbedInfo(string reportId)
    {
        try
        {
            powerBI.Value.ReportId = reportId;
            // Validate whether all the required configurations are provided in appsettings.json
            string configValidationResult = ConfigValidatorService.ValidateConfig(azureAd, powerBI);
            if (configValidationResult != null)
            {
                HttpContext.Response.StatusCode = 400;
                return configValidationResult;
            }

            EmbedParams embedParams = pbiEmbedService.GetEmbedParams(new Guid(powerBI.Value.WorkspaceId), new Guid(powerBI.Value.ReportId));
            return JsonSerializer.Serialize(embedParams);
        }
        catch (Exception ex)
        {
            HttpContext.Response.StatusCode = 500;
            return ex.Message + "\n\n" + ex.StackTrace;
        }
    }
}

