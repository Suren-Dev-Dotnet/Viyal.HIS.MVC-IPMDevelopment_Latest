using PharmacyBizLayer.Domain;
using System;
using System.Collections.Generic;
using System.Text;

namespace PharmacyBizLayer.Interface
{
    public interface IPurchaseOrderRepo
    {
        long CreateNewPurcahseOrder(PurchaseOrderHeader purchaseOrderHeader);
        long CreateNewPurchaseOrderDtl(PurchaseOrderDtl purchaseOrderDtl);
        List<PurchaseOrderHeader> GetPurchaseOrderBySeqID(long SeqID);
        List<PurchaseOrderDtl> GetPurchaseOrderDtlBySeqID(long SeqID);
        List<PurchaseOrderHeader> GetPurchaseOrderTop100(long HospitalId, long ClinicID);
        List<PurchaseOrderText> GetPurchaseOrderText();
        List<ClientDeatilsInfo> GetClientDeatils();
        List<PurchaseOrderDtl> GetPurchaseOrderDrugBySupplierID(int SuplierID);
        List<PurchaseOrderDtl> GetPurchaseOrderDrugBySeqID(long SeqID);
        long UpdatePurchaseOrderBySeqID(PurchaseOrderHeader purchaseOrderHeader);
        long DeletePurchaseOrderBySeqID(long SeqID);
        List<PurchaseOrderHeader> GetSupllierPurchaseOrderTop100(long SuplierID ,long HospitalId, long ClinicID);
        long UpdatePurchaseDtlBySeqID(long SeqID);
        #region Habib
        List<ClientDeatilsInfo> GetClientDetailsByWarehouseId(long WarehouseId,long HospitalId);
        #endregion
        #region ABdullah
        List<PurchaseOrderHeader> GetPoNumberDetails(long HospitalId, long Search, long SupplierId, long ClinicID);
        List<ClientDeatilsInfo> GetWarehouseDeatilsByStoreName(string StoreName, long HospitalId); 
        #endregion
    }
}
