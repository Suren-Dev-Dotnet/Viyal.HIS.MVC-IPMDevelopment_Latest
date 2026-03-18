using System;
using System.Collections.Generic;
using System.Text;

namespace BizLayer.Domain
{
    public class DiseasesView
    {
        public long PickLstSeqId { get; set; }
        public string PickListName { get; set; }
        public string Diseases { get; set; }
        public long DiseasesSeqId { get; set; }
        public string DPickClick { get; set; }
    }
}
