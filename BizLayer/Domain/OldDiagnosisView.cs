using System;
using System.Collections.Generic;
using System.Text;

namespace BizLayer.Domain
{
    public class OldDiagnosisView
    {
        public string Comments { get; set; }
        public bool IsVerified { get; set; }
        public long DiagnosisId { get; set; }
        public string DiagnosisName { get; set; }
        public string CreateDatetime { get; set; }
        public string DignosisType { get; set; }
        public string Remarks { get; set; }

    }
}
