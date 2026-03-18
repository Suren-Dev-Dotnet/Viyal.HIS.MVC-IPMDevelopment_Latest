using Microsoft.PowerBI.Api.Models;

namespace Viyal.HIS.MVC.Models.Configuration
{
    public class EmbedParams
    {
        public string Type { get; set; }

        // Report to be embedded
        public List<EmbedReport> EmbedReport { get; set; }

        // Embed Token for the Power BI report
        public EmbedToken EmbedToken { get; set; }
    }
}
