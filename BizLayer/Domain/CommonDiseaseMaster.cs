using System;
using System.Collections.Generic;
using System.Text;

namespace BizLayer.Domain
{
    public class CommonDiseaseMaster
    {
        public long DiseaseSeqid { get; set; }
        public string DiseaseName { get; set; }
        public bool IsActive { get; set; }
    }
}
