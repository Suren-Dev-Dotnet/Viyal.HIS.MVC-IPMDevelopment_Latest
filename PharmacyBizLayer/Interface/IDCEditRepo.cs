using System;
using System.Collections.Generic;
using System.Text;
using PharmacyBizLayer.Domain;
namespace PharmacyBizLayer.Interface
{
    public interface IDCEditRepo
    {
        List<DcHeaderInfo> GetDcPurchaseBySupplierDCNum(long HospitalId, string DcNumber,long ClinicID);
        long UpdateCurrentStocDCEdit(int Stock, string Store, int DrugCode, string Batch, string Remarks, string Exp, decimal Purcost, decimal Selling, string NewBatch);
    }
}
