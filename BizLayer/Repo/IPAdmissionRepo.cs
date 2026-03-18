using System;
using System.Collections.Generic;
using System.Text;
using BizLayer.Domain;
using BizLayer.Utilities;
using Dapper;
using System.Data.SqlClient;
using System.Data.Common;
using System.Data;
using BizLayer.Interface;
using System.Threading.Tasks;
using Microsoft.Extensions.Configuration;
using System.Linq;

namespace BizLayer.Repo
{
    public class IPAdmissionRepo : IIPAdmissionRepo
    {
        private readonly IDBConnection _dBConnection;
        private readonly IErrorlog _errorlog;
        private readonly IConfiguration _configuration;
        public IPAdmissionRepo(IDBConnection dBConnection, IErrorlog errorlog, IConfiguration configuration)
        {
            _dBConnection = dBConnection;
            _errorlog = errorlog;
            _configuration = configuration;
        }

        public int CreateNewIpAdmissionByHospitalId(IPAdmission iPAdmission)
        {
            int retValue = 0;
            try
            {
                string spName = "CreateNewIPAdmissionDtl";
                var param = new DynamicParameters();
                param.Add("@HIS_Pat_AdmissionID", iPAdmission.HIS_Pat_AdmissionID);
                param.Add("@HIS_PatientID", iPAdmission.HIS_PatientID);
                param.Add("@HIS_Primary_BedID", iPAdmission.HIS_AdmitBedID);
                param.Add("@HIS_AdmitBedID", iPAdmission.HIS_AdmitBedID);
                param.Add("@HIS_AdmitDtTime", iPAdmission.HIS_AdmitDtTime);
                param.Add("@HIS_Admit_DrID", iPAdmission.HIS_Admit_DrID);
                param.Add("@HIS_CurrentBedID", iPAdmission.HIS_CurrentBedID);
                param.Add("@HIS_NEXT_OF_KIN", iPAdmission.HIS_NEXT_OF_KIN);
                param.Add("@HIS_CONTACTNO", iPAdmission.HIS_CONTACTNO);
                param.Add("@HIS_STANDER_NAME", iPAdmission.HIS_STANDER_NAME);
                param.Add("@HIS_STANDER_CONTACTNO", iPAdmission.HIS_STANDER_CONTACTNO);
                param.Add("@HIS_IS_DISCHARGE", iPAdmission.HIS_IS_DISCHARGE);
                param.Add("@HIS_ReasonForAdmission", iPAdmission.HIS_ReasonForAdmission);
                param.Add("@HIS_Comments", iPAdmission.HIS_Comments);
                param.Add("@HIS_DepartmentID", iPAdmission.HIS_DepartmentID);
                param.Add("@HIS_MOTHERID", iPAdmission.HIS_MOTHERID);
                param.Add("@HIS_MOTHERADMIT_ID", iPAdmission.HIS_MOTHERADMIT_ID);
                param.Add("@HIS_DELIVERY_TYPE", iPAdmission.HIS_DELIVERY_TYPE);
                param.Add("@HIS_DELIVERY_TIME", iPAdmission.HIS_DELIVERY_TIME);
                param.Add("@HIS_BabyWeight", iPAdmission.HIS_BabyWeight);
                param.Add("@HIS_TotalnoofBabys", iPAdmission.HIS_TotalnoofBabys);
                param.Add("@HospitalId", iPAdmission.HospitalID);
                param.Add("@HIS_Insuranceactive", iPAdmission.HIS_Insuranceactive);
                param.Add("@HIS_InsuranceCompanyID", iPAdmission.HIS_InsuranceCompanyID);
                param.Add("@His_Insurancecompany", iPAdmission.His_Insurancecompany);
                param.Add("@His_Insurancepolicyno", iPAdmission.His_Insurancepolicyno);
                param.Add("@His_InsuranceExpirydate", iPAdmission.His_InsuranceExpirydate);
                param.Add("@His_InsuranceHoldername", iPAdmission.His_InsuranceHoldername);
                param.Add("@His_InsuranceAuthoriseactive", iPAdmission.His_InsuranceAuthoriseactive);
                param.Add("@His_InsuranceRequestAmt", iPAdmission.His_InsuranceRequestAmt);
                param.Add("@His_InsuranceApprovedAmt", iPAdmission.His_InsuranceApprovedAmt);
                param.Add("@His_InsuranceReferenceId", iPAdmission.His_InsuranceReferenceId);
                param.Add("@His_InsuranceAuthorisationDate", iPAdmission.His_InsuranceAuthorisationDate);
                param.Add("@His_InsuranceRelationship", iPAdmission.His_InsuranceRelationship);
                param.Add("@HIS_IsCompany", iPAdmission.HIS_IsCompany);
                param.Add("@HIS_CompanyID", iPAdmission.HIS_CompanyID);
                param.Add("@ClinicID", iPAdmission.ClinicID);
                param.Add("@NewAdmissionID", iPAdmission.AdmissionID);
                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Emr")))
                {
                    object Value = db.ExecuteScalar<object>(spName, param, commandType: CommandType.StoredProcedure);
                    if (Value != null)
                    {
                        retValue = Convert.ToInt32(Value);
                    }
                }
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return retValue;
        }


        public int UpdateIpAdmissionByHospitalId(IPAdmission iPAdmission)
        {
            int retValue = 0;
            try
            {
                string spName = "UpdateIPAdmissionDtl";
                var param = new DynamicParameters();
                param.Add("@HIS_Pat_AdmissionID", iPAdmission.HIS_Pat_AdmissionID);
                param.Add("@HIS_PatientID", iPAdmission.HIS_PatientID);
                param.Add("@HIS_Primary_BedID", iPAdmission.HIS_AdmitBedID);
                param.Add("@HIS_AdmitBedID", iPAdmission.HIS_AdmitBedID);
                param.Add("@HIS_AdmitDtTime", iPAdmission.HIS_AdmitDtTime);
                param.Add("@HIS_Admit_DrID", iPAdmission.HIS_Admit_DrID);
                param.Add("@HIS_CurrentBedID", iPAdmission.HIS_CurrentBedID);
                param.Add("@HIS_NEXT_OF_KIN", iPAdmission.HIS_NEXT_OF_KIN);
                param.Add("@HIS_CONTACTNO", iPAdmission.HIS_CONTACTNO);
                param.Add("@HIS_STANDER_NAME", iPAdmission.HIS_STANDER_NAME);
                param.Add("@HIS_STANDER_CONTACTNO", iPAdmission.HIS_STANDER_CONTACTNO);
                param.Add("@HIS_IS_DISCHARGE", iPAdmission.HIS_IS_DISCHARGE);
                param.Add("@HIS_ReasonForAdmission", iPAdmission.HIS_ReasonForAdmission);
                param.Add("@HIS_Comments", iPAdmission.HIS_Comments);
                param.Add("@HIS_DepartmentID", iPAdmission.HIS_DepartmentID);
                param.Add("@HIS_Insuranceactive", iPAdmission.HIS_Insuranceactive);
                param.Add("@HIS_InsuranceCompanyID", iPAdmission.HIS_InsuranceCompanyID);
                param.Add("@His_Insurancecompany", iPAdmission.His_Insurancecompany);
                param.Add("@His_Insurancepolicyno", iPAdmission.His_Insurancepolicyno);
                param.Add("@His_InsuranceExpirydate", iPAdmission.His_InsuranceExpirydate);
                param.Add("@His_InsuranceHoldername", iPAdmission.His_InsuranceHoldername);
                param.Add("@His_InsuranceRelationship", iPAdmission.His_InsuranceRelationship);
                param.Add("@His_InsuranceAuthoriseactive", iPAdmission.His_InsuranceAuthoriseactive);
                param.Add("@His_InsuranceRequestAmt", iPAdmission.His_InsuranceRequestAmt);
                param.Add("@His_InsuranceApprovedAmt", iPAdmission.His_InsuranceApprovedAmt);
                param.Add("@His_InsuranceReferenceId", iPAdmission.His_InsuranceReferenceId);
                param.Add("@His_InsuranceAuthorisationDate", iPAdmission.His_InsuranceAuthorisationDate);
                param.Add("@HIS_IsCompany", iPAdmission.HIS_IsCompany);
                param.Add("@HIS_CompanyID", iPAdmission.HIS_CompanyID);
                param.Add("@HIS_Remarks", iPAdmission.HIS_Remarks);//add new one
                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Emr")))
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

        public int UpdateToInsuranceByAdmissionId(IPAdmission iPAdmission)
        {
            int retValue = 0;
            try
            {
                string spName = "UpdateIpInsuranceDtl";
                var param = new DynamicParameters();
                param.Add("@HIS_Pat_AdmissionID", iPAdmission.HIS_Pat_AdmissionID);
                param.Add("@HIS_Insuranceactive", iPAdmission.HIS_Insuranceactive);
                param.Add("@HIS_InsuranceCompanyID", iPAdmission.HIS_InsuranceCompanyID);
                param.Add("@His_Insurancecompany", iPAdmission.His_Insurancecompany);
                param.Add("@His_Insurancepolicyno", iPAdmission.His_Insurancepolicyno);
                param.Add("@His_InsuranceExpirydate", iPAdmission.His_InsuranceExpirydate);
                param.Add("@His_InsuranceHoldername", iPAdmission.His_InsuranceHoldername);
                param.Add("@His_InsuranceRelationship", iPAdmission.His_InsuranceRelationship);
                param.Add("@His_InsuranceAuthoriseactive", iPAdmission.His_InsuranceAuthoriseactive);
                param.Add("@His_InsuranceRequestAmt", iPAdmission.His_InsuranceRequestAmt);
                param.Add("@His_InsuranceApprovedAmt", iPAdmission.His_InsuranceApprovedAmt);
                param.Add("@His_InsuranceReferenceId", iPAdmission.His_InsuranceReferenceId);
                param.Add("@His_InsuranceAuthorisationDate", iPAdmission.His_InsuranceAuthorisationDate);
                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Emr")))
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
        public List<IPAdmission> GetReasonForAdmissionByHospitalId(string Search, long HospitalID)
        {
            List<IPAdmission> lstResult = new List<IPAdmission>();
            try
            {
                string spName = "GetReasonForAdmissionByHospitalId";
                var param = new DynamicParameters();
                param.Add("@Search", Search);
                param.Add("@HospitalId", HospitalID);
                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Emr")))
                {
                    lstResult = db.Query<IPAdmission>(spName, param, commandType: CommandType.StoredProcedure).AsList<IPAdmission>();
                }
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return lstResult;
        }
       
         public List<IPAdmission> CreateNewIpAdmissionByAdmissionID(string AdmissionID)
        {
            List<IPAdmission> lstResult = new List<IPAdmission>();
            try
            {
                string spName = "CreateNewIpAdmissionByAdmissionID";
                var param = new DynamicParameters();
                param.Add("@AdmissionID", AdmissionID);
                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Emr")))
                {
                    lstResult = db.Query<IPAdmission>(spName, param, commandType: CommandType.StoredProcedure).AsList<IPAdmission>();
                }
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return lstResult;
        }


        public List<IPAdmission> ChekPatientAdmitornot(string PatientId, long HospitalId)
        {
            List<IPAdmission> lstResult = new List<IPAdmission>();
            try
            {
                string spName = "ChekPatientAdmitornotByHospitalId";
                var param = new DynamicParameters();
                param.Add("@PatientId", PatientId);
                param.Add("@HospitalId", HospitalId);
                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Emr")))
                {
                    lstResult = db.Query<IPAdmission>(spName, param, commandType: CommandType.StoredProcedure).AsList<IPAdmission>();
                }
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return lstResult;
        }

        public List<BedMasterInfo> GetBedStatusIdByBedStatus(string BedStatus)
        {
            List<BedMasterInfo> lstResult = new List<BedMasterInfo>();
            try
            {
                string spName = "GetBedStatusIdByBedId";
                var param = new DynamicParameters();
                param.Add("@BedStatus", BedStatus);
                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Emr")))
                {
                    lstResult = db.Query<BedMasterInfo>(spName, param, commandType: CommandType.StoredProcedure).AsList<BedMasterInfo>();
                }
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return lstResult;
        }

        public int UpdateBedStatusByBedId(long bedStatusId, long BedId, long HospitalId)
        {
            int retValue = 0;
            try
            {
                string spName = "UpdateBedStatusByHospitalId";
                var param = new DynamicParameters();
                param.Add("@bedStatusId", bedStatusId);
                param.Add("@BedId", BedId);
                param.Add("@HospitalId", HospitalId);

                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Emr")))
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


        public List<Patient> GetPatientVisitDate(long PatSeqID)
        {
            List<Patient> lstResult = new List<Patient>();
            try
            {
                string spName = "GetPatientVisitDate";
                var param = new DynamicParameters();
                param.Add("@PatSeqID", PatSeqID);
                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Emr")))
                {
                    lstResult = db.Query<Patient>(spName, param, commandType: CommandType.StoredProcedure).AsList<Patient>();
                }
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return lstResult;
        }

        public int GetIPAdmissionIdByHospitalId(long HospitalID)
        {
            int retValue = 0;
            try
            {
                string spName = "GetIPAdmissionIdByHospitalId";
                var param = new DynamicParameters();
                param.Add("@HospitalID", HospitalID);
                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Emr")))
                {
                    object RetValue = db.ExecuteScalar(spName, param, commandType: CommandType.StoredProcedure);
                    if (RetValue != null)
                    {
                        retValue = Convert.ToInt32(RetValue);
                    }
                }
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return retValue;
        }

        public int UpdateAdmitIdByHospitalId(int AdmissionId, long HospitalID)
        {
            int retValue = 0;
            try
            {
                string spName = "UpdateAdmitIdByHospitalId";
                var param = new DynamicParameters();
                param.Add("@HIS_IPAdmissionId", AdmissionId);
                param.Add("@HospitalID", HospitalID);
                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Emr")))
                {
                    object RetValue = db.ExecuteScalar(spName, param, commandType: CommandType.StoredProcedure);
                    if (RetValue != null)
                    {
                        retValue = Convert.ToInt32(RetValue);
                    }
                }
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return retValue;
        }

        public int CreateNewIPBedMovement(IPAdmission iPAdmission)
        {
            int retValue = 0;
            try
            {
                string spName = "CreateIPBedMovement";
                var param = new DynamicParameters();
                param.Add("@HIS_IP_ADMITID", iPAdmission.HIS_Pat_AdmissionID);
                param.Add("@HIS_IP_BEDID", iPAdmission.HIS_AdmitBedID);
                param.Add("@HIS_IP_BED_INDATE", iPAdmission.HIS_IP_BED_INDATE);
                param.Add("@HIS_IP_BED_INTIME", iPAdmission.HIS_IP_BED_INTIME);
                param.Add("@HIS_IP_BED_PRIMARY", iPAdmission.HIS_IP_BED_PRIMARY);
                param.Add("@HIS_IP_IS_BEDMOVEMENT_Active", iPAdmission.HIS_IP_IS_BEDMOVEMENT_Active);
                param.Add("@HIS_IP_CREATEDDATETIME", iPAdmission.CreatedDateTime);
                param.Add("@HIS_IP_CREATEDUSER", iPAdmission.CreatedUser);
                param.Add("@HospitalId", iPAdmission.HospitalID);

                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Emr")))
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

        public int UpdateIPBedMovement(IPAdmission iPAdmission)
        {
            int retValue = 0;
            try
            {
                string spName = "UpdateIPBedMovement";
                var param = new DynamicParameters();
                param.Add("@HIS_IP_ADMITID", iPAdmission.HIS_Pat_AdmissionID);
                param.Add("@HIS_IP_BEDID", iPAdmission.HIS_AdmitBedID);
                param.Add("@HIS_IP_BED_INDATE", iPAdmission.HIS_IP_BED_INDATE);
                param.Add("@HIS_IP_BED_INTIME", iPAdmission.HIS_IP_BED_INTIME);
                param.Add("@HIS_IP_BED_PRIMARY", iPAdmission.HIS_IP_BED_PRIMARY);
                param.Add("@HIS_IP_IS_BEDMOVEMENT_Active", iPAdmission.HIS_IP_IS_BEDMOVEMENT_Active);
                param.Add("@HIS_IP_MODIFIEDDATETIME", iPAdmission.CreatedDateTime);
                param.Add("@HIS_IP_CREATEDUSER", iPAdmission.CreatedUser);
                param.Add("@HospitalId", iPAdmission.HospitalID);

                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Emr")))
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

        public List<IPAdmission> GetPrintAdmissionDetailsByAdmissionId(long AdmissionId, long HospitalID)
        {
            List<IPAdmission> lstResult = new List<IPAdmission>();
            try
            {
                string spName = "GetPrintDetailsForIPAdmission";
                var param = new DynamicParameters();
                param.Add("@Admission", AdmissionId);
                param.Add("@HospitalId", HospitalID);
                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Emr")))
                {
                    lstResult = db.Query<IPAdmission>(spName, param, commandType: CommandType.StoredProcedure).AsList<IPAdmission>();
                }
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return lstResult;
        }
        public List<HolderReleationInfo> GetInsuranceHolderRelationship(long SeqID)
        {
            List<HolderReleationInfo> lstResult = new List<HolderReleationInfo>();
            try
            {
                string spName = "GetInsuranceHolderRelationship";
                var param = new DynamicParameters();
                param.Add("@SeqID", SeqID);
                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Emr")))
                {
                    lstResult = db.Query<HolderReleationInfo>(spName, param, commandType: CommandType.StoredProcedure).AsList<HolderReleationInfo>();
                }
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return lstResult;
        }
        public List<IPPatAdmissionMain> GetBedListByBedStatusID(int BedStatusID, long AdmitID, long HospitalID)
        {
            List<IPPatAdmissionMain> lstResult = new List<IPPatAdmissionMain>();
            try
            {
                string SpName = "GetBedListByBedStatusID";
                var param = new DynamicParameters();
                param.Add("@BedStatusID", BedStatusID);
                param.Add("@AdmitID", AdmitID);
                param.Add("@HospitalID", HospitalID);
                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Emr")))
                {
                    lstResult = db.Query<IPPatAdmissionMain>(SpName, param, commandType: CommandType.StoredProcedure).AsList<IPPatAdmissionMain>();
                }
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }

            return lstResult;
        }
        public List<Patient> GetAdmittedFemalePatientIDbySearch(string Search, long Hospitalid,long ClinicID)
        {
            List<Patient> lstPatID = new List<Patient>();
            try
            {
                string SpName = "GetAdmittedFemalePatientIDbySearch";
                var parm = new DynamicParameters();
                parm.Add("@Search", Search);
                parm.Add("@Hospitalid", Hospitalid);
                parm.Add("@ClinicID", ClinicID);

                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Emr")))
                {
                    lstPatID = db.Query<Patient>(SpName, parm, commandType: CommandType.StoredProcedure).AsList<Patient>();
                    return lstPatID;
                }
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
                return lstPatID;
            }
        }
        public List<HolderReleationInfo> GetHolderReleation()
        {
            List<HolderReleationInfo> lstResult = new List<HolderReleationInfo>();
            try
            {
                string spName = "GetHolderReleation";

                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Emr")))
                {
                    lstResult = db.Query<HolderReleationInfo>(spName, null, commandType: CommandType.StoredProcedure).AsList<HolderReleationInfo>();
                }
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return lstResult;
        }

        public List<IPAdmission> CheckBedOccupiedOrNot(string AdmitDate, string AdmitTime, long bedId, long HospitalID)
        {
            List<IPAdmission> lstResult = new List<IPAdmission>();
            try
            {
                string Dates = AdmitDate + " " + AdmitTime;
                string spName = "GetBedOccupancyDetailsByHospitalId";
                var param = new DynamicParameters();
                param.Add("@AdmitDate", AdmitDate);
                param.Add("@AdmitTime", AdmitTime);
                param.Add("@bedId", bedId);
                param.Add("@HospitalID", HospitalID);
                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Emr")))
                {
                    lstResult = db.Query<IPAdmission>(spName, param, commandType: CommandType.StoredProcedure).AsList<IPAdmission>();
                }

            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return lstResult;
        }
        public int ConvertIPAdmissionToCompany(IPAdmission iPAdmission)
        {
            int retValue = 0;
            try
            {
                string spName = "ConvertIPAdmissionToCompany";
                var param = new DynamicParameters();
                param.Add("@HIS_Pat_AdmissionID", iPAdmission.HIS_Pat_AdmissionID);
                param.Add("@HIS_IsCompany", iPAdmission.HIS_IsCompany);
                param.Add("@HIS_CompanyID", iPAdmission.HIS_CompanyID);
                param.Add("@HospitalID", iPAdmission.HospitalID);

                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Emr")))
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
        public List<IPAdmission> GetNonCompanyIPPatient(string Search, long HospitalID, long ClinicID)
        {
            List<IPAdmission> lstResult = new List<IPAdmission>();
            try
            {
                string spName = "GetNonCompanyIPPatient";
                var param = new DynamicParameters();
                param.Add("@Search", Search);
                param.Add("@HospitalID", HospitalID);
                param.Add("@ClinicID", ClinicID);

                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Emr")))
                {
                    lstResult = db.Query<IPAdmission>(spName, param, commandType: CommandType.StoredProcedure).AsList<IPAdmission>();
                }

            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }

            return lstResult;
        }
        public List<PatCompanyInfo> GetCompanyPatinetByHospital(long HospitalID, string Search, long ClinicID)
        {
            List<PatCompanyInfo> lstResult = new List<PatCompanyInfo>();
            try
            {
                string spName = "GetCompanyPatinetByHospital";
                var param = new DynamicParameters();
                param.Add("@HospitalID", HospitalID);
                param.Add("@Search", Search);
                param.Add("@ClinicID", ClinicID);
                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Emr")))
                {
                    lstResult = db.Query<PatCompanyInfo>(spName, param, commandType: CommandType.StoredProcedure).AsList<PatCompanyInfo>();
                }
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }

            return lstResult;
        }
        public List<PatCompanyInfo> GetCompanyPatByPatientID(long HospitalID, string PatientID,long ClinicID)
        {
            List<PatCompanyInfo> lstResult = new List<PatCompanyInfo>();
            try
            {
                string spName = "GetCompanyPatByPatientID";
                var param = new DynamicParameters();
                param.Add("@PatientID", PatientID);
                param.Add("@HospitalID", HospitalID);
                param.Add("@ClinicID", ClinicID);
                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Emr")))
                {
                    lstResult = db.Query<PatCompanyInfo>(spName, param, commandType: CommandType.StoredProcedure).AsList<PatCompanyInfo>();
                }
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }

            return lstResult;
        }
        public int UpdateCompanyChangesByVisit(PatCompanyInfo patCompanyInfo)
        {
            int retValue = 0;
            try
            {
                string spName = "UpdateCompanyChangesByVisit";
                var param = new DynamicParameters();
                param.Add("@GroupId", patCompanyInfo.GroupId);
                param.Add("@GroupName", patCompanyInfo.GroupName);
                param.Add("@StaffID", patCompanyInfo.StaffID);
                param.Add("@StaffDepartment", patCompanyInfo.StaffDepartment);
                param.Add("@VisitID", patCompanyInfo.VisitID);
                param.Add("@PatType", patCompanyInfo.PatType);
                param.Add("@PatientTypeID", patCompanyInfo.PatientTypeID);

                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Emr")))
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
        public int ChangeCompanyOrderByVisit(string VisitID, int GroupId, int UserID)
        {
            int retValue = 0;
            try
            {
                string spName = "ChangeCompanyOrderByVisit";
                var param = new DynamicParameters();
                param.Add("@VisitID", VisitID);
                param.Add("@GroupId", GroupId);
                param.Add("@ModifyDt", DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"));
                param.Add("@ModifiedBy", UserID);
                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Emr")))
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
        public int ChangeCompanyByAdmitID(int AdmitID, bool IsCompany, int GroupID, long HospitalID)
        {
            int retValue = 0;
            try
            {
                string spName = "ChangeCompanyByAdmitID";
                var param = new DynamicParameters();
                param.Add("@HIS_Pat_AdmissionID", AdmitID);
                param.Add("@HIS_IsCompany", IsCompany);
                param.Add("@HIS_CompanyID", GroupID);
                param.Add("@HospitalID", HospitalID);
                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Emr")))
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
        public List<PatCompanyInfo> GetIPCompanyPatByPatientID(long HospitalID, string PatientID,long ClinicID)
        {
            List<PatCompanyInfo> lstResult = new List<PatCompanyInfo>();
            try
            {
                string spName = "GetIPCompanyPatByPatientID";
                var param = new DynamicParameters();
                param.Add("@PatientID", PatientID);
                param.Add("@HospitalID", HospitalID);
                param.Add("@ClinicID", ClinicID);
                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Emr")))
                {
                    lstResult = db.Query<PatCompanyInfo>(spName, param, commandType: CommandType.StoredProcedure).AsList<PatCompanyInfo>();
                }
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }

            return lstResult;
        }
        public List<CompanyIPorder> GetCompanyIPorderByAdmitID(int AdmitID, long HospitalID)
        {
            List<CompanyIPorder> lstResult = new List<CompanyIPorder>();
            try
            {
                string spName = "GetCompanyIPorderByAdmitID";
                var param = new DynamicParameters();
                param.Add("@HIS_IP_PatAdmissionID", AdmitID);
                param.Add("@HospitalID", HospitalID);
                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Emr")))
                {
                    lstResult = db.Query<CompanyIPorder>(spName, param, commandType: CommandType.StoredProcedure).AsList<CompanyIPorder>();
                }
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }

            return lstResult;
        }
        public int UpdateCompanyIPorderDtlByAdmitID(CompanyIPorder companyIPorder, long HospitalID)
        {
            int retValue = 0;
            try
            {
                string spName = "UpdateCompanyIPorderDtlByAdmitID";
                var param = new DynamicParameters();
                param.Add("@HIS_IP_OrdPrice", companyIPorder.HIS_IP_OrdPrice);
                param.Add("@HIS_IP_Ord_RowTotal", companyIPorder.HIS_IP_Ord_RowTotal);
                param.Add("@HIS_IP_PatAdmissionID", companyIPorder.AdmitID);
                param.Add("@HIS_IP_ORDER_TestID", companyIPorder.HIS_IP_ORDER_TestID);
                param.Add("@HospitalID", HospitalID);
                param.Add("@HIS_IP_ORDERID", companyIPorder.HIS_IP_ORDERID);
                param.Add("@PH_Bill_no", companyIPorder.PH_Bill_no);
                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Emr")))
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
        public List<IPSurgeonview> GetIPSurgeonView(string FromDate, string ToDate, long HospitalID,string Search,string PatType, int PageIndex, int PageSize)
        {
            List<IPSurgeonview> lstResult = new();
            try
            {
                string spName = "GetIPSurgeonView";
                var param = new DynamicParameters();

                param.Add("@StartDate", FromDate);
                param.Add("@EndDate", ToDate);

                param.Add("@HospitalID", HospitalID);
                param.Add("@PatientName", Search);
                param.Add("@PatientType", PatType);
                param.Add("@PageNumber", PageIndex);
                param.Add("@PageSize", PageSize);
                using IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Emr"));
                lstResult = db.Query<IPSurgeonview>(spName, param, commandType: CommandType.StoredProcedure).AsList<IPSurgeonview>();
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }

            return lstResult;
        }

        public List<IPMOPPatient> GetOPPatientDetails(string? startDate, string? endDate, long hospitalId, string FilterField, string FilterOperator, string FilterValue, string Search, string patientType, int pageNumber, int pageSize,
    string? sortColumn, string? sortOrder)
        {
            List<IPMOPPatient> lstResult = new();
            try
            {
                string spName = "GetOPPatientDetails";
                var param = new DynamicParameters();

                // ✅ Pass empty string instead of null
                param.Add("@StartDate", string.IsNullOrWhiteSpace(startDate) ? "" : startDate);
                param.Add("@EndDate", string.IsNullOrWhiteSpace(endDate) ? "" : endDate);
                param.Add("@HospitalID", hospitalId);

                param.Add("@FilterField", string.IsNullOrWhiteSpace(FilterField) ? "" : FilterField);
                param.Add("@FilterOperator", string.IsNullOrWhiteSpace(FilterOperator) ? "" : FilterOperator);
                param.Add("@FilterValue",string.IsNullOrWhiteSpace(FilterValue) ? "" : FilterValue);
                //param.Add("@ClinicID", clinicId);
                param.Add("@Search", string.IsNullOrWhiteSpace(Search) ? "" : Search);
                param.Add("@PatientType", string.IsNullOrWhiteSpace(patientType) ? "" : patientType);
                param.Add("@PageNumber", pageNumber);
                param.Add("@PageSize", pageSize);
                param.Add("@SortColumn", string.IsNullOrWhiteSpace(sortColumn) ? "" : sortColumn);
                param.Add("@SortOrder", string.IsNullOrWhiteSpace(sortOrder) ? "" : sortOrder);

                using IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Emr"));
                lstResult = db.Query<IPMOPPatient>(spName, param, commandType: CommandType.StoredProcedure).AsList();
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }

            return lstResult;
        }


        public List<IPSurgeonview> GetPatientTypeDetailsByPatientID(string UHID)
        {
            List<IPSurgeonview> lstResult = new();
            try
            {
                string spName = "GetPatientTypeDetailsByPatientID";
                var param = new DynamicParameters();
                param.Add("@PatientID", UHID);                 
                using IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Emr"));
                lstResult = db.Query<IPSurgeonview>(spName, param, commandType: CommandType.StoredProcedure).AsList<IPSurgeonview>();
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }

            return lstResult;
        }



    }
}
