using System;
namespace BizLayer.Domain
{
    public class PowerBiReportServerDetails
    {
        public string ServerName { get; set; }
        public string Reports { get; set; }
        public string Report { get; set; }
        public string ReportParent { get; set; }
        public string ReportName { get; set; }
        public string Keyword { get; set; }
        public bool IsActive { get; set; }
        public string Link { get; set; }
        public long HospitalID { get; set; }
        public long ClinicID { get; set; }
    }
}