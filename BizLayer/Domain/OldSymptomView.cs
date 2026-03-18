using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace BizLayer.Domain
{
    public class OldSymptomView
    {
        public string HistoryNotes { get; set; }
        public string PainScale { get; set; }
        public string SymptomName { get; set; }
        public string duration { get; set; }
        public long SymptomId { get; set; }
        public bool IsVerified { get; set; }
        public string Remarks { get; set; }
    }
}
