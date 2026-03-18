using System;
using System.Collections.Generic;
using System.Text;
using BizLayer.Domain;
using PharmacyBizLayer.Domain;

namespace PharmacyBizLayer.Interface
{
   public interface IClientMasterRepo
    {
        long CreateClientMaster(ClientMaster clientMaster,long HospitalId);
        int UpdateClientMaster(ClientMaster clientMaster);
        List<ClientMaster> GetClientDetailsByHospitalId(long HospitalId);
        List<ClientMaster> GetClientDetailsBySeqId(long SeqId);
        List<CityMaster> GetStateCountryByCityID(long CityID);
        List<StateMaster> GetCountryByStateID(long StateID);
        int CreateWarehouseMaster(StoreNameInfo storeNameInfo, long HospitalId);
        int UpdateWarehouseMaster(bool NoDue, long WarehouseID, long ClinicID, long ClientID);
        int UpdateWarehouseMasterDet(StoreNameInfo storeNameInfo, long HospitalId);

        long CreateWarehouseMapping(ClientWarehouseMapping clientWarehouseMapping,long HospitalId);
        long InsertWarehouseMapping(ClientWarehouseMapping clientWarehouseMapping, long HospitalId);
        long DeleteWarehousebyClientID(long ClientID);
        List<ClientWarehouseMapping> GetWarehouseMappingByCodeId(long ClientID);
        int DeleteWarehouseFormula(long SeqId, long WarehouseId);
        List<ClientWarehouseMapping> GetSubstanceMappingByCodeId(long Code);
        List<ClientMaster> GetClientDetailsByStoreName(string StoreName,long HospitalId);
        List<ClientMaster> GetClientDetailsByStoreName(long HospitalId, long ClinicID);
        List<ClientMaster> GetWarehouseDeatilsByStoreName(string Storename, long HospitalId);
        List<StoreNameInfo> GetClinetWarehosuebyClientID(long ClientID, long HospitalID);
        List<StoreNameInfo> GetClinetWarehosuebyHospitalID(long HospitalID);
        List<ClientMaster> GetClinientByClinic(long ClinicID);
        #region Habib
        List<StoreNameInfo> GetWarehouseDetailsByName(string WarehouseName,long HospitalId);
        public long IsWarehouseExits(string Storename, long HospitalId);
        int UpdateGstWarehouse(long WarehouseID, string Gst);

        #endregion
    }
}
