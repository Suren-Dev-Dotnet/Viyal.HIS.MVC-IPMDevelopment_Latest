using System;
using System.Collections.Generic;
using System.Text;

namespace PharmacyBizLayer.Domain
{
    public class DrugMaster
    {
        public long PH_ITEM_DrugCode { get; set; }
        public string? PH_ITEM_DRUGNAME_BRAND { get; set; }
        public string? PH_ITEM_DRUG_GENERIC { get; set; }
        public string? PH_ITEM_NOTES { get; set; }
        public string? PH_ITEM_DRUG_CATEGORY { get; set; }
        public string? PH_ITEM_DRUG_UOM { get; set; }
        public long PH_ITEM_DRUG_CatID { get; set; }
        public string? PH_ItemCatName { get; set; }
        public string? PH_ITEM_PACKAGE { get; set; }
        public long PH_ITEM_DRUG_QTY { get; set; }
        public string? PH_ITEM_HSNCODE { get; set; }
        public string? PH_ITEM_GST { get; set; }
        public long PH_ITEM_MANUFACTURE { get; set; }
        public string? PH_ITEM_MANUFACTURENAME { get; set; }
        public string? PH_ITEM_EXPIRYDATE { get; set; }
        public string? PH_ITEM_SCHEDULETYPE { get; set; }
        public string? PH_ITEM_STRENGTH { get; set; }
        public string? PH_ITEM_STRENGTH_VALUE { get; set; }
        public string? PH_ITEM_RACK { get; set; }
        public string? PH_ManufactureName { get; set; }
        public string? PH_ITEM_DRUG_FORM_Name { get; set; }
        public string? PH_DrugFormName { get; set; }
        public long PH_ITEM_DRUG_FORMId { get; set; }
        public long PH_ITEM_DRUG_FORM { get; set; }
        public decimal PH_ITEM_DRUG_VAT { get; set; }
        public string? PH_ItemCatShortCode { get; set; }
        public SubstanceMapping[] substanceMappings { get; set; }

        public string? PH_UOM { get; set; }

        public bool? IsReagent { get; set; }
        public string? PH_BrandName { get; set; }

        public bool? PH_ITEM_ISACTIVE { get; set; }

        public long PH_ITEM_DRUG_MIN_QTY { get; set; }

        #region Migrate_Field
        public long PH_ITEM_OldDrugCode { get; set; }
        #endregion
    }
}
