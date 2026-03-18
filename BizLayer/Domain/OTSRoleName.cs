using System;
using System.Collections.Generic;
using System.Text;


namespace BizLayer.Domain
{
    public class OTSRoleName
    {

        public long SeqId { get; set; }
        public string? RoleName { get; set; }
        public bool IsActive { get; set; }
        public long HospitalID { get; set; }
        public string CreatedUser { get; set; }
        public string ModifiedUser { get; set; }

        public string CreatedDatetime { get; set; }
        public string ModifiedDatetime { get; set; }  

    }
}
