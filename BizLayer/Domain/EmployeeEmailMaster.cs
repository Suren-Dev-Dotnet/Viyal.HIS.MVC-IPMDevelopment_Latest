using System;
using System.Collections.Generic;
using System.Text;

namespace BizLayer.Domain
{
    public class EmployeeEmailMaster
    {
        public long SNO { get; set; }
        public long SeqId { get; set; }
        public string EmployeeEmail { get; set; }
        public bool IsActive { get; set; }
    }
}
