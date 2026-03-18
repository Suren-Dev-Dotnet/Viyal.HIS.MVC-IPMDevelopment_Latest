using System;
using System.Collections.Generic;
using System.Text;
using PharmacyBizLayer.Domain;

namespace PharmacyBizLayer.Interface
{
   public interface IPurchaseRepo
    {
        List<DrugMaster> GetDrugDeatilsBypurchase(long DrugPurchases);
        long InsertPurchaseOrder(PurchaseOrder purchaseOrder, string CreatedDatetime, long PH_ITEM_HEADERID, long Hospitalid);
        long CreatePurchaseOrderHDR(PurchaseOrder purchaseOrder, string CreatedDatetime);
        List<PurchaseOrder> GetSupplierNameBySearch(string Search, long HospitalId);
        List<DrugMaster> GetDrugDetailsBySearch(string Search);
        List<PurchaseOrder> GetSupplierDataBySupplierName(string SupplierName, long PH_ITEM_HEADERID);
        List<PurchaseActivities> GetPurchaseOrderByHospitalId();
        List<PurchaseOrder> GetPurchaseDetailsbyHeaderId(long PH_ITEM_HEADERID);
        long UpdatePurchaseOrder(PurchaseOrder purchaseOrder, string PH_ITEM_MODIFIDEDDATETIME, long PH_ITEM_HEADERID);
        long DeletePurchaseDrugDetails( string PH_ITEM_DRUGNAME_BRAND, long PH_ITEM_HEADERID);
        List<DrugMaster> GetDrugBySearch(string Search, long HospitalID);
        List<DrugInfo> GetPurDrugByDrugCode(int DrugCode, long HospitalID);
    }
}
