using System;
using System.Collections.Generic;
using System.Text;

namespace BizLayer.Domain
{
    public class PatientSurgicalHistory
    {
        public long SeqID { get; set; }
        public string PatientID { get; set; }
        public string VisitID { get; set; }
        public long HistoryID { get; set; }
        public string SurgicalHistory { get; set; }
        public string Comments { get; set; }
        public string CreateUser { get; set; }
    }
}
