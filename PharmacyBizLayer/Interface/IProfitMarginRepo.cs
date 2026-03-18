using PharmacyBizLayer.Domain;
using System;
using System.Collections.Generic;
using System.Text;

namespace PharmacyBizLayer.Interface
{
    public interface IProfitMarginRepo
    {
        List<ProfitMargin> GetProfitMarginDetails(ProfitMarginModel profitMarginModel, long Hospitalid);
        List<ProfitMargin> GetProfitMarginDetailsBySearch(ProfitMarginModel profitMarginModel, long Hospitalid, long ClinicID);
        List<ProfitMargin> GetWarehouseNameProfitMargin(long HospitalId, int ClientID);
        List<ProfitMargin> GetProfitMarginDetailsTotalLine(ProfitMarginModel profitMarginModel, long Hospitalid, string Type);

    }
}
