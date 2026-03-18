using System;
using System.Collections.Generic;
using System.Text;

namespace BizLayer.Domain
{
    public class CommonDrugMaster
    {
        public long CDrugSeqID { get; set; }
        public string DrugName { get; set; }
        public string Category { get; set; }
        public string Uom { get; set; }
        public decimal Gst { get; set; }
        public string ScheduleType { get; set; }
        public string HSnCode { get; set; }
        public string Company { get; set; }
        public string Type { get; set; }
    }
}
