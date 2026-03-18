using System;
using System.Collections.Generic;
using System.Text;

namespace BizLayer.Domain
{
    public class VitalsHeader
    {
        public long VitlasSeqId { get; set; }
        public string VisitId { get; set; }
        public string PatientID { get; set; }
        public int DoctorId { get; set; }
        public string CreatedUser { get; set; }
        public string CreatedDate { get; set; }
        public string ModifiedUser { get; set; }
        public string ModifiedDate { get; set; }
        public long HospitalID { get; set; }
    }
}
