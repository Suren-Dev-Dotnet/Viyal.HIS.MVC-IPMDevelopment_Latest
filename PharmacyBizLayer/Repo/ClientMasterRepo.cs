using Dapper;
using PharmacyBizLayer.Domain;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Text;
using BizLayer.Utilities;
using BizLayer.Interface;
using Microsoft.Extensions.Configuration;
using PharmacyBizLayer.Interface;
using BizLayer.Domain;

namespace PharmacyBizLayer.Repo
{
    public class ClientMasterRepo : IClientMasterRepo
    {
        private readonly IPHDBConnection _dBConnection;
        private readonly IHISDBconnection _hISDBconnection;
        private readonly IConfiguration _configuration;
        private readonly IErrorlog _errorlog;

        public ClientMasterRepo(IPHDBConnection dBConnection, IHISDBconnection hISDBconnection, IConfiguration configuration, IErrorlog errorlog)
        {
            _dBConnection = dBConnection;
            _hISDBconnection = hISDBconnection;
            _configuration = configuration;
            _errorlog = errorlog;
        }

        public long CreateClientMaster(ClientMaster clientMaster, long HospitalId)
        {
            long SeqID = 0;
            try
            {
                string spName = "CreateClientDeatils";
                var param = new DynamicParameters();
                param.Add("@ClientName", clientMaster.ClientName);
                param.Add("@Address1", clientMaster.Address1);
                param.Add("@Address2", clientMaster.Address2);
                param.Add("@Email", clientMaster.Email);
                param.Add("@PhomeNumber", clientMaster.PhomeNumber);
                param.Add("@MobileNo", clientMaster.PhomeNumber);
                param.Add("@HospitalId", HospitalId);
                param.Add("@CityID", clientMaster.CityID);
                param.Add("@StateID", clientMaster.StateID);
                param.Add("@CountryID", clientMaster.CountryID);
                param.Add("@Gst", clientMaster.Gst);
                param.Add("@GstRequired", clientMaster.gstDetails);
                param.Add("@ARNNo", clientMaster.ARNNo);
                param.Add("@BillHeader", clientMaster.BillHeader);
                param.Add("@PurchaseExpirydays", clientMaster.PurchaseExpiryDays);
                param.Add("@DispenseExpirydays", clientMaster.DispenseExpiryDays);
                param.Add("@NoDue", clientMaster.NoDue);
                param.Add("@BillRoundOff", clientMaster.BillRoundOff);
                param.Add("@DiscountPre", clientMaster.DiscountPre);
                param.Add("@DLNo", clientMaster.DLNo);
                param.Add("@Expirynotification", clientMaster.Expirynotification);

                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Pharmacy")))
                {
                    object retValue = db.ExecuteScalar<object>(spName, param, commandType: CommandType.StoredProcedure);
                    if (retValue != null)
                    {
                        SeqID = Convert.ToInt64(retValue);
                    }
                }

            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return SeqID;
        }
        public int UpdateClientMaster(ClientMaster clientMaster)
        {
            int retValue = 0;
            try
            {
                string spName = "UpdateClientDeatils";
                var param = new DynamicParameters();
                param.Add("@SeqID", clientMaster.SeqID);
                param.Add("@ClientName", clientMaster.ClientName);
                param.Add("@Address1", clientMaster.Address1);
                param.Add("@Address2", clientMaster.Address2);
                param.Add("@Email", clientMaster.Email);
                param.Add("@PhomeNumber", clientMaster.PhomeNumber);
                param.Add("@MobileNo", clientMaster.MobileNo);
                param.Add("@CityID", clientMaster.CityID);
                param.Add("@StateID", clientMaster.StateID);
                param.Add("@CountryID", clientMaster.CountryID);
                param.Add("@GstRequired", clientMaster.gstDetails);
                param.Add("@Gst", clientMaster.Gst);
                param.Add("@ARNNo", clientMaster.ARNNo);
                param.Add("@PurchaseExpirydays", clientMaster.PurchaseExpiryDays);
                param.Add("@DispenseExpirydays", clientMaster.DispenseExpiryDays);
                param.Add("@BillHeader", clientMaster.BillHeader);
                param.Add("@NoDue", clientMaster.NoDue);
                param.Add("@BillRoundOff", clientMaster.BillRoundOff);
                param.Add("@DiscountPre", clientMaster.DiscountPre);
                param.Add("@DlNo", clientMaster.DLNo); // suren code added for DLNo2
                param.Add("@Expirynotification", clientMaster.Expirynotification);//vedha

                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Pharmacy")))
                {
                    retValue = db.Execute(spName, param, commandType: CommandType.StoredProcedure);
                }
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return retValue;
        }



        public List<ClientMaster> GetClientDetailsByHospitalId(long HospitalId)
        {
            List<ClientMaster> lstResult = new List<ClientMaster>();
            try
            {
                string spName = "GetClientDetailsByHospitalId";
                var param = new DynamicParameters();
                param.Add("@HospitalId", HospitalId);
                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Pharmacy")))
                {
                    lstResult = db.Query<ClientMaster>(spName, param,
                   commandType: CommandType.StoredProcedure).AsList<ClientMaster>();
                }
            }

            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return lstResult;
        }
        public List<ClientMaster> GetClientDetailsByStoreName(string StoreName,long HospitalId)
        {
            List<ClientMaster> lstResult = new List<ClientMaster>();
            try
            {
                string spName = "GetClientDetailsByStoreName";
                var param = new DynamicParameters();
                param.Add("@HospitalId", HospitalId);
                param.Add("@StoreName", StoreName);
                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Pharmacy")))
                {
                    lstResult = db.Query<ClientMaster>(spName, param,
                   commandType: CommandType.StoredProcedure).AsList<ClientMaster>();
                }
            }

            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return lstResult;
        }
        public List<ClientMaster> GetClientDetailsByStoreName(long HospitalId, long ClinicID)
        {
            List<ClientMaster> lstResult = new List<ClientMaster>();
            try
            {
                string spName = "GetClientDetailsByStoreName";
                var param = new DynamicParameters();
                param.Add("@HospitalId", HospitalId);
                param.Add("@ClinicID", ClinicID);
                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Pharmacy")))
                {
                    lstResult = db.Query<ClientMaster>(spName, param,
                   commandType: CommandType.StoredProcedure).AsList<ClientMaster>();
                }
            }

            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return lstResult;
        }

        public List<ClientMaster> GetWarehouseDeatilsByStoreName(string Storename, long HospitalId)
        {
            List<ClientMaster> lstResult = new List<ClientMaster>();
            try
            {
                string spName = "GetWarehouseDeatilsByStoreName";
                var param = new DynamicParameters();
                param.Add("@StoreName", Storename);
                param.Add("@HospitalId", HospitalId);
                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Pharmacy")))
                {
                    lstResult = db.Query<ClientMaster>(spName, param,
                   commandType: CommandType.StoredProcedure).AsList<ClientMaster>();
                }
            }

            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return lstResult;
        }
        public List<ClientMaster> GetClientDetailsBySeqId(long SeqId)
        {
            List<ClientMaster> lstResult = new List<ClientMaster>();
            try
            {
                string spName = "GetClientDetailsBySeqId";
                var param = new DynamicParameters();
                param.Add("@SeqId", SeqId); 
                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Pharmacy")))
                {
                    lstResult = db.Query<ClientMaster>(spName, param,
                    commandType: CommandType.StoredProcedure).AsList<ClientMaster>();
                }
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return lstResult;
        }
        public List<CityMaster> GetStateCountryByCityID(long CityID)
        {
            List<CityMaster> lstResult = new List<CityMaster>();
            try
            {
                string spName = "GetStateCountryByCityID";
                var param = new DynamicParameters();
                param.Add("@CityID", CityID);
                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Emr")))
                {
                    lstResult = db.Query<CityMaster>(spName, param,
                     commandType: CommandType.StoredProcedure).AsList<CityMaster>();
                }
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return lstResult;
        }
        public List<StateMaster> GetCountryByStateID(long StateID)
        {
            List<StateMaster> lstResult = new List<StateMaster>();
            try
            {
                string spName = "GetCountryByStateID";
                var param = new DynamicParameters();
                param.Add("@StateID", StateID);
                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Emr")))
                {
                    lstResult = db.Query<StateMaster>(spName, param,
                    commandType: CommandType.StoredProcedure).AsList<StateMaster>();
                }
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return lstResult;
        }
        public int CreateWarehouseMaster(StoreNameInfo storeNameInfo, long HospitalId)
        {
            int retValue = 0;
            try
            {
                string date = DateTime.Now.ToString("yyyy-MM-dd");
                string spName = "CreateWarehouse";
                var param = new DynamicParameters();
                param.Add("@HIS_PH_STORENAME", storeNameInfo.HIS_PH_STORENAME);
                param.Add("@HIS_PH_STORELOCATION", storeNameInfo.HIS_PH_STORENAME);
                param.Add("@HIS_PH_STORESTARTDATE", date);
                param.Add("@HIS_PH_SUBSTORE", false);
                param.Add("@HIS_PH_LINKEDMAINSTORE", 1);
                param.Add("@HIS_PH_STORETYPE_DEFAULT", storeNameInfo.HIS_PH_STORENAME);
                param.Add("@HospitalId", HospitalId);
                param.Add("@HIS_PH_ISBIILING", true);
                param.Add("@HIS_PH_ISGENERAL", true);
                //param.Add("@HIS_PH_Address", storeNameInfo.HIS_PH_Address);
                param.Add("@Address1", storeNameInfo.Address1);
                param.Add("@Address2", storeNameInfo.Address2);
                param.Add("@AliasName", storeNameInfo.AliasName);
                param.Add("@Email", storeNameInfo.Email);
                param.Add("@PhoneNumber", storeNameInfo.PhoneNumber);
                param.Add("@MobileNo", storeNameInfo.MobileNo);
                param.Add("@ARNNo", storeNameInfo.ARNNo);
                param.Add("@DLNo", storeNameInfo.DLNo);
                param.Add("@Gst", storeNameInfo.Gst);
                param.Add("@CityID", storeNameInfo.CityID);
                param.Add("@StateID", storeNameInfo.StateID);
                param.Add("@CountryID", storeNameInfo.CountryID);
                param.Add("@IsReagent", storeNameInfo.IsReagent);
                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Pharmacy")))
                {
                    retValue = db.Execute(spName, param, commandType: CommandType.StoredProcedure);
                }
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return retValue;
        }

        public int UpdateWarehouseMasterDet(StoreNameInfo storeNameInfo, long HospitalId)
        {
            int retvalue = 0;
            try
            {
                string spName = "UpdateWarehouseDetail";
                var param = new DynamicParameters();
                param.Add("@HIS_PH_STOREMASTER", storeNameInfo.HIS_PH_STOREMASTER);
                param.Add("@HIS_PH_STORENAME", storeNameInfo.HIS_PH_STORENAME);
                //param.Add("@HIS_PH_Address", storeNameInfo.HIS_PH_Address);
                param.Add("@Hospitalid", HospitalId);
                param.Add("@Address1", storeNameInfo.Address1);
                param.Add("@Address2", storeNameInfo.Address2);
                param.Add("@AliasName", storeNameInfo.AliasName);
                param.Add("@Email", storeNameInfo.Email);
                param.Add("@PhoneNumber", storeNameInfo.PhoneNumber);
                param.Add("@MobileNo", storeNameInfo.MobileNo);
                param.Add("@ARNNo", storeNameInfo.ARNNo);
                param.Add("@DLNo", storeNameInfo.DLNo);
                param.Add("@Gst", storeNameInfo.Gst);
                param.Add("@CityID", storeNameInfo.CityID);
                param.Add("@CityName", storeNameInfo.CityName);
                param.Add("@StateID", storeNameInfo.StateID);
                param.Add("@StateName", storeNameInfo.StateName);
                param.Add("@CountryID", storeNameInfo.CountryID);
                param.Add("@CountryName", storeNameInfo.CountryName);
                param.Add("@IsReagent", storeNameInfo.IsReagent);
                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Pharmacy")))
                {
                    retvalue = db.Execute(spName, param, commandType: CommandType.StoredProcedure);
                }
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return retvalue;
        }
        public int UpdateWarehouseMaster(bool NoDue, long WarehouseID, long ClinicID, long ClientID)
        {
            int retValue = 0;
            try
            {
                string spName = "UpdateWarehouse";
                var param = new DynamicParameters();
                param.Add("@WarehouseId", WarehouseID);
                param.Add("@NoDue", NoDue);
                // param.Add("@SeqId", SeqID);
                param.Add("@ClinicID", ClinicID);
                param.Add("@ClientID", ClientID);
                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Pharmacy")))
                {
                    retValue = db.Execute(spName, param, commandType: CommandType.StoredProcedure);
                }
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return retValue;
        }

        public long CreateWarehouseMapping(ClientWarehouseMapping clientWarehouseMapping, long HospitalId)
        {
            int retvalue = 0;
            try
            {
                string spName = "CreateWarehouseMapping";
                var param = new DynamicParameters();
                param.Add("@ClientID", clientWarehouseMapping.ClientID);
                param.Add("@ClinicID", clientWarehouseMapping.ClinicID);
                param.Add("@WarehouseID", clientWarehouseMapping.WarehouseID);
                param.Add("@CreatedDatetime", clientWarehouseMapping.CreatedDatetime);
                param.Add("@IsActive", clientWarehouseMapping.IsActive);
                param.Add("@NoDue", clientWarehouseMapping.NoDue);
                param.Add("@HospitalId", HospitalId);
                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Pharmacy")))
                {
                    retvalue = db.Execute(spName, param, commandType: CommandType.StoredProcedure);
                }
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return retvalue;
        }
        public long InsertWarehouseMapping(ClientWarehouseMapping clientWarehouseMapping, long HospitalId)
        {
            int retvalue = 0;
            try
            {
                string spName = "InsertWarehouseMapping";
                var param = new DynamicParameters();
                param.Add("@ClientID", clientWarehouseMapping.ClientID);
                param.Add("@ClinicID", clientWarehouseMapping.ClinicID);
                param.Add("@WarehouseID", clientWarehouseMapping.WarehouseID);
                param.Add("@CreatedDatetime", clientWarehouseMapping.CreatedDatetime);
                param.Add("@IsActive", clientWarehouseMapping.IsActive);
                param.Add("@NoDue", clientWarehouseMapping.NoDue);
                param.Add("@HospitalId", HospitalId);
                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Pharmacy")))
                {
                    retvalue = db.Execute(spName, param, commandType: CommandType.StoredProcedure);
                }
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return retvalue;
        }
        public long DeleteWarehousebyClientID(long ClientID)
        {
            int retvalue = 0;
            try
            {
                string spName = "DeleteWarehousebyClientID";
                var param = new DynamicParameters();
                param.Add("@ClientID", ClientID);
                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Pharmacy")))
                {
                    retvalue = db.Execute(spName, param, commandType: CommandType.StoredProcedure);
                }
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return retvalue;
        }


        public List<ClientWarehouseMapping> GetWarehouseMappingByCodeId(long ClientID)
        {
            List<ClientWarehouseMapping> lstresult = new List<ClientWarehouseMapping>();
            try
            {
                string spName = "GetWarehouseMappingByCodeId";
                var param = new DynamicParameters();
                param.Add("@ClientID", ClientID);
                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Pharmacy")))
                {
                    lstresult = db.Query<ClientWarehouseMapping>(spName, param,
                     commandType: CommandType.StoredProcedure).AsList<ClientWarehouseMapping>();
                }
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return lstresult;
        }
        public int DeleteWarehouseFormula(long SeqId, long WarehouseId)
        {
            int retvalue = 0;
            try
            {
                string spName = "DeleteWarehouseMapping";
                var param = new DynamicParameters();
                param.Add("@SeqId", SeqId);
                param.Add("@WarehouseId", WarehouseId);
                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Pharmacy")))
                {
                    retvalue = db.Execute(spName, param, commandType: CommandType.StoredProcedure);
                }
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return retvalue;
        }
        public List<StoreNameInfo> GetClinetWarehosuebyClientID(long ClientID,long HospitalID)
        {
            List<StoreNameInfo> lstResult = new List<StoreNameInfo>();
            try
            {
                string spName = "GetClinetWarehosuebyClientID";
                var param = new DynamicParameters();
                param.Add("@ClientID", ClientID);
                param.Add("@HospitalID", HospitalID);
                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Pharmacy")))
                {
                    lstResult = db.Query<StoreNameInfo>(spName, param, commandType: CommandType.StoredProcedure).AsList<StoreNameInfo>();
                }
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return lstResult;
        }
        public List<ClientWarehouseMapping> GetSubstanceMappingByCodeId(long Code)
        {
            List<ClientWarehouseMapping> lstresult = new List<ClientWarehouseMapping>();
            try
            {
                string spName = "GetWarehouseMappingByCode";
                var param = new DynamicParameters();
                param.Add("@Code", Code);
                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Pharmacy")))
                {
                    lstresult = db.Query<ClientWarehouseMapping>(spName, param,
                    commandType: CommandType.StoredProcedure).AsList<ClientWarehouseMapping>();
                }
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return lstresult;
        }
        public List<StoreNameInfo> GetClinetWarehosuebyHospitalID(long HospitalID)
        {
            List<StoreNameInfo> lstResult = new List<StoreNameInfo>();
            try
            {
                string spName = "GetClinetWarehosuebyHospitalID";
                var param = new DynamicParameters();
                param.Add("@HospitalID", HospitalID);
                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Pharmacy")))
                {
                    lstResult = db.Query<StoreNameInfo>(spName, param, commandType: CommandType.StoredProcedure).AsList<StoreNameInfo>();
                }
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return lstResult;
        }
        public List<ClientMaster> GetClinientByClinic(long ClinicID)
        {
            List<ClientMaster> lstResult = new List<ClientMaster>();
            try
            {
                string spName = "GetClinientByClinic";
                var param = new DynamicParameters();
                param.Add("@ClinicID", ClinicID);
                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Pharmacy")))
                {
                    lstResult = db.Query<ClientMaster>(spName, param,
                   commandType: CommandType.StoredProcedure).AsList<ClientMaster>();
                }
            }

            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return lstResult;
        }
        #region Habib
        public List<StoreNameInfo> GetWarehouseDetailsByName(string WarehouseName,long HospitalId)
        {
            List<StoreNameInfo> lstResult = new List<StoreNameInfo>();
            try
            {
                string SpName = "GetWarehouseDetailsByName";
                var param = new DynamicParameters();
                param.Add("@StoreName", WarehouseName);
                param.Add("@HospitalId", HospitalId);
                using(IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Pharmacy")))
                {
                    lstResult = db.Query<StoreNameInfo>(SpName, param, commandType: CommandType.StoredProcedure).AsList<StoreNameInfo>();
                }
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }

            return lstResult;
        }

        public long IsWarehouseExits(string Storename,long HospitalID)
        {
            long Result = 0;
            try
            {
                string spName = "IsWarehouseExits";
                var param = new DynamicParameters();
                param.Add("@HIS_PH_STORENAME", Storename);
                param.Add("@HospitalID", HospitalID);

                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Pharmacy")))
                {
                    object retValue = db.ExecuteScalar<object>(spName, param, commandType: CommandType.StoredProcedure);
                    if (retValue != null)
                    {
                        Result = Convert.ToInt64(retValue);
                    }
                }

            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return Result;
        }
        public int UpdateGstWarehouse(long WarehouseID, string Gst)
        {
            int retValue = 0;
            try
            {
                string spName = "UpdateGstWarehouse";
                var param = new DynamicParameters();
                param.Add("@WarehouseId", WarehouseID);
                param.Add("@Gst", Gst);
                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Pharmacy")))
                {
                    retValue = db.Execute(spName, param, commandType: CommandType.StoredProcedure);
                }
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return retValue;
        }

        #endregion
    }

}
