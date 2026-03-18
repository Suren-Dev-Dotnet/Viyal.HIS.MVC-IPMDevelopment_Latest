using System;
using System.Collections.Generic;
using System.Text;

namespace BizLayer.Domain
{
    public class MedicalCouncilMaster
    {
        public long SNO { get; set; }
        public long CouncilID { get; set; }
        public string CouncilName { get; set; }
        public string CreatedDatetime { get; set; }
        public string ModifiedDatetime { get; set; }
        public string CreatedUser { get; set; }
        public string ModifiedUser { get; set; }
        public bool IsActive { get; set; }
    }
}
