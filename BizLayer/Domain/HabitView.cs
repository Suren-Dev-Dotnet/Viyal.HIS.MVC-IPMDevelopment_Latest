using System;
using System.Collections.Generic;
using System.Text;

namespace BizLayer.Domain
{
    public class HabitView
    {
        public long PickListSeqID { get; set; }
        public string PickListName { get; set; }
        public long HabitHeaderSeqID { get; set; }
        public string Habits { get; set; }
        public long HabitSeqID { get; set; }
        public string HPicklstClick { get; set; }
    }
}
