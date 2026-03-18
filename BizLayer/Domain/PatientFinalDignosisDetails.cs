using System;
using System.Collections.Generic;
using System.Text;

namespace BizLayer.Domain
{
    public class PatientFinalDignosisDetails
    {
        public long SeqID { get; set; }
        public long HeaderSeqID { get; set; }
        public string FinalDignosis { get; set; }
        public long DignosisSeqID { get; set; }
    }
}
