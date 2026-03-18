using System;
using System.Collections.Generic;
using System.Text;

namespace BizLayer.Domain
{
    public class PatHealthHabitHeader
    {
        public long PatHabitsSeqID { get; set; }
        public long HistorySeqID { get; set; }
        public string PatientId { get; set; }
        public string VisitId { get; set; }
        public string CreateDatetime { get; set; }
        public string CreatedUser { get; set; }
        public string ModifieDatetime { get; set; }
        public string ModifiedUser { get; set; }
    }
}
