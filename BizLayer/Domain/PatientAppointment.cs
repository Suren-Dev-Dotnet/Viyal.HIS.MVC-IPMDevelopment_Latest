using System;
using System.Collections.Generic;
using System.Text;

namespace BizLayer.Domain
{
    public class PatientAppointment
    {
        public long SeqID { get; set; }
        public long DoctorID { get; set; }
        public long HospitalID { get; set; }
        public long PatientSeqID { get; set; }
        public long SlotId { get; set; }
        public string ConsultationType { get; set; }
        public int Status { get; set; }
        public string CallDuration { get; set; }
        public bool IsAppointmentEnd { get; set; }
        public string CreatedDate { get; set; }
        public string ModifiedDate { get; set; }
        public string CreateUserID { get; set; }
        public string ModifiedUser { get; set; }
        public string VisitID { get; set; }
        public long OthersSeqID { get; set; }
    }
}
