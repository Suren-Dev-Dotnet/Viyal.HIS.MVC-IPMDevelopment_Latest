using System;
using System.Collections.Generic;
using System.Text;

namespace BizLayer.Domain
{
    public class SurgicalHistoryInfo
    {
        public long SeqID { get; set; }
        public string SurgicalHistory { get; set; }
        public long HospitalID { get; set; }
        public string CreateUser { get; set; }
    }
}
