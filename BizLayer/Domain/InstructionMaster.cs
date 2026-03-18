using System;
using System.Collections.Generic;
using System.Text;

namespace BizLayer.Domain
{
    public class InstructionMaster
    {
        public long SeqID { get; set; }
        public string Instruction { get; set; }
        public DateTime CreateDate { get; set; }
        public string CreateUser { get; set; }
    }
}
