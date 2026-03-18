using System;
using System.Collections.Generic;
using System.Text;

namespace BizLayer.Domain
{
    public class PatientDiagnosisDetail
    {
        public long DetailSeqid { get; set; }
        public long HeaderSeqid { get; set; }
        public long DiagnosisId { get; set; }
        public string DiagnosisName { get; set; }
        public string Remarks { get; set; }
        public bool IsActive { get; set; }
    }
}
