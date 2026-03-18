namespace Viyal.HIS.MVC.Models.Configuration;

public class PowerBIConfig
{
    public const string Section = "PowerBI";
    // Workspace Id for which Embed token needs to be generated
    public string WorkspaceId { get; set; }

    // Report Id for which Embed token needs to be generated
    public string ReportId { get; set; }
}
