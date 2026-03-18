using System;
using System.Collections.Generic;
using System.Text;

namespace BizLayer.Domain
{
    public class MethodInfo
    {
        public long SeqID { get; set; }
        public string MethodName { get; set; }
        public bool IsCommon { get; set; }
        public long HospitalID { get; set; }
    }
}
