using System;
using System.Collections.Generic;
using System.Text;

namespace PharmacyBizLayer.Domain
{
    public class InstrumentInvoiceDetail
    {
        public long PH_INDTL_SEQID { get; set; }
        public long PH_IN_SEQID { get; set; }
        public string PH_INDTL_DOCNO { get; set; }
        public int PH_INDTL_INSTRUMENTCODE { get; set; }
        public string PH_INDTL_DRUGUOM { get; set; }
        public string PH_INDTL_MODELNAME { get; set; }
        public string PH_INDTL_MODELNO { get; set; }
        public string PH_INDTL_COMPANYNAME { get; set; }
        public int PH_INDTL_RECVDQTY { get; set; }
        public int PH_INDTL_BONUSQTY { get; set; }
        public decimal PH_INDTL_RATEEACH { get; set; }
        public decimal PH_INDTL_AMOUNT { get; set; }
        public bool PH_INDTL_MOVEDTO_CSTOCK { get; set; }
        public string PH_INDTL_POBYREF { get; set; }
        public bool PH_INDTL_ISACTIVE { get; set; }
        public decimal GST { get; set; }
        public decimal PurchaseCost { get; set; }
        public decimal BillCost { get; set; }
        public decimal PurAmount { get; set; }
        public decimal PurTaxAmount { get; set; }
        public decimal PurNetAmount { get; set; }
        public string PH_ITEM_DRUGNAME_BRAND { get; set; }
    }
}
