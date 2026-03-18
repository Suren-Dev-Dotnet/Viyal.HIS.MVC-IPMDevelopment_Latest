using PharmacyBizLayer.Domain;
using PharmacyBizLayer.Repo;
using System;
using System.Collections.Generic;
using System.Text;

namespace PharmacyBizLayer.Interface
{
   public interface IExpiryReportRepo
    {
        List<CurrentStockInfo> GetExpiryDateDetailsBySearch(int Search, long HospitalID, string Warehouse, int ClientID, long ClinicID);
        List<CurrentStockInfo> GetWarehouseNameByCilentID(long HospitalID, int ClientID);
        List<CurrentStockInfo> GetExpiredDateDetailsBySearch(int Search, long HospitalID, string Warehouse, int ClientID, long ClinicID);
        List<ClientMaster> GetClientDetailsByWarehosueIDExpiryReport(long HospitalID, int WarehouseID);
    }
}
