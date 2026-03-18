using System;
using System.Collections.Generic;
using System.Text;

namespace BizLayer.Domain
{
    public class TreatmentDiagnostic
    {
        public long TreatmentHdrSeqID { get; set; }
        public string DignosisType { get; set; }
        public string Comments { get; set; }
        public string DiagnosisName { get; set; }
        public string Remarks { get; set; }
        public long DiagnosisId { get; set; }

    }
}
