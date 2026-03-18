using System;
using System.Collections.Generic;
using System.Text;

namespace BizLayer.Domain
{
    public class PatientSympotmDetails
    {
        public int SNO { get; set; }
        public long PsdSeqId { get; set; }
        public long SymHeaderSeqId { get; set; }
        public string SymptomName { get; set; }
        public string duration { get; set; }
        public long SymptomId { get; set; }
        public string Remarks { get; set; }
    }
}
