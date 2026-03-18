using PharmacyBizLayer.Domain;
using System;
using System.Collections.Generic;
using System.Text;

namespace PharmacyBizLayer.Interface
{
    public interface IFreeDispenseRepo
    {
        List<FreeGroup> GetDefaultGroups();
        List<DrugFreeSearch> GetFreeDrugSearchByFreeText(string SearchTearm, long HospitalID, string StoreName);
        List<BillHeader> GetLast100FreeBillHeader(string StoreName,long HospitalId, long ClinicID);
        List<BillHeader> GetFreeCashBillHeaderByBillNo(long BillNumber);
        List<BillHeader> GetFreeCashBillBySearch(string Search);
    }
}
