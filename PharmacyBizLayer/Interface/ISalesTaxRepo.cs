using System;
using System.Collections.Generic;
using System.Data;
using System.Text;
using PharmacyBizLayer.Domain;

namespace PharmacyBizLayer.Interface
{
    public interface ISalesTaxRepo
    {
        DataTable getDatewiseCollectedAmountSalesTax(string StartDate, string EndDate, long HospitalID);
        DataTable getReturnAmountSalesTax(string StartDate, string EndDate, long HospitalID);
        DataTable getGroupofCollectAmount(string StartDate, string EndDate, long HospitalID);
        DataTable getGroupofReturnCollectAmount(string StartDate, string EndDate, long HospitalID);
        List<SalesTaxInfo> GetSalesTaxByDate(string StartDt, string EndDt, long HospitalID);
        List<SalesTaxInfo> GetNewSalesTaxByDate(string StartDt, string EndDt, long HospitalID);
        List<SalesTaxInfo> GetReturnSalesTaxByDate(string StartDt, string EndDt, long HospitalID);
        List<SalesTaxInfo> GetSalesTaxByConsolidate(string StartDt, string EndDt, long HospitalID);
        List<SalesTaxInfo> GetNewSalesTaxByConsolidate(string StartDt, string EndDt, long HospitalID);
        List<HsnCodeReportInfo> GetSalesTaxByHSNCode(string StartDt, string EndDt, long HospitalID,string StoreName);
        List<HsnCodeReportInfo> GetRetrunSalesByHsnCode(string StartDt, string EndDt, long HospitalID,string StoreName);
        List<SalesTaxImportInfo> GetSalesTaxXmlImport(string StartDt, string EndDt, long HospitalID);
        List<SalesTaxImportInfo> GetRetrunSalesTaxXmlImport(string StartDt, string EndDt, long HospitalID);
    }
}
