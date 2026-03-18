using System;
using System.Collections.Generic;
using System.Text;

namespace BizLayer.Domain
{
    public class PatMedicalHistoryView
    {
        public long SeqID { get; set; }
        public string MedicalHistory { get; set; }
        public string Duration { get; set; }
        public string Remark { get; set; }
    }
}
