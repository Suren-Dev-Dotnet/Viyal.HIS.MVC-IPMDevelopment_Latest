using System;
using System.Collections.Generic;
using System.Text;

namespace PharmacyBizLayer.Domain
{
    public  class DraftInfoHeader
    {
        public long SeqID { get; set; }
        public string SupplierInvoiceNumber { get; set; }
        public int SupplierID { get; set; }
        public string SupplierInvoiceDate { get; set; }
        public string InVoiceTaxType { get; set; }
        public string InvoiceType { get; set; }
        public decimal Amount { get; set; }
        public decimal Tax { get; set; }
        public decimal NetAmount { get; set; }
        public decimal TaxPrecentage { get; set; }
        public decimal Discount { get; set; }
        public string WareHouse { get; set; }
        public string CreatedDatime { get; set; }
        public string CreatedUser { get; set; }
        public string ModifiedDatetime { get; set; }
        public string ModifiedUser { get; set; }
        public long HospitalID { get; set; }
        public DateTime? InvoiceDate { get; set; }
        public string PH_SupplierName { get; set; }
        public int HIS_PH_STOREMASTER { get; set; }
        public string HIS_PH_STORENAME { get; set; }
        public long ClinicID { get; set; }  
    }
}
