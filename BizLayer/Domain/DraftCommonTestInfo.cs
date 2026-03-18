using System;
using System.Collections.Generic;
using System.Text;

namespace BizLayer.Domain
{
    public class DraftCommonTestInfo
    {
        public long SeqID { get; set;  }
        public long TestId { get; set; }
        public string Investigation { get; set; }
        public string AcceptableName { get; set; }
        public string DisplayName { get; set; }
        public decimal Rate { get; set; }
        public decimal IPRate { get; set; }
        public long HospitalID { get; set; }
        public long ClinicID { get; set; }
    }
}
