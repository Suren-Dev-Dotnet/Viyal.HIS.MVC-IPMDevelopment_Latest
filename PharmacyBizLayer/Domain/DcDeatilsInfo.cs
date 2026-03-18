using System;
using System.Collections.Generic;
using System.Text;

namespace PharmacyBizLayer.Domain
{
    public class DcDeatilsInfo
    {
        public long PH_DCDTL_SEQID { get; set; }
        public int PH_DC_SEQID { get; set; }
        public int PH_DCDTL_DOCNO { get; set; }
        public int PH_DCDTL_DRUGCODE { get; set; }
        public string PH_DCDTL_DRUGUOM { get; set; }
        public string PH_DCDTL_DRUGBATCHNO { get; set; }
        public string PH_DCDTL_DRUGEXPIRY { get; set; }
        public int PH_DCDTL_RECVDQTY { get; set; }
        public int PH_DCDTL_BONUSQTY { get; set; }
        public decimal PH_DCDTL_RATEEACH { get; set; }
        public decimal PH_DCDTL_AMOUNT { get; set; }
        public bool PH_DCDTL_MOVEDTO_CSTOCK { get; set; }
        public string PH_DCDTL_POBYREF { get; set; }
        public bool PH_DCDTL_ISACTIVE { get; set; }
        public string PH_DCDTL_COMPANY { get; set; }
        public decimal GST { get; set; }
        public string PH_ITEM_DRUGNAME_BRAND { get; set; }
        public decimal MRP { get; set; }
        public bool IsMovedInvoice { get; set; }
        public string DcNumber { get; set; }
        public decimal DiscountAmt { get; set; }
        public decimal DiscountPrec { get; set; }
        public string PH_ITEM_DRUG_UOM { get; set; }
        public int PH_ITEM_DRUG_QTY { get; set; }
    }
}
