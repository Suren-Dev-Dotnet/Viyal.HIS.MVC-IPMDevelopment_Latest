using System;
using System.Collections.Generic;
using System.Text;

namespace BizLayer.Domain
{
    public class ExaminationPickLstView
    {
        public string PickListName { get; set; }
        public ExaminationView[] GetExamination { get; set; }
        public string EPickClick { get; set; }
    }
}
