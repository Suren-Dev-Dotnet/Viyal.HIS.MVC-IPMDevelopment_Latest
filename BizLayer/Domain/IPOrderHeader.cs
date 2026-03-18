using System;
using System.Collections.Generic;
using System.Text;

namespace BizLayer.Domain
{
    public class IPOrderHeader
    {
        public int HIS_IP_ORDERID { get; set; }
        public string HIS_IP_ORDERStartDate { get; set; }
        public string HIS_IP_PatOrderID { get; set; }
        public string HIS_IP_OrderPatID { get; set; }
        public int HIS_IP_ADMISSIONID { get; set; }
        public string HIS_IP_ORDERTYPE { get; set; }
        public string HIS_IP_OrderDt { get; set; }
        public bool HIS_IP_ORDER_PayFlag { get; set; }
        public int HIS_IP_FirstAdmitBedID { get; set; }
        public int HIS_IP_CurrentBedID { get; set; }
        public bool HIS_IP_OrderIsActive { get; set; }
        public decimal PH_Grand_total { get; set; }
        public long PH_Bill_no { get; set; }
        public long HospitalID { get; set; }
        public int HIS_OP_Orderid { get; set; }
        public long ClinicID { get; set; }
    }
}
