using System;
using System.Collections.Generic;
using System.Text;

namespace BizLayer.Domain
{
    public class InvestPickHeader
    {
        public long PicklistSeqid { get; set; }
        public string PicklistName { get; set; }
        public long InvestigationSeqid { get; set; }
        public string CreatedDatetime { get; set; }
        public string ModifiedDatetime { get; set; }
        public string CreatedUser { get; set; }
        public string ModifiedUser { get; set; }
        public long HospitalID { get; set; }
        public bool IsActive { get; set; }
    }
}
