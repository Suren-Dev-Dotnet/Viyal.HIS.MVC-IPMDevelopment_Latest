using System;
using System.Collections.Generic;
using System.Text;

namespace BizLayer.Domain
{
    public class FunPickListDetails
    {
        public long SeqID { get; set; }
        public long HeaderSeqID { get; set; }
        public string FuncationalStatus { get; set; }
        public string Comments { get; set; }
    }
}
