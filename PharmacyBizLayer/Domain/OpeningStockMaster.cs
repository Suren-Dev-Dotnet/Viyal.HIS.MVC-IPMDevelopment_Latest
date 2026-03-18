using System;
using System.Collections.Generic;
using System.Text;

namespace PharmacyBizLayer.Domain
{
    public class OpeningStockMaster
    {
        public long PH_OPSEQID { get; set; }
        public int PH_DRUG_CODE { get; set; }
        public string PH_OLDDRUGCODE { get; set; }
        public string PH_DRUGBRANDNAME { get; set; }
        public decimal PH_DRUG_OPSTOCK { get; set; }
        public string PH_DRUG_BATCHNO { get; set; }
        public string PH_DRUG_EXPIRYDT { get; set; }
        public string PH_DRUG_UOM { get; set; }
        public int PH_DRUG_STOREID { get; set; }
        public string PH_DRUG_STOCK_TAKEDATE { get; set; }
        public decimal PH_DRUG_DAMAGE_QTY { get; set; }
        public string PH_SUBSTORENAME { get; set; }
        public bool PH_ISMAINSTORE { get; set; }
        public string PH_DRUG_MOVEMENT_DONE { get; set; }
        public string PH_DRUG_MOVEMENT_STARTDATE { get; set; }
        public string PH_OPSTOCKHASHCODE { get; set; }
        public long HospitalId { get; set; }
        public string PH_CreatedDatetime { get; set; }
        public string PH_ModifiedDatetime { get; set; }
        public string PH_CreatedUser { get; set; }
        public string PH_ModifiedUser { get; set; }
        public bool PH_IsActive { get; set; }
        public string PH_Drug_Strength { get; set; }
        public string PH_PackType { get; set; }
        public decimal PH_PackQty { get; set; }
        public decimal PH_StockQty { get; set; }
        public decimal PH_StockRate { get; set; }
        public decimal PH_StockValue { get; set; }
        public decimal PH_MRP { get; set; }
        public string PH_ItemCatShortCode { get; set; }
        public string PH_ItemCatName { get; set; }
        public string Action { get; set; }
        public string Draft_HdrSeqId { get; set; }
        public string Draft_DtlSeqId { get; set; }
        public string PH_ItemBrandName { get; set; }
        public long PH_Manufacture { get; set; }
        public string PH_ManufactureName { get; set; }
        public string PH_Spec { get; set; }
        public string PH_Model { get; set; }
        public string PH_ModelNo { get; set; }
    }
}
