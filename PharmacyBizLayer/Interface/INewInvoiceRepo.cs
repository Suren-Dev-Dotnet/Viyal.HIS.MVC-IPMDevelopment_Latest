using PharmacyBizLayer.Domain;
using System;
using System.Collections.Generic;
using System.Text;

namespace PharmacyBizLayer.Interface
{
    public interface INewInvoiceRepo
    {
        long CreateNewDraftHeader(DraftInfoHeader draftInfoHeader);
        long CreateNewDraftDeatils(DraftDeatils draftDeatils);
        List<SupplierInfo> GetAllSupplierMaster(long HospitalID);
        List<StoreNameInfo> GetStoreName(long HospitalID);
        List<StoreNameInfo> GetStoreNameByGST(string Gst, long HospitalID, long WarehouseID);
       string GetGstnumByStore(long WarehouseID);
        List<StoreNameInfo> GetStoreNameByClinicID(long ClinicID);
        List<DrugMaster> GetDrugByDrugCode(int DrugCode, long HospitalID);
        long IsExitsSupplierInvoiceNum(string InvoiceNumber,long HospitalId);
        List<DraftInfoHeader> GetTop50DraftBill(long HospitalID, long ClinicID);
        List<DraftInfoHeader> GetDraftBillSeqID(long SeqID);
        List<DraftDeatils> GetDraftDeatailsBy(long SeqID); 
        List<DraftInvoiceSummary> GetInvoiceBillGroupByTax(long SeqID);
        List<InvoiceTotalSum> GetInvoiceTotalSumBySeID(long SeqID);
        long DeleteDraftDtlBySeqID(long DtlSeqID);
        long IsExitsDrugByInvoice(long DraftSeqID, int DrugCode,string BatchNo);
        long DeleteDraftDtlByDrugCode(long DtlSeqId,int DrugCode,string BatchNo);
        long CreateNewInvoiceHeader(InvoiceHeader invoiceHeader);
        long NewInvoiceDeatils(InvoiceDeatils invoiceDeatils);
        long GetCurrentStockSeqID();
        long UpdateCurrentStockInConfig(long CurrentSeqID);
        long CreateNewStock(CurrentStockInfo currentStockInfo);
        long IsSupplierInvoiceExist(string InvoiceNumber,long HospitalId);
        long DeleteSupplierInvoice(string SupplierInvoiceNum);
        List<InvoiceHeader> GetTop50Invoice(long HospitalId, long ClinicID);
        List<InvoiceDeatils> GetInvoiceDrugDeatils(long SeqID);
        List<InvoiceDtlSummary> GetInvoiceDeatilsSummaryBySeqID(long SeqID);
        List<InvoiceHeader> GetSupplierTop50Invoice(long SupplierID, long HospitalID, long ClinicID);
        List<InvoiceHeader> GetSavedInvoiceDetails(long HospitalId, long ClinicID);
        List<InvoiceHeader> GetSavedInvoiceDetailsBySearch(DateTime FromDate, DateTime ToDate, string InvoiceNumber, string DrugName, string SupplierName, long HospitalID,long ClinicID);
        List<DrugFreeSearch> GetSearchSavedInvoiceDetailDrug(string PH_ITEM_DRUGNAME_BRAND, long HospitalId); 
        List<InvoiceReturnHeader> GetInvoiceRetBySeqID(long SeqID);
        List<InvoiceReturnDetails> GetInvoiceRetDeatilsBySeqID(long SeqID);
        List<InvoiceReturnHeader> GetInvoiceReturnPrint(long HospitalID);
        List<StoreNameInfo> GetBindStoreNamebyClientID(long HospitalID);
        #region Habib
        List<InvoiceHeader> GetInvoiceHeaderBySeqID(long SeqID);
        List<InvoiceHeader> GetInvoiceBySuppSeqID(long SeqID, long HospitalId, long ClinicID);
        long CreateNewInvoiceReturnHeader(InvoiceReturnHeader invoiceRetHeader);
        long CreateNewInvoiceReturnDeatils(InvoiceReturnDetails invoiceRetDetails);
        List<InvoiceReturnDetails> GetRetInvoiceQtyByInvoiceNo(string InvoiceNo);
        #endregion
        #region Abdullah
        int GetStateDeatilsForGst(int SupplierId , long HospitalId);
        List<InvoiceHeader> GetInvoiceNumberDetailsBySearch(long HospitalId, string Search, long SupplierId, long ClinicID);
        string GetPurchaseExpiryDays(long HospitalId,long wareHouse);
        long DeleteDraftHeaderDetail(long DraftHeaderId);
        long GetDraftHeaderInvoiceNumber(string inVoiceNumber);
        long UpdateInvoiceHeader(InvoiceHeader invoiceHeader, long HospitalId);

        List<InvoiceHeader> GetInvoiceHeaderBySearch(long HospitalId, string Search, long ClinicID);
        #endregion
    }
}
