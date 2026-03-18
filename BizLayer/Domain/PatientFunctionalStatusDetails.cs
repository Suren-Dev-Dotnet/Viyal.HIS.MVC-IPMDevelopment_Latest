using System;
using System.Collections.Generic;
using System.Text;

namespace BizLayer.Domain
{
    public class PatientFunctionalStatusDetails
    {
        public long SeqID { get; set; }
        public long HeaderSeqID { get; set; }
        public string FunctionalStatus { get; set; }
        public string Comments { get; set; }
    }
}
