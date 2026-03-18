namespace PharmacyBizLayer.Domain
{
    public class InvoiceHeader
    {
        public long PH_IN_SEQID { get; set; }
        public string? PH_IN_DOCNO { get; set; }
        public int PH_IN_SUPID { get; set; }
        public string? PH_IN_POREFNO { get; set; }
        public string? PH_IN_UniqueKey { get; set; }
        public string? PH_IN_ENTRYDATE { get; set; }
        public int PH_IN_ITEMCOUNT { get; set; }
        public bool PH_IN_ISTOINVOICEDONE { get; set; }
        public int PH_IN_INVOiCENO { get; set; }
        public string? PH_IN_SUPP_INVNO { get; set; }
        public string? PH_IN_INV_CONVERTDT { get; set; }
        public decimal PH_IN_TOTAL_AMOUNT { get; set; }
        public string? PH_IN_CreatedUser { get; set; }
        public string? PH_IN_ModifiedBy { get; set; }
        public string? PH_IN_ModifiedDTtime { get; set; }
        public string? PH_INReceivedBy { get; set; }
        public string? PH_INWareHouse { get; set; }
        public decimal Amount { get; set; }
        public decimal Tax { get; set; }
        public decimal NetAmount { get; set; }
        public long HospitalID { get; set; }
        public string? DisType { get; set; }
        public decimal DiscountValue { get; set; }
        public decimal DiscountAmt { get; set; }
        public string? InvoiceType { get; set; }
        public string? InvoiceGSTType { get; set; }
        public string? PH_SupplierName { get; set; }
        public long HIS_PH_STOREMASTER { get; set; }
        public long PH_DraftHeaderId { get; set; }
        public string? PH_ITEM_DRUGNAME_BRAND { get; set; }
        public string? PH_INDTL_DRUGBATCHNO { get; set; }
        public string? PH_INDTL_DRUGEXPIRY { get; set; }
        public string? PackQty { get; set; }
        public decimal PurchaseCost { get; set; }
        public string? GST { get; set; }
        public string? PH_INDTL_RECVDQTY { get; set; }
        public string? MRP { get; set; }
        public string? Discount { get; set; }
        public string? PH_INDTL_BONUSQTY { get; set; }
        public string? Totalpack { get; set; }
        public string? TotalQty { get; set; }
        public string? TotalRate { get; set; }
        public string? purchasevalue { get; set; }
        public decimal PurAmount { get; set; }
        public string? PH_INDTL_RATEEACH { get; set; }
        public string? TGST { get; set; }
        public string? Total { get; set; }
        public long ClinicID { get; set; }


        public string? PH_Supplier_Address1 { get; set; }
        public string? PH_Supplier_Address2 { get; set; }

        public string? PH_Supplier_GSTRegNo { get; set; }
        public string? PH_Supplier_EmailId { get; set; }

        public decimal AmountAD { get; set; }

        public decimal TotalNetAmount { get; set; }

        public decimal TaxAmount { get; set; }

    }
}
