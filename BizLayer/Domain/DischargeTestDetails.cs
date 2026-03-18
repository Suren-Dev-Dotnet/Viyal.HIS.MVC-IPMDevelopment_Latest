using System;
using System.Collections.Generic;
using System.Text;

namespace BizLayer.Domain
{
    public class DischargeTestDetails
    {
        public string TestName { get; set; }
        public int TestId { get; set; }
        public int ServiceId { get; set; }
        public int ProfileID { get; set; }
        public bool IsProfile { get; set; }
        public int HIS_OP_Orderid { get; set; }
        public string OrderDate { get; set; }
        public string TestResult { get; set; }
    }
}
