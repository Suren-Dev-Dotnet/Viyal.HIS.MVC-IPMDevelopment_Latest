using System;
using System.Collections.Generic;
using System.Text;

namespace BizLayer.Domain
{
    public class ProfileRejectionMaster
    {
        public long SeqID { get; set; }
        public long DoctorID { get; set; }
        public string RejectReason { get; set; }
        public long RejectedBy { get; set; }
        public string CreatedDatetime { get; set; }
        public bool IsActive { get; set; }
    }
}
