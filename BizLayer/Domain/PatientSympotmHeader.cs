using System;
using System.Collections.Generic;
using System.Text;

namespace BizLayer.Domain
{
    public class PatientSympotmHeader
    {
        public long PshSeqID { get; set; }
        public string PatientId { get; set; }
        public string VisitId { get; set; }
        public string HistoryNotes { get; set; }
        public string PainScale { get; set; }
        public string CreateDatetime { get; set; }
        public string CreatedUser { get; set; }
        public string ModifieDatetime { get; set; }
        public string ModifiedUser { get; set; }
        public bool IsVerified { get; set; }
        public string VisitDate { get; set; }
        public long HospitalID { get; set; }
    }
}
