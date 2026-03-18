using System;
using System.Collections.Generic;
using System.Text;
using PharmacyBizLayer.Domain;

namespace PharmacyBizLayer.Interface
{
    public interface ICurrentStockRepo
    {
        List<CurrentStockInfo> GetCurrentStockDetailsBySearch(string storeName, string search);
        List<CurrentStockInfo> GetStockStatementProductList(long ItemCatId, string StoreName, string Search, long HospitalId, long ClinicId);
        List<CurrentStockInfo> GetLabreagentStatementProductList(long ItemCatId, string StoreName, string Search, long HospitalId); // labreagent 425  jun 30 suren changes

        List<CurrentStockInfo> GetLoadMoreStockStatementProductList(long ItemCatId, string StoreName, string Search, long HospitalId);
        List<CurrentStockInfo> GetLabReagentStockStatementProductList(long ItemCatId, string StoreName, string Search, long HospitalId);//Ticket no 425 Labreagent loadmore for stock statement

        List<StockMovementDetails> GetStockMovementDetailsByDrugCode(long DrugCode);
        List<CurrentStockInfo> GetCurrentStockDetailsByHospitalId(long HospitalId);
        int GetCurrentStockDetailsBySeqId(int SeqId, long HospitalId);
        List<StockMovementInfo> GetStockMovementByDate(string FromDate, string ToDate, long HospitalID);
        List<StockMovementInfo> GetStockMovementByDrugCode(string FromDate, string ToDate, long HospitalID, long DrugCode);
        List<StockMovementInfo> GetStockMovementByDrugCodeAndStore(string FromDate, string ToDate, long HospitalID, long DrugCode, string Store);
        List<StockMovementInfo> GetStockMovementDetailsByDrugCodeAndStore(string Start, string To, long HospitalID, int DrugCode, string Waherhoues, string BatchNo);
        List<StockMovementInfo> GetStockMovementByStore(string FromDate, string ToDate, long HospitalID, string Store);
        List<CurrentStockInfo> GetCurrentStockByBatchNo(string batchNumber,string StoreName);
        List<CurrentStockInfo> GetExpiredDrugByStore(string storeName, int HospitalID);
        List<StockMovementInfo> GetStockMovementsByCond(int DrugCode, string FromDate, string ToDate, long HospitalID, string Store);
        int GetCureentStockByCond(int DrugCode, string Batch, string Store);
        List<CurrentStockInfo> CreateStockStatementByPrint(long HospitalId, string StoreName, string Search, long ItemCatId, long ClinicID);
        List<CurrentStockInfo> CreateLabreagentStockStatementByPrint(long HospitalId, string StoreName, string Search, long ItemCatId);//Ticket no 425 drug stock statement

        List<ClientDeatilsInfo> GetClientDetailsById( long HospitalId);
    }
}
