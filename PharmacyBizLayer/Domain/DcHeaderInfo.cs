using System;
using System.Collections.Generic;
using System.Text;

namespace PharmacyBizLayer.Domain
{
    public class DcHeaderInfo
    {
        public long PH_DC_SEQID { get; set; }
        public string PH_DC_DOCNO { get; set; }
        public int PH_DC_SUPID { get; set; }
        public string PH_DC_POREFNO { get; set; }
        public string PH_DC_UniqueKey { get; set; }
        public string PH_DC_ENTRYDATE { get; set; }
        public int PH_DC_ITEMCOUNT { get; set; }
        public bool PH_DC_ISTOINVOICEDONE { get; set; }
        public int PH_DC_INVOiCENO { get; set; }
        public string PH_DC_SUPP_INVNO { get; set; }
        public string PH_DC_INV_CONVERTDT { get; set; }
        public decimal PH_DC_TOTAL_AMOUNT { get; set; }
        public string PH_DC_CreatedUser { get; set; }
        public string PH_DC_ModifiedBy { get; set; }
        public string PH_DC_ModifiedDTtime { get; set; }
        public decimal PH_DC_InvoiceAmt { get; set; }
        public decimal PH_DC_InvoiceTax { get; set; }
        public decimal PH_DC_InvoiceTotalAmt { get; set; }
        public string PH_SupplierName { get; set; }
        public string DcTaxType { get; set; }
        public int PH_SupplierID { get; set; }
        public string WareHouse { get; set; }
        public long HospitalID { get; set; }
        public string Status { get; set; }
        public int Order { get; set; }
        public long ClinicID { get; set; }
    }
}
