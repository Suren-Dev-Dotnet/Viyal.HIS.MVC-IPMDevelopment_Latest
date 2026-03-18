using System;
using System.Collections.Generic;
using System.Text;

namespace BizLayer.Domain
{
    public class QuestionMaster
    {
        public long QuestionsSeqid { get; set; }
        public string QuestionName { get; set; }
        public bool IsActive { get; set; }
    }
}
