using System;
using System.Collections.Generic;
using System.Text;

namespace BizLayer.Domain
{
    public class ProcedureMaster
    {
        public long SeqID { get; set; }
        public string ProcedureName { get; set; }
        public DateTime CreateDate { get; set; }
        public string CreateUser { get; set; }
    }
}
