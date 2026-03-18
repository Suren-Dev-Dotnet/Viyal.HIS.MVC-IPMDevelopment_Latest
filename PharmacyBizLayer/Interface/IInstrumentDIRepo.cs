using System;
using System.Collections.Generic;
using System.Data;
using System.Text;
using PharmacyBizLayer.Domain;


namespace PharmacyBizLayer.Interface
{
    public interface IInstrumentDIRepo
    {
        List<SurgicalInstruments> GetInstrumentFromMaster(string SearchTearm, long HospitalID);
        long IsExitsSupplierInvoiceNum(string InvoiceNumber,long HospitalId);
        long IsExitsDrugByInvoice(long DraftSeqID, int DrugCode);
        long DeleteDraftDtlByDrugCode(int DrugCode);
        long CreateNewDraftDeatils(InstrumentDraftInfoDetails draftDeatils);
        long CreateNewDraftHeader(InstrumentDraftInfoHeader draftInfoHeader);
        List<InstrumentDraftInfoHeader> GetDraftBillSeqID(long SeqID,long HospitalID);
        List<InstrumentDraftInfoDetails> GetDraftDeatailsBySeqID(long SeqID);
        List<DraftInvoiceSummary> GetInvoiceBillGroupByTax(long SeqID);
        List<InvoiceTotalSum> GetInvoiceTotalSumBySeID(long SeqID);
        List<CurrentStockTimeStamp> GetTimeStampByModel(string ModelNo, int InstrumentCode, string StoreName);
        List<CurrentStockTimeStamp> GetTimeStampByTimeStamp(string ModelNo, int InstrumentCode, string StoreName, byte[] LastTimeUpdate);
        int UpdateCurrentStockMinus(int Stock, string StoreName, string ModelNo, int InstrumentCode, string Remarks);
        int InsertStockMovement(InstrumentStockMovements stockMovement);
        long GetCurrentStockSeqID();
        long CreateNewStock(InstrumentCurrentStockInfo currentStockInfo);
        long CreateNewInvoiceHeader(InstrumentInvoiceHeader invoiceHeader);
        long NewInvoiceDeatils(InstrumentInvoiceDetail invoiceDeatils);
        long DeleteSupplierInvoice(string SupplierInvoiceNum);
        List<InstrumentDraftInfoHeader> GetTop50DraftBill(long HospitalID);
        #region Habib
        int UpdateCurrentStock(InstrumentCurrentStockInfo currentStockInfo);
        List<InstrumentCurrentStockInfo> GetStockByItemId_Warehouse(long ItemId, string WarehouseName, long HospitalId);
        List<InstrumentCurrentStockInfo> GetSurgicalStockStatement(long ItemCatId,string WarehouseName,string Search,long HospitalId);
        long IsExistInvoiceNumInInvoiceHeader(string InvoiceNumber, long HospitalId);
        #endregion
    }
}
