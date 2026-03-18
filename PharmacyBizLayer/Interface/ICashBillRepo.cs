using BizLayer.Domain;
using PharmacyBizLayer.Domain;
using PharmacyBizLayer.Repo;
using System;
using System.Collections.Generic;
using System.Text;

namespace PharmacyBizLayer.Interface
{
    public interface ICashBillRepo
    {
        int CreateNewCashBillHeader(CashBillPatInfo cashBillPatInfo);
        int CreateNewCashBillDetails(CashBillDeatilsInfo cashBillDeatilsInfo);
        int InsertStockMovement(StockMovement stockMovement);
        int UpdateCurrentStockMinus(int Stock, string StoreName, string Batch, int DrugCode, string Remarks, string Reference);
        #region ToUpdateStockWithMRP_Rate Habib 21/10/2021
        int UpdateCurrentStock_With_PurCost_MRP(int Stock, decimal PurchaseCost, decimal MRP, string StoreName, string Batch, int DrugCode, string Remarks, string Reference);
        #endregion
        List<CurrentStockTimeStamp> GetTimeStampByBatch(string Batch, int DurgCode, string StoreName);
        List<CurrentStockTimeStamp> GetTimeStampByTimeStamp(string Batch, int DurgCode, string StoreName, byte[] LastTimeUpdate);
        long GetCashBillNo();
        List<BillHeader> GetCashBillHeaderByBillNo(long BillNumber);
        List<SalesInfo> GetSalesReturnDtlforPrintByBillNo(long BillNumber,long HospitalID);

        
        List<BillHeader> GetBillnumberSearchbyClinicID(long BillNumber, long ClinicId);
        List<CashBillDeatilsInfo> GetCashBillDeatilsByBillNo(long BillNumber);
        int UpdateBillConfig(long BillNo);
        List<BillHeader> GetLast100BillHeader(long HospitalID, string StoreName, long ClinicID);
        int UpdateBillCancel(long BillNo);
        int UpdateBillDeatilsCancel(long BillNo);
        List<BillHeader> GetCashBillBySearch(string Search, long ClinicID);
        int CreateStorePinDeatils(long userSeqid, string StoreName, long StoreCode);
        int UpdateStorePinDeatils(long userSeqid, string StoreName, long StoreCode);
        List<DispensePin> GetStorePinDeatils();
        List<DispensePin> GetStorePinDeatilsByUserId(long userSeqid);
        List<PatientDeatils> GetPatDeatilsBySearch(string Search,string StoreName,long HospitalId);
        int UpdatePackQtyINDrugMaster(int DrugCode, int PackQty);
        int UpdateGSTDrugMasterByCode(int DrugCode, decimal Gst);
        #region Habib
        List<CashBillPatInfo> GetScheduleTypeReportData(string ScheduleType, string FromDate, string ToDate , string StoreName);
        List<HIS_Pat_AdmissionMain> GetIPDetailsByPatientID(string PatientID);
        int GetMaxIPOrderId_Config();
        int CreateNewHIS_IP_Order(HIS_IP_ORDER hIS_IP_ORDER);
        long CreateNewHIS_IP_OrderDtl(HIS_IP_ORDERDTL hIS_IP_ORDERDTL);
        int UpdateIPOrder_Config(int HIS_IPOrderId);
        int GetTestId_PHARM();
        //To check is Due availale for Bill No - Habib 13/09/2021
        bool IsDueBillByBillNo(long BillNo);
        #endregion
        #region ABdullah
        List<BillHeader> GetDispenseBillBySearch(long HospitalID, string BillNo,long ClinicID);
        string GetDispnesePurchaseExpiry(long HospitalId, long WareHouse);
        List<ClientWarehouseMapping> GetNoDueDetailsByHospitalId(long HospitalId, long WareHouse);
        #endregion
        #region Selvendiran
        List<BillHeader> GetDispenseBillBySearchAllCondtion(long HospitalID, string SearchTearm, long ClinicID);
        List<BillHeader> GetLast100CanceledBills(long HospitalID, string StoreName);
        List<BillHeader> GetLast100CanceledBillsByDate(long HospitalID, string StoreName, string FromDt, string ToDt);
        List<FreeDispanseInfo> GetFreeDispaneReport(long HospitalID, string FromDt, string ToDt);
        List<FreeDispanseInfo> GetFreeDispaneReportByStoreName(long HospitalID, string FromDt, string ToDt, string StoreName);
        List<PatientDeatils> GetOtcDetailsBywareHouse(string StoreName, long HospitalId);
        List<PatientDeatils> GetOtcDetailsByBillNo(long BillNo, long Hospital);
       long GetMaxBillNoForOTC( long Hospital);
        List<BillHeader> GetReprintDetailsByDate(long HospitalId, string BillNo, string BillSearch,
            string FromDate, string ToDate, string StoreName, int PageIndex, int PageSize, out int RecordCount, long ClinicId);
        List<BillHeader> GetOtcEditPatDetails(long HospitalId, long BillNo);
        long UpdateOtcPatDetails(long HospitalId, BillHeader billHeader);
        long CreateIntentDetails(IntentDetails intentDetails, long HospitalId);

        List<IntentDetails> GetIntentDetailsByHospitalId(long HospitalId);
        List<IntentDetails> GetIntentDetailsBySeqId(long SeqId);
        List<IntentDetails> GetIntentGroupSearch(string Search , long HospitalId);
        long UpdateIntentDetails(IntentDetails intentDetails);

        #endregion

        long GetPHARM_TestIDByHospitalId(long HospitalID);
        List<CashBillDeatilsInfo> GetCashBillTaxTotalByBatch(string BatchNo, long HospitalId);
        List<CashBillDeatilsInfo> GetCashBillTaxTotalByBatchForBillingClinic(string BatchNo, long HospitalId, long Clinicid);
        List<CashBillHeaderInfo> GetCashBillHeaderByBatch(string BatchNo, long HospitalId);
        List<CashBillHeaderInfo> GetCashBillHeaderByBatchForBillingClinic(string BatchNo, long HospitalId, long Clinicid);
        bool UpdatePatientInDispense(CashBillPatInfo cashBillPatInfo);
        List<BillHeader> GetEditPatientDetailsByBillNo(long HospitalId, long BillNo);
        int UpdateCompanyByBillNo(int BillNo, int CompanyID, string ComapnyName);
        int UpdatePharmacyPatDeatilsByPatID(string Gender, string Name, string Age, string PatID, string Releation);
        long IsPharmacyBillExists(long BillNo);
        List<BillHeader> GetLast100CanceledBillsByDate(long HospitalID, string StoreName, string FromDt, string ToDt, long ClinicID);
    }
}
