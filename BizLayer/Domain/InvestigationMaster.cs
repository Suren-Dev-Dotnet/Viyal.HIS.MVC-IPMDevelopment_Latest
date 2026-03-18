using System;
using System.Collections.Generic;
using System.Text;

namespace BizLayer.Domain
{
    public class InvestigationMaster
    {
        public long SNO { get; set; }
        public long Investigation_Seqid { get; set; }
        public string Investigation_Name { get; set; }
        public decimal? Investigation_Rate { get; set; }
        public string CreatedDatetime { get; set; }
        public string ModifiedDatetime { get; set; }
        public string CreatedUser { get; set; }
        public string ModifiedUser { get; set; }
        public long HospitalID { get; set; }
        public bool? Isactive { get; set; }
    }
}
