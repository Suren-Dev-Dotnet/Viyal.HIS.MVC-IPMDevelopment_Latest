using System;
using System.Collections.Generic;
using System.Text;

namespace BizLayer.Domain
{
    public class WorkflowSearch
    {
        public string? Fromdate { get; set; }
        public string? Todate { get; set; }
        public string? DepartmentID { get; set; }

        public string? OrderType { get; set; }
        public string? TestID { get; set; }
        public string? PatientName { get; set; }
        public string? PatientID { get; set; }
        public string? OrderID { get; set; }
        public string? Modality { get; set; }
    }
}
