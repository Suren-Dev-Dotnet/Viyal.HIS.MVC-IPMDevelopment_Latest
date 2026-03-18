using System;
using System.Collections.Generic;
using System.Text;

namespace BizLayer.Domain
{
    public class PatientFunctionalStatusHeader
    {
        public long SeqID { get; set; }
        public string PatientID { get; set; }
        public string VisitID { get; set; }
        public DateTime CreateDatetime { get; set; }
        public string CreateUser { get; set; }
        public DateTime ModifieDatetime { get; set; }
        public string ModifieUser { get; set; }
        public bool IsActive { get; set; }
        public string CreateDateAsString { get; set; }
    }
}
