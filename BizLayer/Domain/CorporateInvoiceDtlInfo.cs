using System;
using System.Collections.Generic;
using System.Text;

namespace BizLayer.Domain
{
    public class CorporateInvoiceDtlInfo
    {
        public long HIS_TransID { get; set; }
        public string HIS_BatchID { get; set; }
        public long HIS_BillNO { get; set; }
        public string PatOrderID { get; set; }
        public string HIS_PatientID { get; set; }
        public decimal HIS_BillAMT { get; set; }
        public bool HIS_BillActive { get; set; }
        public bool HIS_Active { get; set; }
        public string HIS_CreateDt { get; set; }
        public int HIS_CREATEDBY { get; set; }
        public int HIS_MODIFYBY { get; set; }
        public string HIS_MODIFYDATE { get; set; }
        public decimal HIS_BILLRECEIVEAMT { get; set; }
        public decimal HIS_PAYMENTRECEIVEAMOUNT { get; set; }
        public string HIS_PAYMENTRECEIVEDATE { get; set; }
        public decimal HIS_WITHHELDAMOUNT { get; set; }
        public long HIS_TransHrdSeqID { get; set; }
        public long CompanyID { get; set; }
        public string FirstName { get; set; }
        public string SecondName { get; set; }
        public string BillingDate { get; set; }
    }
}
