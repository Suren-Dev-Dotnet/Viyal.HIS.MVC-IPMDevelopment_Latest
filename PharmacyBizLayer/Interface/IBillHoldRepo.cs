using PharmacyBizLayer.Domain;
using System;
using System.Collections.Generic;
using System.Text;

namespace PharmacyBizLayer.Interface
{
    public interface  IBillHoldRepo
    {
        long CreateNewBillHoldHeader(BillHoldHeaderInfo billHoldHeaderInfo);
        long CreateNewBillHoldDeatils(BillHoldDeatilsInfo billHoldDeatilsInfo);
        List<BillHoldHeaderInfo> GetHoldBillHeader(long HospitalID, string StoreName, long ClinicID);
        List<BillHoldDeatilsInfo> GetHoldBillDetailsBySeqID(long SeqID);
        #region Habib
        int DeleteHoldBillHeader(long SeqID);
        #endregion
        #region Selvendiran
        List<BillHoldHeaderInfo> GetHoldBillHeaderSearch(long HospitalID, string StoreName, long ClinicID, string SearchTearm);
        #endregion
    }
}
