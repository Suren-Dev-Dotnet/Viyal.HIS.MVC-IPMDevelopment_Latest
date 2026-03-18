using System;
using System.Collections.Generic;
using System.Text;

namespace BizLayer.Domain
{
    public class PatientFinalDignosisHeader
    {
        public long SeqID { get; set; }
        public string PatientID { get; set; }
        public string VisitID { get; set; }
        public string CreateDatetime { get; set; }
        public string CreateUser { get; set; }
        public DateTime ModifieDatetime { get; set; }
        public string ModifieUser { get; set; }
        public long HospitalID { get; set; }
        public bool IsActive { get; set; }
    }
}
