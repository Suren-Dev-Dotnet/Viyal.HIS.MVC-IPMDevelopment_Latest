using System;
using System.Collections.Generic;
using System.Text;

namespace BizLayer.Domain
{
    public class CompanyIPorder
    {
        public int HIS_IP_ORDER_TestID { get; set; }
        public decimal IPRate { get; set; }
        public decimal HIS_IP_OrdPrice { get; set; }
        public decimal HIS_IP_Ord_RowTotal { get; set; }
        public int AdmitID { get; set; }
        public int HIS_IP_OrdQty { get; set; }
        public int HIS_IP_ORDERID { get; set; }
        public int PH_Bill_no { get;set; }

    }
}
