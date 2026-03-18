using System;
using System.Collections.Generic;
using System.Text;

namespace BizLayer.Domain
{
    public class OrderTestDetails
    {        
            public long SNo { get; set; }
            public long TestID { get; set; }
            public string TestName { get; set; }
            public int LIS_PROFILEID { get; set; }
            public DateTime RESULTENTERED_DATETIME { get; set; }
            public DateTime LIS_VERIFYDTTM { get; set; }
            public string Status { get; set; }

        }
    }
