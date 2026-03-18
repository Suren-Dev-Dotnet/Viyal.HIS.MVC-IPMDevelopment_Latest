using PharmacyBizLayer.Domain;
using System;
using System.Collections.Generic;
using System.Text;

namespace PharmacyBizLayer.Interface
{
    public interface ISurgicalInstrumentRepo
    {
        List<SurgicalInstruments> GetSurgicalInstrumentsSearch(string SearchTearm, long HospitalID);
        List<SurgicalCurrentStockInfo> GetSurgicalCurrentStock(string SearchTearm, long HospitalID, string Wahrehouse);
        List<SurgicalCurrentStockInfo> GetSurgicalCurrentStockByItemCode(long ItemCode, long HospitalID, string Wahrehouse);
        List<SurgicalCurrentStockInfo> GetSurgicalCurrentStockByItemName(string ItemName, long HospitalID, string Wahrehouse);
        long GetCashBillNo();
        int CreateNewCashBillHeader(CashBillCustInfo cashBillPatInfo);
        int CreateNewCashBillDetails(CashBillCustDtlInfo cashBillDeatilsInfo);
        List<InstrumentBillHeader> GetCashBillHeaderByBillNo(long BillNumber);
        List<InstrumentCashBillDtlInfo> GetCashBillDeatilsByBillNo(long BillNumber);
    }
}
