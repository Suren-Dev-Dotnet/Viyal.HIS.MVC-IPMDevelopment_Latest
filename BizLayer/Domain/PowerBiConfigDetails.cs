using System;
namespace BizLayer.Domain
{
    public class PowerBiConfigDetails
    {
        public string EnvID { get; set; }
        public string EnvName { get; set; }
        public string WorkspaceID { get; set; }
        public string WorkspaceName { get; set; }
        public string ReportID { get; set; }
        public string ReportName { get; set; }
        public bool IsActive { get; set; }
        public string Createdby { get; set; }
        public string CreatedDatetime { get; set; }
        public string modifiedby { get; set; }
        public string ModifiedDatetime { get; set; }
    }
}