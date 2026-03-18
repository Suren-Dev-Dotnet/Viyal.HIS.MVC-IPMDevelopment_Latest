using System;
using System.Collections.Generic;
using System.Text;

namespace BizLayer.Domain
{
    public  class DrugMasterInfo
    {
        public long SeqID { get; set; }
        public string DrugName { get; set; }
        public string Category { get; set; }
        public string Uom { get; set; }
        public decimal Gst { get; set; }
        public string ScheduleType { get; set; }
        public string HSnCode { get; set; }
        public string Company { get; set; }
        public string Type { get; set; }
        public string CreateUser { get; set; }
        public string ModifieDatetime { get; set; }
        public string ModifedUser { get; set; }
        public bool IsActive { get; set; }
        public long HospitalID { get; set; }
        public int DrugCode { get; set; }
        public string Medicine_id { get; set; }
    }
}
