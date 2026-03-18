using System;
using System.Collections.Generic;
using System.Text;

namespace BizLayer.Domain
{
    public class DiagnosisMaterCls
    {
        public long SNO { get; set; }
        public long Diagnosis_Seqid { get; set; }
        public string Diagnosis_Name { get; set; }
        public string ICD10 { get; set; }
        public string CreatedDatetime { get; set; }
        public string ModifiedDatetime { get; set; }
        public string CreatedUser { get; set; }
        public string ModifiedUser { get; set; }
        public long HospitalID { get; set; }
        public bool? IsActive { get; set; }
    }
}
