using System;
using System.Collections.Generic;
using System.Data;
using System.Text;
using PharmacyBizLayer.Domain;

namespace PharmacyBizLayer.Interface
{
    public interface IStockLedgerRepo
    {
        List<DrugInfo> GetBatchno(string Drugname, string StoreName, string UOM, string ItemShortCode, long HospitalID);
        DataTable getAllDcStockLedgerDetails(string BatchNumber, string FromDate, string ToDate);
        DataTable getOpRetStockLedgerDetails(string BatchNumber, string FromDate, string ToDate);
        DataSet getAllOPStockLedgerDetails(string BatchNumber, string FromDate, string ToDate);
        DataTable OPStockLedgerSumByBatchNum(string BatchNumber, string FromDate, string ToDate);
        DataTable getOpRetStockSum(string BatchNumber, string FromDate, string ToDate);
        DataTable getAllDCSum(string BatchNumber, string FromDate, string ToDate);
        DataTable getTransferDeatilsbyBatchNumber(string BatchNumber, string FromDate, string ToDate);
    }
}
