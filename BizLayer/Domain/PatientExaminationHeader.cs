using System;
using System.Collections.Generic;
using System.Text;

namespace BizLayer.Domain
{
    public class PatientExaminationHeader
    {
        public long SeqID { get; set; }
        public string PatientID { get; set; }
        public string VisitID { get; set; }
        public string Comments { get; set; }
        public string SpecifiComments { get; set; }
        public string CreateDatetime { get; set; }
        public string CreateUser { get; set; }
        public string ModifieDatetime { get; set; }
        public string ModifiedUser { get; set; }
        public bool IsActive { get; set; }
        public string CreatedDatetime { get; set; }
        public long HospitalID { get; set; }
    }
}
