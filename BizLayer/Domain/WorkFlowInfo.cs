using System;
using System.Collections.Generic;
using System.Text;

namespace BizLayer.Domain
{
    public  class WorkFlowInfo
    {
        public long? OrderID { get; set; }
        public string? OrderDate { get; set; }
        public string? OrderPatID { get; set; }
        public string? Name { get; set; }
        public int? LIS_PENDINGSAMPLE { get; set; }
        public int? LIS_REPORTPRINTED { get; set; }
        public string? VisitID { get; set; }
        public string? CreateDt { get; set; }
        public int? LIS_TOTALSAMPLE { get; set; }
        public int? LIS_COLLECTEDSAMPLE { get; set; }
        public int? OrderType { get; set; }
        public string? IsReported { get; set; }
        public string? PatOrderID { get; set; }
        public string? PatientName { get; set; }
        public string? RELATION_NAME { get; set; }
        public long? ClinicID { get; set; } //add new ticketno 225
    }
}
