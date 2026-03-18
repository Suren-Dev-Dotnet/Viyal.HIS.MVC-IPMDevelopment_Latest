using System;
using System.Collections.Generic;
using System.Text;

namespace BizLayer.Domain
{
    public class CommonDiagnosisMaster
    {
        public long DiagnosisSeqid { get; set; }
        public string DiagnosisName { get; set; }
        public string ICD10 { get; set; }
        public bool IsActive { get; set; }
    }
}
