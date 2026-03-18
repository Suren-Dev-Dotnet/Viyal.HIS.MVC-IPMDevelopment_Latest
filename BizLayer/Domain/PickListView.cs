using System;
using System.Collections.Generic;
using System.Text;

namespace BizLayer.Domain
{
    public class PickListView
    {
        public long SymPSeqID { get; set; }
        public string PickListName { get; set; }
        public long SymptomId { get; set; }
        public string Symptom { get; set; }
        public string PicklstClick { get; set; }
    }
}
