using System.Collections.Generic;
using PharmacyBizLayer.Domain;

namespace PharmacyBizLayer.Interface
{
    public interface ISalesReturnRepo
    {
        List<SalesReturn> GetRetBillDrugDetailByBillNo(long BillNo, string storeName);
        List<SalesReturn> GetSalesRetDetailByBillNo(long BillNo);
        long CreateSalesReturnHDR(SalesInfo salesInfo, long HospitalId);
        long CreateSalesReturnDTL(SalesInfo salesInfo);
        List<SalesReturn> GetStoreDeatailsByHospitalId(long HospitalID);
        List<ReturnBillHeader> GetRetBillHeaderByBillNo(long BillNo, long HospitalId);
        List<ReturnBillHeader> GetRetBillHeaderByBillNoandClinic(long BillNo, long HospitalId, long ClinicID);
        List<ReturnBillDeatils> GetReturnDtlByBillNo(long BillNo, long HospitalId);
        List<ReturnBillDeatils> GetReturnDtlByBillNoandClinic(long BillNo, long HospitalId, long ClinicID);
        List<ReturnBillHeader> GetRetBillHeaderByDispenseBillNo(long BillNo, long HospitalId);
        List<ReturnBillDeatils> GetReturnDtlByDispenseBillNo(long BillNo, long HospitalId);
        List<ReturnBillHeader> GetRetBillHeaderTop100(long HospitalId, long ClinicID);
        List<ReturnQtyInfo> GetRetrunBillQtyByCSHBill(long BillNo);
        #region ABdullah
        List<ReturnBillHeader> GetRetBillDetailByBillNo(long BillNo, long HospitalId);
        List<ReturnBillHeader> GetCashBillHeaderByBillNo(long BillNo, long HospitalId);
        #endregion
        #region Habib
        //06/09/2021
        List<ReturnBillHeader> GetReturnCashBillBySearch(string Search, long HospitalId,long ClinicID);
        #endregion
    }
}
