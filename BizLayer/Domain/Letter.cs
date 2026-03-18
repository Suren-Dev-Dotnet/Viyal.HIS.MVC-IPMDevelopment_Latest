using System;
using System.Collections.Generic;
using System.Text;

namespace BizLayer.Domain
{
    public class Letter
    {
        public long LetterSeqid { get; set; }
        public long PatientId { get; set; }
        public string VisitId { get; set; }
        public string LetterBody { get; set; }
        public string CreatedDatetime { get; set; }
        public string ModifiedDatetime { get; set; }
        public string CreatedUser { get; set; }
        public string ModifiedUser { get; set; }
        public bool IsActive { get; set; }
    }
}
