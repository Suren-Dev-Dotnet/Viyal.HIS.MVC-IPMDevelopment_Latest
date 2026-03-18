using System;
using System.Collections.Generic;
using System.Text;

namespace BizLayer.Domain
{
    public class LabResultEditHistory
    {
        public long SeqId { get; set; }
        public int OrderId { get; set; }
        public int TestId { get; set; }
        public string LabTestBefer { get; set; }
        public string LabTestAfter { get; set; }
        public int CreatedBy { get; set; }
        public string CreateDate { get; set; }
    }
}
