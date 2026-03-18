using System;
using System.Collections.Generic;
using System.Text;

namespace BizLayer.Domain
{
    public class PatHabitDetails
    {
        public long PatHabitDtlSeqID { get; set; }
        public long PatHabitHdrSeqID { get; set; }
        public string HabitName { get; set; }
        public long HabitSeqID { get; set; }
        public string Comments { get; set; }
    }
}
