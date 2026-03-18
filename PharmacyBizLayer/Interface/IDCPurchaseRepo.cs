using PharmacyBizLayer.Domain;
using System;
using System.Collections.Generic;
using System.Text;

namespace PharmacyBizLayer.Interface
{
    public interface IDCPurchaseRepo
    {
        long CreateNewDcHeader(DcHeaderInfo dcHeaderInfo);
        long CreateNewDcDeatils(DcDeatilsInfo dcDeatilsInfo);
        long IsSupplierDcPurchaseExist(string DcPurchaseNumber,long HospialId);
        List<DcHeaderInfo> GetTop100DcPurchase(long HospitalId,long ClinicID);
        List<DcDeatilsInfo> GetDcDrugDeatilsBySeqID(long SeqID);
        List<DcDeatilsInfo> GetDCDrugDeatilsBySupplier(int SeqID);
        List<DcDeatilsInfo> GetDCDrugDeatilsByDcSeqIDList(string SeqIDList);
        long UpdateDCDrugDtlBySeqID(long SeqID);
        List<DcDeatilsInfo> GetDCDrugDeatilsBySupplierAndDrug(int SeqID, string SearchTream);
        List<DcHeaderInfo> GetSupplierTop100DcPurchase(long SupplierID, long ClinicID);
        long UpdateDcHeaderByDCNumber(DcHeaderInfo dcHeaderInfo);
        long UpdateDcDrugDeatilsBySeqID(DcDeatilsInfo dcDeatilsInfo);
        int GetInvoiceCountByDcSeqID(long DcSeqID);
        List<PurchaseCostInfo> GetPrevoiusPurchaseCost(int DrugCode);
        List<DCDrugCost> GetPrevoiusDcPurchaseCostByDrug(int DrugCode);
        #region ABdullah
        List<DcHeaderInfo> GetDcNumberDetailsBySearch(long HospitalId, string Search, long SupplierId, long ClinicID);
        #endregion
    }
}
