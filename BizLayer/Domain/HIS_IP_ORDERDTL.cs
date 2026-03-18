using System;
using System.Collections.Generic;
using System.Text;

namespace BizLayer.Domain
{
    public class HIS_IP_ORDERDTL
    {
        public int HIS_IP_ORDER_TRANSID { get; set; }
        public int HIS_IP_PatAdmissionID { get; set; }
        public int HIS_IP_ORDERID { get; set; }
        public int HIS_IP_BedID_whileOrder { get; set; }
        public int HIS_IP_ORDER_TestID { get; set; }
        public string HIS_IP_Order_Trans_Dt { get; set; }
        public bool HIS_IP_ORDER_isStat { get; set; }
        public int HIS_IP_OrdQty { get; set; }
        public decimal HIS_IP_OrdPrice { get; set; }
        public decimal HIS_IP_Ord_RowTotal { get; set; }
        public bool HIS_IP_ORDER_CancelFlag { get; set; }
        public string HIS_IP_LocationId { get; set; }
        public int HIS_IP_Order_DocID { get; set; }
        public int HIS_IP_OrderCreatedUserCode { get; set; }
        public string HIS_IP_OrderCreatedDttime { get; set; }
        public string VisitDoctorDate { get; set; }
        public bool ISPACKAGE { get; set; }
        public string UPDATE_USER { get; set; }
        public string UPDATE_DATETIME { get; set; }
        public bool HIS_Radiology_Pending { get; set; }
        public bool HIS_Radiology_Collected { get; set; }
        public bool HIS_Radiology_Authenticate { get; set; }
        public bool HIS_Radiology_ReportinProgress { get; set; }
        public bool HIS_Radiology_Printed { get; set; }
        public int HIS_Template_ID { get; set; }
        public string HIS_Template_Name { get; set; }
        public string HIS_TEMPLATE_SUMMARY { get; set; }
        public int HIS_OP_Orderid { get; set; }
    }
}
