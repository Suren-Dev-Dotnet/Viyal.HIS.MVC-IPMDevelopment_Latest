using System;
using System.Collections.Generic;
using System.Text;
using BizLayer.Interface;
using BizLayer.Domain;
using PharmacyBizLayer.Domain;

namespace PharmacyBizLayer.Interface
{
    public  interface IStockTransferRepo
    {
        List<StockTransfer> GetDrugDetailsBySearch(string search, string storeName);
        List<StockTransfer> GetDrugInfoByDrugName(string drugName, string storeName, string stockUom, string shortCode);
        //int CreateStockTransferDetails(List<StockTransfer> stockTransfers, string FromStoreName, string ToStoreName,string CreatedDatetime);
        //int CreateStockTransferDetails(StockTransfer stockTransfers, string FromStoreName, string ToStoreName, string CreatedDatetime);
        long CreateNewStockTransfer(StockTransferHeader stockTransferHeader,long HospitalId);
        long CreateNewStockTransferDeatils(StockTransferDeatils stockTransferDeatils);
        long GetTransferHeaderSeqID();
        long GetTransferDtlSeqID();
        List<StockTransferHeader> GetStockTransferHeader(long HospitalId,long ClinicID);
        List<StockTransferDeatils> GetStockTransferDetailsBySeqID(int SeqID , long HospitalId);
        long UpdateStockTransferHeader(int SeqID);
        List<StockTransferHeader> GetStockTransferHeaderBySeqID(int SeqID , long HospitalId, string FromStorName, string ToStoreName);
        List<StockTransferHeader> GetStockTransferHeaderByAddress(int SeqID, long HospitalId, string FromStorName, string ToStoreName);

        List<StockTransferDeatils> GetStockTransferReport(long HospitalId,string StDate, string EndDate, string FromStorName, string ToStoreName);
        bool IsStockTransferExists(int TransferID);
    }
}
