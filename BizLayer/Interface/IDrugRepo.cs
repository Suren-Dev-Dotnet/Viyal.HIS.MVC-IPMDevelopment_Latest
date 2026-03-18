using BizLayer.Domain;
using System;
using System.Collections.Generic;
using System.Text;

namespace BizLayer.Interface
{
    public interface IDrugRepo
    {
        long CreateNewDrug(DrugMasterInfo drugMasterInfo);
        List<string> SearchCategoryByText(string Search);
        List<string> SearchUomByText(string Search);
        List<string> ScheduleTypeByText(string Search);
        List<string> CompanyByText(string Search);
        List<string> TypeByText(string Search);
        List<DrugMasterInfo> GetDrugTop100(long HospitalID);
        List<DrugMasterInfo> GetDrugBySearch(string Search, long HospitalID);
        long UpdateDrugMaster(DrugMasterInfo drugMasterInfo);
        List<DrugMasterInfo> GetMasterDrugBySearch(string FreeText, long HospitalID);
        bool GetConnectedPharmacy();
        bool GetConnectedMediview();
    }
}
