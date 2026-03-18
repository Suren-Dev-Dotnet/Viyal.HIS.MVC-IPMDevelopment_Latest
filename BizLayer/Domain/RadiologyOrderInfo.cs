using System;
using System.Collections.Generic;
using System.Text;

namespace BizLayer.Domain
{
    public class RadiologyOrderInfo
    {
        public string TestName { get; set; }
        public string OrderID { get; set; }
        public string OrderDate { get; set; }
        public string Radio_Modality { get; set; }
    }
}
