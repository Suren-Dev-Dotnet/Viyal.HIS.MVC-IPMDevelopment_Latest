using System;
using System.Collections.Generic;
using System.Text;

namespace BizLayer.Domain
{
    public class PatCurrentMedicine
    {
        public long SeqID { get; set; }
        public string PatientID { get; set; }
        public string VisitID { get; set; }
        public long HistoryID { get; set; }
        public string Medicine { get; set; }
        public string Duration { get; set; }
        public string Remark { get; set; }
        public DateTime CreateDate { get; set; }
        public string CreateUser { get; set; }
    }
}
