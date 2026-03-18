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
using System.Xml.Linq;

namespace PharmacyBizLayer.Repo
{
    public class SupplierMasterRepo: ISupplierMasterRepo
    {
        private readonly IPHDBConnection _dBConnection;
        private readonly IHISDBconnection _hISDBconnection;
        private readonly IConfiguration _configuration;
        private readonly IErrorlog _errorlog;
        private readonly IDBConnection _idBConnection;


        public SupplierMasterRepo(IPHDBConnection dBConnection, IHISDBconnection hISDBconnection, IConfiguration configuration, IErrorlog errorlog, IDBConnection idBConnection)
        {
            _dBConnection = dBConnection;
            _hISDBconnection = hISDBconnection;
            _configuration = configuration;
            _errorlog = errorlog;
            _idBConnection = idBConnection;
        }


        public long CreateSupplierMaster(SupplierMaster supplierMaster,long Hospitalid)
        {
            long retvalue = 0;
            try
            {
                string spName = "CreateNewSupplierMaster";
                var param = new DynamicParameters();
                param.Add("@HospitalID", Hospitalid);
                param.Add("@PH_SupplierName", supplierMaster.PH_SupplierName);
                param.Add("@PH_Supplier_Address1", supplierMaster.PH_Supplier_Address1);
                param.Add("@PH_Supplier_Address2", supplierMaster.PH_Supplier_Address2);
                param.Add("@PH_Supplier_CityId", supplierMaster.PH_Supplier_CityId);
                param.Add("@PH_Supplier_StateId", supplierMaster.PH_Supplier_StateId);
                param.Add("@PH_Supplier_CountryId", supplierMaster.PH_Supplier_CountryId);
                param.Add("@PH_Supplier_Office_Contact1", supplierMaster.PH_Supplier_Office_Contact1);
                param.Add("@PH_Supplier_Office_Contact2", supplierMaster.PH_Supplier_Office_Contact2);
                param.Add("@PH_Supplier_EmailId", supplierMaster.PH_Supplier_EmailId);
                param.Add("@PH_Supplier_GSTRegNo", supplierMaster.PH_Supplier_GSTRegNo);
                param.Add("@PH_Supplier_Url", supplierMaster.PH_Supplier_Url);
                param.Add("@PH_Supplier_Isactive", supplierMaster.PH_Supplier_Isactive = true);
                //param.Add("@PH_SupplierContact_Person", supplierMaster.PH_SupplierContact_Person);
                //param.Add("@PH_SupplierContact_Designation", supplierMaster.PH_SupplierContact_Designation);
                //param.Add("@PH_SupplierContact_Person_Phone", supplierMaster.PH_SupplierContact_Person_Phone);
                //param.Add("@PH_SupplierContact_Person_Phone2", supplierMaster.PH_SupplierContact_Person_Phone2);
                //param.Add("@PH_SupplierContact_Person_EmailId", supplierMaster.PH_SupplierContact_Person_EmailId);

                //using (IPHDBConnection db = new SqlConnection(_configuration.GetConnectionString("Pharmacy")))
                //{
               object SupplierId = SqlMapper.ExecuteScalar<object>(_dBConnection.Connection(), spName, param, commandType: CommandType.StoredProcedure);
                //}
                    retvalue = Convert.ToInt64(SupplierId);



            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return retvalue;
        }
        public List<CountryMaster> GetCountryByName(string Country)
        {
            List<CountryMaster> lstResult = new List<CountryMaster>();
            try
            {
                string spName = "GetCountryByName";
                var param = new DynamicParameters();
                param.Add("@CountryName", Country);
                lstResult = SqlMapper.Query<CountryMaster>(_idBConnection.Connection(), spName, param,
                    commandType: CommandType.StoredProcedure).AsList<CountryMaster>();
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return lstResult;
        }
        public List<StateMaster> GetStateByName(string State)
        {
            List<StateMaster> lstResult = new List<StateMaster>();
            try
            {
                string spName = "GetStateByName";
                var param = new DynamicParameters();
                param.Add("@StateName", State);
                lstResult = SqlMapper.Query<StateMaster>(_idBConnection.Connection(), spName, param,
                    commandType: CommandType.StoredProcedure).AsList<StateMaster>();
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return lstResult;
        }
        public List<CityMaster> GetCityByName(string City)
        {
            List<CityMaster> lstResult = new List<CityMaster>();
            try
            {
                string spName = "GetCityByName";
                var param = new DynamicParameters();
                param.Add("@CityName", City);
                lstResult = SqlMapper.Query<CityMaster>(_idBConnection.Connection(), spName, param,
                    commandType: CommandType.StoredProcedure).AsList<CityMaster>();
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return lstResult;
        }
        public List<SupplierMaster> GetSupplierDetails(long HospitalId)
        {
            List<SupplierMaster> lstResult = new List<SupplierMaster>();
            try
            {
                string spName = "GetSuppliersListByHospitalID";
                var param = new DynamicParameters();
                param.Add("@HospitalId", HospitalId);
                lstResult = SqlMapper.Query<SupplierMaster>(_dBConnection.Connection(), spName, param,
                    commandType: CommandType.StoredProcedure).AsList<SupplierMaster>();
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return lstResult;
        }
        public List<SupplierMaster> GetSupplierDetailsBySeqId(long SupplierId)
        {
            List<SupplierMaster> lstResult = new List<SupplierMaster>();
            try
            {
                string spName = "GetSuppliersListBySupplierID";
                var param = new DynamicParameters();
                param.Add("@PH_SupplierID", SupplierId);
                lstResult = SqlMapper.Query<SupplierMaster>(_dBConnection.Connection(), spName, param,
                    commandType: CommandType.StoredProcedure).AsList<SupplierMaster>();
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return lstResult;
        }
        public long UpdateSupplierMaster(SupplierMaster supplierMaster, long Hospitalid)
        {
            int retvalue = 0;
            try
            {
                string spName = "UpdateNewSupplierMaster";
                var param = new DynamicParameters();
                param.Add("@SupplierID", supplierMaster.PH_SupplierID);
                param.Add("@PH_SupplierName", supplierMaster.PH_SupplierName);
                param.Add("@PH_Supplier_Address1", supplierMaster.PH_Supplier_Address1);
                param.Add("@PH_Supplier_Address2", supplierMaster.PH_Supplier_Address2);
                param.Add("@PH_Supplier_CityId", supplierMaster.PH_Supplier_CityId);
                param.Add("@PH_Supplier_StateId", supplierMaster.PH_Supplier_StateId);
                param.Add("@PH_Supplier_CountryId", supplierMaster.PH_Supplier_CountryId);
                param.Add("@PH_Supplier_Office_Contact1", supplierMaster.PH_Supplier_Office_Contact1);
                param.Add("@PH_Supplier_Office_Contact2", supplierMaster.PH_Supplier_Office_Contact2);
                param.Add("@PH_Supplier_EmailId", supplierMaster.PH_Supplier_EmailId);
                param.Add("@PH_Supplier_GSTRegNo", supplierMaster.PH_Supplier_GSTRegNo);
                param.Add("@PH_Supplier_Url", supplierMaster.PH_Supplier_Url);
                //param.Add("@PH_SupplierContact_Person", supplierMaster.PH_SupplierContact_Person);
                //param.Add("@PH_SupplierContact_Designation", supplierMaster.PH_SupplierContact_Designation);
                //param.Add("@PH_SupplierContact_Person_Phone", supplierMaster.PH_SupplierContact_Person_Phone);
                //param.Add("@PH_SupplierContact_Person_Phone2", supplierMaster.PH_SupplierContact_Person_Phone2);
                //param.Add("@PH_SupplierContact_Person_EmailId", supplierMaster.PH_SupplierContact_Person_EmailId);

                //using (IPHDBConnection db = new SqlConnection(_configuration.GetConnectionString("Pharmacy")))
                //{
                 retvalue = SqlMapper.Execute(_dBConnection.Connection(), spName, param, commandType: CommandType.StoredProcedure);
                //}


            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return retvalue;
        }
        public List<SupplierMaster> GetSupplierContactDetails(long SupplierId)
        {
            List<SupplierMaster> lstresult = new List<SupplierMaster>();
            try
            {
                string spName = "GetSupplierContactDetails";
                var param = new DynamicParameters();
                param.Add("@SupplierId", SupplierId);
                lstresult = SqlMapper.Query<SupplierMaster>(_dBConnection.Connection(), spName,param,
                    commandType: CommandType.StoredProcedure).AsList<SupplierMaster>();

            }
           catch(Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return lstresult;
        }

        public long CreateContactDetails(SupplierMaster supplierMaster)
        {
            long retvalue = 0;
            try
            {
                string spName = "CreateSupplierContactDetails";
                var param = new DynamicParameters();
                param.Add("@PH_SupplierID", supplierMaster.PH_SupplierID);
                param.Add("@PH_SupplierName", supplierMaster.PH_SupplierName);
                param.Add("@PH_SupplierContact_Person", supplierMaster.PH_SupplierContact_Person);
                param.Add("@PH_SupplierContact_Person_Phone ", supplierMaster.PH_SupplierContact_Person_Phone);
                param.Add("@PH_SupplierContact_Person_Phone2 ", supplierMaster.PH_SupplierContact_Person_Phone2);
                param.Add("@PH_SupplierContact_Person_EmailId ", supplierMaster.PH_SupplierContact_Person_EmailId);
                param.Add("@PH_SupplierContact_Designation ", supplierMaster.PH_SupplierContact_Designation);
                param.Add("@PH_Supplier_Isactive ", supplierMaster.PH_Supplier_Isactive = true);
                retvalue = SqlMapper.Execute(_dBConnection.Connection(), spName, param, commandType: CommandType.StoredProcedure);
            }
            catch(Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return retvalue;
        }
        public List<SupplierMaster> GetSupplierContactDetailsById(long PH_ContactDetailId)
        {
            List<SupplierMaster> lstresult = new List<SupplierMaster>();
            try
            {
                string spName = "GetSupplierDataBySupplierId";
                var param = new DynamicParameters();
                param.Add("@PH_ContactDetailId", PH_ContactDetailId);
                lstresult = SqlMapper.Query<SupplierMaster>(_dBConnection.Connection(), spName, param,
                    commandType: CommandType.StoredProcedure).AsList<SupplierMaster>();

            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return lstresult;
        }
        public long UpdateContactDetails(SupplierMaster supplierMaster)
        {
            long retvalue = 0;
            try
            {
                string spName = "UpdateSupplierContactDetails";
                var param = new DynamicParameters();
                param.Add("@PH_SupplierID", supplierMaster.PH_SupplierID);
                param.Add("@PH_ContactDetailId", supplierMaster.PH_ContactDetailId);
                param.Add("@PH_SupplierContact_Person", supplierMaster.PH_SupplierContact_Person);
                param.Add("@PH_SupplierContact_Person_Phone ", supplierMaster.PH_SupplierContact_Person_Phone);
                param.Add("@PH_SupplierContact_Person_Phone2 ", supplierMaster.PH_SupplierContact_Person_Phone2);
                param.Add("@PH_SupplierContact_Person_EmailId ", supplierMaster.PH_SupplierContact_Person_EmailId);
                param.Add("@PH_SupplierContact_Designation ", supplierMaster.PH_SupplierContact_Designation);
                param.Add("@PH_Supplier_Isactive ", supplierMaster.PH_Supplier_Isactive = true);
                retvalue = SqlMapper.Execute(_dBConnection.Connection(), spName, param, commandType: CommandType.StoredProcedure);
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return retvalue;
        }

        public int DeletSupplierDetail(long PH_SupplierID)
        {
            int retValue = 0;
            try
            {
                string spName = "DeleteSupplierDetail";
                var param = new DynamicParameters();
                param.Add("@PH_SupplierID", PH_SupplierID);

                retValue = SqlMapper.Execute(_dBConnection.Connection(), spName, param, commandType: CommandType.StoredProcedure);

            }
            catch(Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return retValue;
        }
        public int DeletContactDetail(long PH_ContactDetailId)
        {
            int retValue = 0;
            try
            {
                string spName = "DeleteContactDetail";
                var param = new DynamicParameters();
                param.Add("@PH_ContactDetailId", PH_ContactDetailId);

                retValue = SqlMapper.Execute(_dBConnection.Connection(), spName, param, commandType: CommandType.StoredProcedure);

            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return retValue;
        }
        public List<SupplierMaster> SearchSupplierBySupplierName(string Search,long HospitalId)
        {
            List<SupplierMaster> lstResult = new List<SupplierMaster>();
            try
            {
                string spName = "GetSupplierDetailBySearch";
                var param = new DynamicParameters();
                param.Add("@Search", Search);
                param.Add("@HospitalId", HospitalId);
                lstResult = SqlMapper.Query<SupplierMaster>(_dBConnection.Connection(), spName, param,
                    commandType: CommandType.StoredProcedure).AsList<SupplierMaster>();
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return lstResult;
        }
        #region Habib
        public List<SupplierMaster> IsSupplierExists(string SupplierName, string CityName, string GstNo, string Address1, string Address2, long SupplierId)
        {
            List<SupplierMaster> lstresult = new List<SupplierMaster>();
            try
            {
                string SpName = "IsSupplierExists";
                var param = new DynamicParameters();
                param.Add("@SupplierName", SupplierName);
                param.Add("@CityName", CityName);
                param.Add("@GstRegnNo", GstNo);
                param.Add("@Address1", Address1);
                param.Add("@Address2", Address2);
                param.Add("@SupplierId", SupplierId);
                using(IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Pharmacy")))
                {
                    lstresult = db.Query<SupplierMaster>(SpName, param, commandType: CommandType.StoredProcedure).AsList<SupplierMaster>();
                }
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }

            return lstresult;
        }
        #endregion
        public int CheckSupplierMasterOTPExists(SupplierOtpInfo supplierOtpInfo)
        {
            int Result = 0;
            try
            {
                string spName = "CheckSupplierOTPExists";
                var param = new DynamicParameters();
                param.Add("@CreatedBy", supplierOtpInfo.CreatedBy);
                param.Add("@CreatedDateTime", supplierOtpInfo.CreatedDateTime);
                param.Add("@HospitalId", supplierOtpInfo.HospitalId);

                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Pharmacy")))
                {
                    object retValue = db.ExecuteScalar(spName, param, commandType: CommandType.StoredProcedure);
                    if (retValue != null)
                    {
                        Result = Convert.ToInt32(retValue);
                    }
                }
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return Result;
        }
        public long GenerateOtpforSupplierMaster(SupplierOtpInfo supplierOtpInfo)
        {
            //List<SupplierMaster> Result = new List<SupplierMaster>();
            long Result = 0;
            try
            {
                string spName = "GenerateOtpforSupplierMaster";
                var param = new DynamicParameters();
                param.Add("@Otp", supplierOtpInfo.Otp);
                param.Add("@CreatedBy", supplierOtpInfo.CreatedBy);
                param.Add("@CreatedDateTime", supplierOtpInfo.CreatedDateTime);
                param.Add("@HospitalId", supplierOtpInfo.HospitalId);
                param.Add("@IsActive", supplierOtpInfo.IsActive);

                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Pharmacy")))
                {
                    object retValue = db.ExecuteScalar(spName, param, commandType: CommandType.StoredProcedure);
                    if (retValue != null)
                    {
                        Result = Convert.ToInt32(retValue);
                    }
                }
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return Result;
        }
        public long ValidateSupplierOTP(SupplierOtpInfo supplierOtpInfo)
        {
            long Result = 0;
            try
            {
                string spName = "ValidateSupplierOTP";
                var param = new DynamicParameters();
                param.Add("@Otp", supplierOtpInfo.Otp);
                param.Add("@CreatedBy", supplierOtpInfo.CreatedBy);
                param.Add("@CreatedDateTime", supplierOtpInfo.CreatedDateTime);
                param.Add("@HospitalId", supplierOtpInfo.HospitalId);

                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Pharmacy")))
                {
                    object retValue = db.ExecuteScalar(spName, param, commandType: CommandType.StoredProcedure);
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
    }
}
