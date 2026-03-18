using System;
using System.Collections.Generic;
using System.Text;

namespace BizLayer.Domain
{
    public class HIS_IP_ORDER
    {
        public int HIS_IP_ORDERID { get; set; }
        public string HIS_IP_ORDERStartDate { get; set; }
        public string HIS_IP_OrderPatID { get; set; }
        public int HIS_IP_ADMISSIONID { get; set; }
        public string HIS_IP_ORDERTYPE { get; set; }
        public string HIS_IP_OrderDt { get; set; }
        public bool HIS_IP_ORDER_PayFlag { get; set; }
        public int HIS_IP_FirstAdmitBedID { get; set; }
        public int HIS_IP_CurrentBedID { get; set; }
        public bool HIS_IP_OrdersClosed_Status { get; set; }
        public string HIS_IP_OrdersClosedDttime { get; set; }
        public string HIS_IP_OrderCreateDttime { get; set; }
        public bool HIS_IP_OrderIsActive { get; set; }
        public string HIS_IP_LocationId { get; set; }
        public string HIS_IP_Order_DocID { get; set; }
        public long PH_Bill_no { get; set; }
        public decimal PH_Grand_total { get; set; }
        public bool HIS_IS_INSORDER { get; set; }
        public bool HIS_package_pat { get; set; }
    }
}
