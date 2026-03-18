using System;
using System.Collections.Generic;
using System.Text;

namespace BizLayer.Domain
{
    public class PatientMedicalHistory
    {
        public long SeqID { get; set; }
        public string PatinetID { get; set; }
        public string VisitID { get; set; }
        public long HistoryID { get; set; }
        public string MedicalHistory { get; set; }
        public string Duration { get; set; }
        public string Remark { get; set; }
        public DateTime CreateDate { get; set; }
        public string CreateUser { get; set; }
    }
}
