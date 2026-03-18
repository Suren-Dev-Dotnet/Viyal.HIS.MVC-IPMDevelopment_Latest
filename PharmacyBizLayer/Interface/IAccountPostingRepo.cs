using System;
using System.Collections.Generic;
using System.Data;
using System.Text;
using PharmacyBizLayer.Domain;

namespace PharmacyBizLayer.Interface
{
    public interface IAccountPostingRepo
    {
        DataSet GetACcountPostingData(string Fromdate, string Todate, long HosspitalID);
        string GetPharmacyTallyXml();
        long GetCheckAmountByDate(string StartDate, string EndDate, string StoreName,long ClinicID);
        string GetXmlByTempleteName(string TempleateName);
        List<AccountPosting> GetAllKariKalAccountDetails(string StartDate, string EndDate, long HospitalID);
    }
}
