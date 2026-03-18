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
    public class EmrRepo : IEmrRepo
    {
        private readonly IDBConnection _dBConnection;
        private readonly IConfiguration _configuration;
        private readonly IErrorlog _errorlog;
        private readonly IPHDBConnection _iPHDBConnection;
        public EmrRepo(IDBConnection dBConnection, IConfiguration configuration, IErrorlog errorlog, IPHDBConnection iPHDBConnection)
        {
            _dBConnection = dBConnection;
            _configuration = configuration;
            _errorlog = errorlog;
            _iPHDBConnection = iPHDBConnection;
        }
        public int CreateNewPatinetHistory(PatientHistory history)
        {
            int Result = 0;
            try
            {
                string spName = "CreateNewPatientHistory";
                var param = new DynamicParameters();
                param.Add("@PatientID", history.PatientID);
                param.Add("@VisitID", history.VisitID);
                param.Add("@SimilarEpisodes", history.SimilarEpisodes);
                param.Add("@Duration", history.Duration);
                param.Add("@TreatmentTaken", history.TreatmentTaken);
                param.Add("@BloodTransfusion", history.BloodTransfusion);
                param.Add("@ReactionComments", history.ReactionComments);
                param.Add("@GenitalReproductiveHistory", history.GenitalReproductiveHistory);
                param.Add("@Gravida", history.Gravida);
                param.Add("@Para", history.Para);
                param.Add("@Abortion", history.Abortion);
                param.Add("@Proterm", history.Proterm);
                param.Add("@FullTerm", history.FullTerm);
                param.Add("@LivingChildren", history.LivingChildren);
                param.Add("@MenstrualHistory", history.MenstrualHistory);
                param.Add("@Menopause", history.Menopause);
                param.Add("@MenopauseText", history.MenopauseText);
                param.Add("@LMPDate", history.LMPDate);
                param.Add("@ASNSAD", history.ASNSAD);
                param.Add("@COX2", history.COX2);
                param.Add("@Insulin", history.Insulin);
                param.Add("@Anticoagulant", history.Anticoagulant);
                param.Add("@AntibioticProphylaxis", history.AntibioticProphylaxis);
                param.Add("@RelevantHistory", history.RelevantHistory);
                param.Add("@SurgicalHistory", history.SurgicalHistory);
                param.Add("@CreateUser", history.CreateUser);
                param.Add("@Createdatetime", history.Createdatetime);
                param.Add("@Modifiedatetime", history.Modifiedatetime);
                param.Add("@ModifiedUser", history.ModifiedUser);
                param.Add("@IsActive", history.IsActive);
                param.Add("@HospitalID", history.HospitalID);
                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Emr")))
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
        public int UpdatePatinetHistory(PatientHistory history)
        {
            int Result = 0;
            try
            {
                string spName = "UpdatePatientHistory";
                var param = new DynamicParameters();
                param.Add("@HistorySeqID", history.HistorySeqID);
                param.Add("@SimilarEpisodes", history.SimilarEpisodes);
                param.Add("@Duration", history.Duration);
                param.Add("@TreatmentTaken", history.TreatmentTaken);
                param.Add("@BloodTransfusion", history.BloodTransfusion);
                param.Add("@ReactionComments", history.ReactionComments);
                param.Add("@GenitalReproductiveHistory", history.GenitalReproductiveHistory);
                param.Add("@Gravida", history.Gravida);
                param.Add("@Para", history.Para);
                param.Add("@Abortion", history.Abortion);
                param.Add("@Proterm", history.Proterm);
                param.Add("@FullTerm", history.FullTerm);
                param.Add("@LivingChildren", history.LivingChildren);
                param.Add("@MenstrualHistory", history.MenstrualHistory);
                param.Add("@Menopause", history.Menopause);
                param.Add("@MenopauseText", history.MenopauseText);
                param.Add("@LMPDate", history.LMPDate);
                param.Add("@ASNSAD", history.ASNSAD);
                param.Add("@COX2", history.COX2);
                param.Add("@Insulin", history.Insulin);
                param.Add("@Anticoagulant", history.Anticoagulant);
                param.Add("@AntibioticProphylaxis", history.AntibioticProphylaxis);
                param.Add("@RelevantHistory", history.RelevantHistory);
                param.Add("@SurgicalHistory", history.SurgicalHistory);
                param.Add("@Modifiedatetime", history.Modifiedatetime);
                param.Add("@ModifiedUser", history.ModifiedUser);
                param.Add("@IsActive", history.IsActive);

                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Emr")))
                {
                    Result = db.Execute(spName, param, commandType: CommandType.StoredProcedure);
                }
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return Result;
        }
        public long IsUpdateCheck(string VisitID, string CurrentDateTime)
        {
            long Result = 0;
            try
            {
                string SpName = "IsPatHistoryUpdateCheck";
                var param = new DynamicParameters();
                param.Add("@VisitID", VisitID);
                param.Add("@CurrentDatetime", CurrentDateTime);
                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Emr")))
                {
                    object retValue = db.ExecuteScalar<object>(SpName, param, commandType: CommandType.StoredProcedure);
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
        public List<PatientHistoryView> GetLatestPatHistoryByVisitID(string PatientId)
        {
            List<PatientHistoryView> lstResult = new List<PatientHistoryView>();
            try
            {
                string spName = "GetLatestPatientHistoryByVisitID";
                var parm = new DynamicParameters();
                parm.Add("@PatientId", PatientId);
                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Emr")))
                {
                    lstResult = db.Query<PatientHistoryView>(spName, parm, commandType: CommandType.StoredProcedure).AsList<PatientHistoryView>();
                }
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return lstResult;
        }
        public List<PatientHistoryView> GetLatestPatientHistoryByPatientID(string PatientId, long HospitalID)
        {
            List<PatientHistoryView> lstResult = new List<PatientHistoryView>();
            try
            {
                string spName = "GetLatestPatientHistoryByPatientID";
                var parm = new DynamicParameters();
                parm.Add("@PatientId", PatientId);
                parm.Add("@HospitalID", HospitalID);
                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Emr")))
                {
                    lstResult = db.Query<PatientHistoryView>(spName, parm, commandType: CommandType.StoredProcedure).AsList<PatientHistoryView>();
                }
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return lstResult;
        }
        public List<PatientHistoryView> GetPatientHistoryByHistoryID(long SeqID)
        {
            List<PatientHistoryView> lstResult = new List<PatientHistoryView>();
            try
            {
                string spName = "GetPatientHistoryByHistoryID";
                var parm = new DynamicParameters();
                parm.Add("@HistorySeqID", SeqID);
                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Emr")))
                {
                    lstResult = db.Query<PatientHistoryView>(spName, parm, commandType: CommandType.StoredProcedure).AsList<PatientHistoryView>();
                }
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return lstResult;
        }
        public List<HealthHabit> GetAllHealthHabits(long Hospitalid)
        {
            List<HealthHabit> lstResult = new List<HealthHabit>();
            try
            {
                string spName = "GetAllHealthHabits";
                var parm = new DynamicParameters();
                parm.Add("@HospitalID", Hospitalid);
                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Emr")))
                {
                    lstResult = db.Query<HealthHabit>(spName, parm, commandType: CommandType.StoredProcedure).AsList<HealthHabit>();
                }
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return lstResult;
        }
        public List<HealthHabit> GetAllHealthHabitsBySearchTearm(long Hospitalid, string SearchTerm)
        {
            List<HealthHabit> lstResult = new List<HealthHabit>();
            try
            {
                string spName = "GetAllHealthHabitsBySearchTearm";
                var parm = new DynamicParameters();
                parm.Add("@HospitalID", Hospitalid);
                parm.Add("@SearchTerm", SearchTerm);
                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Emr")))
                {
                    lstResult = db.Query<HealthHabit>(spName, parm, commandType: CommandType.StoredProcedure).AsList<HealthHabit>();
                }
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return lstResult;
        }
        public int CreateNewHealthHabit(HealthHabit habit)
        {
            int Result = 0;
            try
            {
                string healthhabit = habit.Habits.Trim();
                string spName = "CreateNewHealthHabit";
                var param = new DynamicParameters();
                param.Add("@Habits", healthhabit);
                param.Add("@CreatedUser", habit.CreatedUser);
                param.Add("@CreateDatetime", habit.CreateDatetime);
                param.Add("@ModifieDatetime", habit.ModifieDatetime);
                param.Add("@ModifiedUser", habit.ModifiedUser);
                param.Add("@HospitalID", habit.HospitalID);
                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Emr")))
                {
                    object retValue = db.ExecuteScalar(spName, param, commandType: CommandType.StoredProcedure);
                    if (retValue != null)
                    {
                        Result = Convert.ToInt32(retValue);
                        CreateNewCommonHealthHabit(habit);
                    }
                }

            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return Result;
        }
        public int CreateNewCommonHealthHabit(HealthHabit habit)
        {
            int Result = 0;
            try
            {
                string healthhabit = habit.Habits.Trim();
                string sp = "CheckCommonHealthHabit";
                var parameter = new DynamicParameters();
                parameter.Add("@Habits", healthhabit);
                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Emr")))
                {
                    object retValue1 = db.ExecuteScalar(sp, parameter, commandType: CommandType.StoredProcedure);
                    if (retValue1 == null || Convert.ToInt32(retValue1) == 0)
                    {
                        string spName = "CreateNewCommonHealthHabit";
                        var param = new DynamicParameters();
                        param.Add("@Habits", healthhabit);
                        param.Add("@CreatedUser", habit.CreatedUser);
                        param.Add("@ModifieDatetime", habit.ModifieDatetime);
                        param.Add("@ModifiedUser", habit.ModifiedUser);
                        param.Add("@HospitalID", habit.HospitalID);

                        object retValue = db.ExecuteScalar(spName, param, commandType: CommandType.StoredProcedure);
                        if (retValue != null)
                        {
                            Result = Convert.ToInt32(retValue);
                        }
                    }
                }

            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return Result;
        }
        public long IsExistsHabitPicHdr(string PickListName, long HospitalID)
        {
            long Result = 0;
            try
            {
                string SpName = "IsExistsHabitPicHdr";
                var param = new DynamicParameters();
                param.Add("@PickListName", PickListName);
                param.Add("@HospitalID", HospitalID);
                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Emr")))
                {
                    object retValue = db.ExecuteScalar<object>(SpName, param, commandType: CommandType.StoredProcedure);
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
        public int CreateNewHbitPickListHeader(HealthHabitPicklistMaster picklistMaster)
        {
            int Result = 0;
            try
            {
                string spName = "CreateNewHabitPicklistMaster";
                var param = new DynamicParameters();
                param.Add("@PickListName", picklistMaster.PickListName);
                param.Add("@CreatedUser", picklistMaster.CreatedUser);
                param.Add("@CreateDatetime", picklistMaster.CreateDatetime);
                param.Add("@ModifieDatetime", picklistMaster.ModifieDatetime);
                param.Add("@ModifiedUser", picklistMaster.ModifiedUser);
                param.Add("@HospitalID", picklistMaster.HospitalID);
                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Emr")))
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
        public int CreateNewHbitPickListDetails(HealthHabitPickDetails pickDetails)
        {
            int Result = 0;
            try
            {
                string spName = "CreateNewHabitPicklistDetail";
                var param = new DynamicParameters();
                param.Add("@HabitHeaderSeqID", pickDetails.HabitHeaderSeqID);
                param.Add("@HabitSeqID", pickDetails.HabitSeqID);
                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Emr")))
                {
                    Result = db.Execute(spName, param, commandType: CommandType.StoredProcedure);
                }
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return Result;
        }
        public int DeleteHealthHabitsDetails(long HabitHeaderSeqID)
        {
            int Result = 0;
            try
            {
                string spName = "DeleteHealthHabitsDetails";
                var param = new DynamicParameters();
                param.Add("@HabitHeaderSeqID", HabitHeaderSeqID);
                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Emr")))
                {
                    Result = db.Execute(spName, param, commandType: CommandType.StoredProcedure);
                }
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return Result;
        }
        public List<HabitView> GetHabitsByPickListName(string PickListName, long Hospitalid)
        {
            List<HabitView> lstResult = new List<HabitView>();
            try
            {
                string spName = "GetHabitsByPickListName";
                var parm = new DynamicParameters();
                parm.Add("@PickListName", PickListName);
                parm.Add("@HospitalID", Hospitalid);
                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Emr")))
                {
                    lstResult = db.Query<HabitView>(spName, parm, commandType: CommandType.StoredProcedure).AsList<HabitView>();
                }
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return lstResult;
        }
        public List<HabitView> GetHabitPickListHeaderSearch(string Search, long Hospitalid)
        {
            List<HabitView> lstResult = new List<HabitView>();
            try
            {
                string spName = "GetHabitPickLstHeaderSearch";
                var param = new DynamicParameters();
                param.Add("@Search", Search);
                param.Add("@HospitalID", Hospitalid);
                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Emr")))
                {
                    lstResult = db.Query<HabitView>(spName, param, commandType: CommandType.StoredProcedure).AsList<HabitView>();
                }
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return lstResult;
        }
        public List<Allergies> GetAllergiesSearch(string Search)
        {
            List<Allergies> lstResult = new List<Allergies>();
            try
            {
                string spName = "GetAllergyBySearch";
                var param = new DynamicParameters();
                param.Add("@SearchTerm", Search);
                lstResult = SqlMapper.Query<Allergies>(_dBConnection.Connection(), spName, param, commandType: CommandType.StoredProcedure).AsList<Allergies>();
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return lstResult;
        }
        public int CreateNewAllergy(Allergies allergies)
        {
            int Result = 0;
            try
            {
                string allergy = allergies.Allergy.Trim();
                string spName = "CreateNewAllergy";
                var param = new DynamicParameters();
                param.Add("@Allergy", allergy);
                param.Add("@CreateUser", allergies.CreateUser);
                param.Add("@Createdatetime", allergies.Createdatetime);
                param.Add("@Modifiedatetime", allergies.Modifiedatetime);
                param.Add("@ModifiedUser", allergies.ModifiedUser);
                Result = SqlMapper.Execute(_dBConnection.Connection(), spName, param, commandType: CommandType.StoredProcedure);
                CreateNewCommonAllergy(allergies);
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return Result;
        }
        public int CreateNewCommonAllergy(Allergies allergies)
        {
            int Result = 0;
            try
            {
                string allergy = allergies.Allergy.Trim();
                string sp = "CheckCommonAllergy";
                var parameter = new DynamicParameters();
                parameter.Add("@Allergy", allergy);
                object retValue1 = SqlMapper.ExecuteScalar(_dBConnection.Connection(), sp, parameter, commandType: CommandType.StoredProcedure);
                if (retValue1 == null || Convert.ToInt32(retValue1) == 0)
                {
                    string spName = "CreateNewCommonAllergy";
                    var param = new DynamicParameters();
                    param.Add("@Allergy", allergy);
                    param.Add("@CreateUser", allergies.CreateUser);
                    param.Add("@Modifiedatetime", allergies.Modifiedatetime);
                    param.Add("@ModifiedUser", allergies.ModifiedUser);
                    Result = SqlMapper.Execute(_dBConnection.Connection(), spName, param, commandType: CommandType.StoredProcedure);
                }
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return Result;
        }
        public int CreateNewDiseases(Diseases diseases)
        {
            int Result = 0;
            try
            {
                string spName = "CreateNewDiseases";
                string disease = diseases.DiseasesName.Trim();
                var param = new DynamicParameters();
                param.Add("@Diseases", disease);
                param.Add("@CreatedUser", diseases.CreatedUser);
                param.Add("@CreateDatetime", diseases.CreateDatetime);
                param.Add("@ModifieDatetime", diseases.ModifieDatetime);
                param.Add("@ModifiedUser", diseases.ModifiedUser);
                param.Add("@HospitalID", diseases.HospitalID);
                param.Add("@IsActive", diseases.IsActive);
                object retValue = SqlMapper.ExecuteScalar(_dBConnection.Connection(), spName, param, commandType: CommandType.StoredProcedure);
                if (retValue != null)
                {
                    Result = Convert.ToInt32(retValue);
                    diseases.SeqID = Result;
                    CreateNewCommonDiseases(diseases);
                }
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return Result;
        }
        public int CreateNewCommonDiseases(Diseases diseases)
        {
            int Result = 0;
            try
            {
                string disease = diseases.DiseasesName.Trim();
                string sp = "CheckCommonDiseases";
                var parameter = new DynamicParameters();
                parameter.Add("@Diseases", disease);
                object retValue1 = SqlMapper.ExecuteScalar(_dBConnection.Connection(), sp, parameter, commandType: CommandType.StoredProcedure);
                if (retValue1 == null || Convert.ToInt32(retValue1) == 0)
                {
                    string spName = "CreateNewCommonDiseases";
                    var param = new DynamicParameters();
                    param.Add("@Diseases", disease);
                    param.Add("@CreatedUser", diseases.CreatedUser);
                    param.Add("@ModifieDatetime", diseases.ModifieDatetime);
                    param.Add("@ModifiedUser", diseases.ModifiedUser);
                    param.Add("@HospitalID", diseases.HospitalID);
                    param.Add("@IsActive", diseases.IsActive);
                    object retValue = SqlMapper.ExecuteScalar(_dBConnection.Connection(), spName, param, commandType: CommandType.StoredProcedure);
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
        public List<Diseases> GetAllDiseases(long Hospitalid)
        {
            List<Diseases> lstDiseases = new List<Diseases>();
            try
            {
                string spName = "GetAllDiseases";
                var param = new DynamicParameters();
                param.Add("@HospitalID", Hospitalid);
                lstDiseases = SqlMapper.Query<Diseases>(_dBConnection.Connection(), spName, param, commandType: CommandType.StoredProcedure).AsList<Diseases>();

            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return lstDiseases;
        }
        public List<Diseases> GetAllDiseasesBySearch(long Hospitalid, string Search)
        {
            List<Diseases> lstDiseases = new List<Diseases>();
            try
            {
                string spName = "GetAllDiseasesBySearch";
                var param = new DynamicParameters();
                param.Add("@HospitalID", Hospitalid);
                param.Add("@SearchTerm", Search);
                lstDiseases = SqlMapper.Query<Diseases>(_dBConnection.Connection(), spName, param, commandType: CommandType.StoredProcedure).AsList<Diseases>();

            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return lstDiseases;
        }
        public long IsExistsDiseasesPicHdr(string PickListName, long HospitalID)
        {
            long Result = 0;
            try
            {
                string SpName = "IsExistsDiseasesPicHdr";
                var param = new DynamicParameters();
                param.Add("@PickListName", PickListName);
                param.Add("@HospitalID", HospitalID);
                object retValue = SqlMapper.ExecuteScalar<object>(_dBConnection.Connection(), SpName, param, commandType: CommandType.StoredProcedure);
                if (retValue != null)
                {
                    Result = Convert.ToInt64(retValue);
                }
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return Result;
        }
        public int CreateNewDiseasesPickLstHeader(DiseasesPicLstHeader picLstHeader)
        {
            int Result = 0;
            try
            {
                string spName = "CreateNewDiseasesPickLstHeader";
                var param = new DynamicParameters();
                param.Add("@PickListName", picLstHeader.PickListName);
                param.Add("@CreatedUser", picLstHeader.CreatedUser);
                param.Add("@CreateDatetime", picLstHeader.CreateDatetime);
                param.Add("@ModifieDatetime", picLstHeader.ModifieDatetime);
                param.Add("@ModifiedUser", picLstHeader.ModifiedUser);
                param.Add("@HospitalID", picLstHeader.HospitalID);
                object retValue = SqlMapper.ExecuteScalar(_dBConnection.Connection(), spName, param, commandType: CommandType.StoredProcedure);
                if (retValue != null)
                {
                    Result = Convert.ToInt32(retValue);
                    picLstHeader.PickLstSeqId = Result;
                }
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return Result;
        }
        public int CreateNewDiseasesPickLstDetails(DiseasesPickLstDeatils pickLstDeatils)
        {
            int Result = 0;
            try
            {
                string spName = "CreateNewDiseasesPickLstDeatils";
                var param = new DynamicParameters();
                param.Add("@DiseasesPickID", pickLstDeatils.DiseasesPickID);
                param.Add("@DiseasesSeqId", pickLstDeatils.DiseasesSeqId);
                Result = SqlMapper.Execute(_dBConnection.Connection(), spName, param, commandType: CommandType.StoredProcedure);
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return Result;
        }
        public List<DiseasesView> GetAllDiseasesByPickName(string PickName, long Hospitalid)
        {
            List<DiseasesView> lstDiseases = new List<DiseasesView>();
            try
            {
                string spName = "GetDiseasesByPickName";
                var param = new DynamicParameters();
                param.Add("@PickLsitName", PickName);
                param.Add("@HospitalID", Hospitalid);
                lstDiseases = SqlMapper.Query<DiseasesView>(_dBConnection.Connection(), spName, param, commandType: CommandType.StoredProcedure).AsList<DiseasesView>();
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return lstDiseases;
        }
        public List<DiseasesPicLstHeader> GetDiseasesPickListHeaderSearch(string Search, long Hospitalid)
        {
            List<DiseasesPicLstHeader> lstResult = new List<DiseasesPicLstHeader>();
            try
            {
                string spName = "GetDiseasesPickBySearch";
                var param = new DynamicParameters();
                param.Add("@SearchTerm", Search);
                param.Add("@HospitalID", Hospitalid);
                lstResult = SqlMapper.Query<DiseasesPicLstHeader>(_dBConnection.Connection(), spName, param, commandType: CommandType.StoredProcedure).AsList<DiseasesPicLstHeader>();
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return lstResult;
        }
        public int CreateNewMedicine(MedicineMaster medicine)
        {
            int Result = 0;
            try
            {
                string spName = "CreateNewMedicine";
                var param = new DynamicParameters();
                param.Add("@Medicine", medicine.Medicine);
                param.Add("@CreatedUser", medicine.CreatedUser);
                param.Add("@CreateDatetime", medicine.CreateDatetime);
                param.Add("@ModifieDatetime", medicine.ModifieDatetime);
                param.Add("@ModifiedUser", medicine.ModifiedUser);
                object retValue = SqlMapper.ExecuteScalar(_dBConnection.Connection(), spName, param, commandType: CommandType.StoredProcedure);
                if (retValue != null)
                {
                    Result = Convert.ToInt32(retValue);
                    medicine.SeqID = Result;
                }
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return Result;
        }
        public List<MedicineMaster> GetMedicineSearch(string Search)
        {
            List<MedicineMaster> lstResult = new List<MedicineMaster>();
            try
            {
                string spName = "GetMedicineBySearch";
                var param = new DynamicParameters();
                param.Add("@SearchTerm", Search);
                lstResult = SqlMapper.Query<MedicineMaster>(_dBConnection.Connection(), spName, param, commandType: CommandType.StoredProcedure).AsList<MedicineMaster>();
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return lstResult;
        }
        public int CreateNewPatHabitHeader(PatHealthHabitHeader patHealthHabit)
        {
            int Result = 0;
            try
            {
                string spName = "CreateNewPatHabitHeader";
                var param = new DynamicParameters();
                param.Add("@HistorySeqID", patHealthHabit.HistorySeqID);
                param.Add("@PatientId", patHealthHabit.PatientId);
                param.Add("@VisitId", patHealthHabit.VisitId);
                param.Add("@CreateDatetime", patHealthHabit.CreateDatetime);
                param.Add("@ModifieDatetime", patHealthHabit.ModifieDatetime);
                param.Add("@ModifiedUser", patHealthHabit.ModifiedUser);
                object retValue = SqlMapper.ExecuteScalar(_dBConnection.Connection(), spName, param, commandType: CommandType.StoredProcedure);
                if (retValue != null)
                {
                    Result = Convert.ToInt32(retValue);
                }
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return Result;
        }
        public int CreateNewPatHabitDetails(PatHabitDetails patHabitDetails)
        {
            int Result = 0;
            try
            {
                string spName = "CreateNewPatHabitDetails";
                var param = new DynamicParameters();
                param.Add("@PatHabitHdrSeqID", patHabitDetails.PatHabitHdrSeqID);
                param.Add("@HabitName", patHabitDetails.HabitName);
                param.Add("@HabitSeqID", patHabitDetails.HabitSeqID);
                param.Add("@Comments", patHabitDetails.Comments);
                Result = SqlMapper.Execute(_dBConnection.Connection(), spName, param, commandType: CommandType.StoredProcedure);
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return Result;
        }
        public int DeletePatHbitByID(long HistoryID)
        {
            int Result = 0;
            try
            {
                string spName = "DeletePatHbitByID";
                var param = new DynamicParameters();
                param.Add("@PatHabitHdrSeqID", HistoryID);
                Result = SqlMapper.Execute(_dBConnection.Connection(), spName, param, commandType: CommandType.StoredProcedure);
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return Result;
        }
        public long GetPatHabitHeaderByID(long HeaderID)
        {
            long Result = 0;
            try
            {
                string spName = "GetPatHabitHeaderByID";
                var param = new DynamicParameters();
                param.Add("@HistorySeqID", HeaderID);
                object retValue = SqlMapper.ExecuteScalar(_dBConnection.Connection(), spName, param, commandType: CommandType.StoredProcedure);
                if (retValue != null)
                {
                    Result = Convert.ToInt32(retValue);
                }
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return Result;
        }
        public List<PatHabitView> GetPatinetHabitsByID(long HistoryID)
        {
            List<PatHabitView> lstResult = new List<PatHabitView>();
            try
            {
                string spName = "GetPatinetHabitsByID";
                var param = new DynamicParameters();
                param.Add("@HistoryID", HistoryID);
                lstResult = SqlMapper.Query<PatHabitView>(_dBConnection.Connection(), spName, param, commandType: CommandType.StoredProcedure).AsList<PatHabitView>();
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return lstResult;
        }
        public int CreatePatientAllergy(PatientAllergies allergies)
        {
            int Result = 0;
            try
            {
                string spName = "CreatePatientAllergy";
                var param = new DynamicParameters();
                param.Add("@PatientID", allergies.PatientID);
                param.Add("@VisitID", allergies.VisitID);
                param.Add("@HistoryID", allergies.HistoryID);
                param.Add("@Allergy", allergies.Allergy);
                param.Add("@CreateUser", allergies.CreateUser);
                Result = SqlMapper.Execute(_dBConnection.Connection(), spName, param, commandType: CommandType.StoredProcedure);
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return Result;
        }
        public int DeleteAllergiesByID(long HistoryID)
        {
            int Result = 0;
            try
            {
                string spName = "DeleteAllergiesByID";
                var param = new DynamicParameters();
                param.Add("@HistoryID", HistoryID);
                Result = SqlMapper.Execute(_dBConnection.Connection(), spName, param, commandType: CommandType.StoredProcedure);
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return Result;
        }
        public List<string> GetPatinetAllergiesByHistoryID(long HistoryID)
        {
            List<string> lstResult = new List<string>();
            try
            {
                string spName = "GetPatinetAllergiesByHistoryID";
                var param = new DynamicParameters();
                param.Add("@HistoryID", HistoryID);
                lstResult = SqlMapper.Query<string>(_dBConnection.Connection(), spName, param, commandType: CommandType.StoredProcedure).AsList<string>();
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return lstResult;
        }
        public List<string> GetPatinetAllergiesByPatient(string PatientId)
        {
            List<string> lstResult = new List<string>();
            try
            {
                string spName = "GetPatinetAllergiesByPatient";
                var param = new DynamicParameters();
                param.Add("@PatientID", PatientId);
                lstResult = SqlMapper.Query<string>(_dBConnection.Connection(), spName, param, commandType: CommandType.StoredProcedure).AsList<string>();
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return lstResult;
        }
        public int CreateNewPatMedicalHistory(PatientMedicalHistory patientMedical)
        {
            int Result = 0;
            try
            {
                string spName = "CreateNewPatMedicalHistory";
                var param = new DynamicParameters();
                param.Add("@PatinetID", patientMedical.PatinetID);
                param.Add("@VisitID", patientMedical.VisitID);
                param.Add("@HistoryID", patientMedical.HistoryID);
                param.Add("@MedicalHistory", patientMedical.MedicalHistory);
                param.Add("@Duration", patientMedical.Duration);
                param.Add("@Remark", patientMedical.Remark);
                param.Add("@CreateUser", patientMedical.CreateUser);
                Result = SqlMapper.Execute(_dBConnection.Connection(), spName, param, commandType: CommandType.StoredProcedure);
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return Result;
        }
        public int DeletePatMedicalHistoryByID(long HistoryID)
        {
            int Result = 0;
            try
            {
                string spName = "DeletePatMedicalHistoryByID";
                var param = new DynamicParameters();
                param.Add("@HistoryID", HistoryID);
                Result = SqlMapper.Execute(_dBConnection.Connection(), spName, param, commandType: CommandType.StoredProcedure);
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return Result;
        }

        public List<PatMedicalHistoryView> GetPatMedicalHistoryByID(long HistoryID)
        {
            List<PatMedicalHistoryView> lstResult = new List<PatMedicalHistoryView>();
            try
            {
                string spName = "GetPatMedicalHistoryByID";
                var param = new DynamicParameters();
                param.Add("@HistoryID", HistoryID);
                lstResult = SqlMapper.Query<PatMedicalHistoryView>(_dBConnection.Connection(), spName, param, commandType: CommandType.StoredProcedure).AsList<PatMedicalHistoryView>();
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return lstResult;
        }
        public int CreateNewPatMedicine(PatCurrentMedicine patCurrent)
        {
            int Result = 0;
            try
            {
                string spName = "CreateNewPatMedicine";
                var param = new DynamicParameters();
                param.Add("@PatientID", patCurrent.PatientID);
                param.Add("@VisitID", patCurrent.VisitID);
                param.Add("@HistoryID", patCurrent.HistoryID);
                param.Add("@Medicine", patCurrent.Medicine);
                param.Add("@Duration", patCurrent.Duration);
                param.Add("@Remark", patCurrent.Remark);
                param.Add("@CreateUser", patCurrent.CreateUser);
                Result = SqlMapper.Execute(_dBConnection.Connection(), spName, param, commandType: CommandType.StoredProcedure);
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return Result;
        }
        public int DeletePatMedicine(long HistoryID)
        {
            int Result = 0;
            try
            {
                string spName = "DeletePatMedicine";
                var param = new DynamicParameters();
                param.Add("@HistoryID", HistoryID);
                Result = SqlMapper.Execute(_dBConnection.Connection(), spName, param, commandType: CommandType.StoredProcedure);
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return Result;
        }
        public List<PatientMedicineView> GetPatCurrentMedicineById(long HistoryID)
        {
            List<PatientMedicineView> lstResult = new List<PatientMedicineView>();
            try
            {
                string spName = "GetPatCurrentMedicineById";
                var param = new DynamicParameters();
                param.Add("@HistoryID", HistoryID);
                lstResult = SqlMapper.Query<PatientMedicineView>(_dBConnection.Connection(), spName, param, commandType: CommandType.StoredProcedure).AsList<PatientMedicineView>();
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return lstResult;
        }
        public List<DrugMasterInfo> GetPhmacyFreeTextDrug(string FreeText, long HospitalID)
        {
            List<DrugMasterInfo> lstResult = new List<DrugMasterInfo>();
            try
            {
                string spName = "GetPrescriptionDrugFromDrugMaster";
                var param = new DynamicParameters();
                param.Add("@PH_ITEM_DRUGNAME_BRAND", FreeText);
                param.Add("@HospitalId", HospitalID);
                lstResult = SqlMapper.Query<DrugMasterInfo>(_iPHDBConnection.Connection(), spName, param, commandType: CommandType.StoredProcedure).AsList<DrugMasterInfo>();
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return lstResult;
        }
        public long IsExistsDrugPicHdr(string PickListName, long HospitalID)
        {
            long Result = 0;
            try
            {
                string SpName = "IsExistsDrugPicHdr";
                var param = new DynamicParameters();
                param.Add("@PickListName", PickListName);
                param.Add("@HospitalID", HospitalID);
                object retValue = SqlMapper.ExecuteScalar<object>(_dBConnection.Connection(), SpName, param, commandType: CommandType.StoredProcedure);
                if (retValue != null)
                {
                    Result = Convert.ToInt64(retValue);
                }
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return Result;
        }

        public List<DrugStockDetails> GetDrugStockbyCodeFromDrugMaster(string PH_ITEM_DRUGCODE,long HospitalId)
        {
            List<DrugStockDetails> lstResult = new List<DrugStockDetails>();
            try
            {
                string spName = "GetDrugStockbyCodeFromDrugMaster";
                var param = new DynamicParameters();
                param.Add("@PH_ITEM_DRUGCODE", PH_ITEM_DRUGCODE);
                param.Add("@HospitalId", HospitalId);
                lstResult = SqlMapper.Query<DrugStockDetails>(_iPHDBConnection.Connection(), spName, param, commandType: CommandType.StoredProcedure).AsList<DrugStockDetails>();
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return lstResult;
        }
        public int CreateNewDrugListHeader(DrugPickListHeader pickListHeader)
        {
            int Result = 0;
            try
            {
                string spName = "NewDrugPickLstHeader";
                var param = new DynamicParameters();
                param.Add("@PickListName", pickListHeader.PickListName);
                param.Add("@CreateUser", pickListHeader.CreateUser);
                param.Add("@CreateDate", pickListHeader.CreateDate);
                param.Add("@ModifieDate", pickListHeader.ModifieDate);
                param.Add("@ModifiedUser", pickListHeader.ModifiedUser);
                param.Add("@HospitalID", pickListHeader.HospitalID);
                object retValue = SqlMapper.ExecuteScalar(_dBConnection.Connection(), spName, param, commandType: CommandType.StoredProcedure);
                if (retValue != null)
                {
                    Result = Convert.ToInt32(retValue);
                }
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return Result;
        }
        public int CreateNewDrugPickLstDetails(DrugPickListDetails drugPickList)
        {
            int Result = 0;
            try
            {
                string spName = "NewDrugPickLstDetails";
                var param = new DynamicParameters();
                param.Add("@DrugHdSeqID", drugPickList.DrugHdSeqID);
                param.Add("@DrugCode", drugPickList.DrugCode);
                param.Add("@DrugName", drugPickList.DrugName);
                param.Add("@DrugCat", drugPickList.DrugCat);
                param.Add("@DrugStock", drugPickList.DrugStock);
                param.Add("@UnitForm", drugPickList.UnitForm);
                param.Add("@Frequency", drugPickList.Frequency);
                param.Add("@Frequency1", drugPickList.Frequency1);
                param.Add("@Frequency2", drugPickList.Frequency2);
                param.Add("@Frequency3", drugPickList.Frequency3);
                param.Add("@Timing", drugPickList.Timing);
                param.Add("@Duration", drugPickList.Duration);
                param.Add("@Remarks", drugPickList.Remarks);
                param.Add("@EVitalRxMedicineID", drugPickList.EVitalRxMedicineID);
                Result = SqlMapper.Execute(_dBConnection.Connection(), spName, param, commandType: CommandType.StoredProcedure);
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return Result;
        }
        public List<DrugPickListHeader> GetDrugPicklistFreeText(string FreeText, long HospitalID)
        {
            List<DrugPickListHeader> lstResult = new List<DrugPickListHeader>();
            try
            {
                string spName = "GetDrugPickListBySearch";
                var param = new DynamicParameters();
                param.Add("@SearchTerm", FreeText);
                param.Add("@HospitalID", HospitalID);
                lstResult = SqlMapper.Query<DrugPickListHeader>(_dBConnection.Connection(), spName, param, commandType: CommandType.StoredProcedure).AsList<DrugPickListHeader>();
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return lstResult;
        }
        public int DeleteDrugPickListById(long DrugPicklstID)
        {
            int Result = 0;
            try
            {
                string spName = "DeleteDrugPickListById";
                var param = new DynamicParameters();
                param.Add("@DrugPickListID", DrugPicklstID);
                Result = SqlMapper.Execute(_dBConnection.Connection(), spName, param, commandType: CommandType.StoredProcedure);
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return Result;
        }
        public List<DrugPickListView> GetDrugPickLstByName(string PickLstName, long HospitalID)
        {
            List<DrugPickListView> lstResult = new List<DrugPickListView>();
            try
            {
                string spName = "GetDrugByPickListName";
                var param = new DynamicParameters();
                param.Add("@PickListName", PickLstName);
                param.Add("@HospitalID", HospitalID);
                lstResult = SqlMapper.Query<DrugPickListView>(_dBConnection.Connection(), spName, param, commandType: CommandType.StoredProcedure).AsList<DrugPickListView>();
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return lstResult;
        }
        public int CreateNewPatientTreatmentHeader(PatientTreatmentHeader treatmentHeader)
        {
            int Result = 0;
            try
            {
                string spName = "CreateNewPatientTreatmentHeader";
                var param = new DynamicParameters();
                param.Add("@PatientID", treatmentHeader.PatientID);
                param.Add("@VisitID", treatmentHeader.VisitID);
                param.Add("@Notes", treatmentHeader.Notes);
                param.Add("@Diet", treatmentHeader.Diet);
                param.Add("@GeneralRecommendation", treatmentHeader.GeneralRecommendation);
                param.Add("@ProcedureName", treatmentHeader.ProcedureName);
                param.Add("@ProcedureDate", treatmentHeader.ProcedureDate);
                param.Add("@PrecedureNotes", treatmentHeader.PrecedureNotes);
                param.Add("@Instruction", treatmentHeader.Instruction);
                param.Add("@InstructionNotes", treatmentHeader.InstructionNotes);
                param.Add("@CreateUser", treatmentHeader.CreateUser);
                param.Add("@CreateDate", treatmentHeader.CreateDate);
                param.Add("@ModifieDate", treatmentHeader.ModifieDate);
                param.Add("@ModifieUser", treatmentHeader.ModifieUser);
                param.Add("@IsActive", treatmentHeader.IsActive);
                param.Add("@HospitalID", treatmentHeader.HospitalID);
                object retValue = SqlMapper.ExecuteScalar(_dBConnection.Connection(), spName, param, commandType: CommandType.StoredProcedure);
                if (retValue != null)
                {
                    Result = Convert.ToInt32(retValue);
                }
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return Result;
        }
        public int CreateNewPatDrugDtl(PatientDrugDetails drugDetails)
        {
            int Result = 0;
            try
            {
                string spName = "CreateNewPatDrugDtl";
                var param = new DynamicParameters();
                param.Add("@PatDrugHdtID", drugDetails.PatDrugHdtID);
                param.Add("@DrugCode", drugDetails.DrugCode);
                param.Add("@DrugName", drugDetails.DrugName);
                param.Add("@DrugCat", drugDetails.DrugCat);
                param.Add("@DrugStock", drugDetails.DrugStock);
                param.Add("@DrugStock", drugDetails.DrugStock);
                param.Add("@Frequency", drugDetails.Frequency);
                param.Add("@Frequency1", drugDetails.Frequency1);
                param.Add("@Frequency2", drugDetails.Frequency2);
                param.Add("@Frequency3", drugDetails.Frequency3);
                param.Add("@Timing", drugDetails.Timing);
                param.Add("@Duration", drugDetails.Duration);
                param.Add("@Remarks", drugDetails.Remarks);
                param.Add("@UnitForm", drugDetails.UnitForm);
                param.Add("@EVitalRxMedicineID", drugDetails.EVitalRxMedicineID);
                Result = SqlMapper.Execute(_dBConnection.Connection(), spName, param, commandType: CommandType.StoredProcedure);
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return Result;
        }
        public int DeletePatDrugDtlByID(long PatDrugHdtID)
        {
            int Result = 0;
            try
            {
                string spName = "DeletePatDrugDtlByID";
                var param = new DynamicParameters();
                param.Add("@DrugPickListID", PatDrugHdtID);
                Result = SqlMapper.Execute(_dBConnection.Connection(), spName, param, commandType: CommandType.StoredProcedure);
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return Result;
        }
        public int CreateNewProcedure(ProcedureMaster procedure)
        {
            int Result = 0;
            try
            {
                string spName = "CreateNewProcedure";
                var param = new DynamicParameters();
                param.Add("@ProcedureName", procedure.ProcedureName);
                param.Add("@CreateUser", procedure.CreateUser);
                object retValue = SqlMapper.ExecuteScalar(_dBConnection.Connection(), spName, param, commandType: CommandType.StoredProcedure);
                if (retValue != null)
                {
                    Result = Convert.ToInt32(retValue);
                }
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return Result;
        }
        public List<ProcedureMaster> GetProcedureBySearch(string FreeText)
        {
            List<ProcedureMaster> lstResult = new List<ProcedureMaster>();
            try
            {
                string spName = "GetProcedureBySearch";
                var param = new DynamicParameters();
                param.Add("@SearchTerm", FreeText);
                lstResult = SqlMapper.Query<ProcedureMaster>(_dBConnection.Connection(), spName, param, commandType: CommandType.StoredProcedure).AsList<ProcedureMaster>();
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return lstResult;
        }
        public int CreateNewInstruction(InstructionMaster instruction)
        {
            int Result = 0;
            try
            {
                string spName = "CreateNewInstruction";
                var param = new DynamicParameters();
                param.Add("@Instruction", instruction.Instruction);
                param.Add("@CreateUser", instruction.CreateUser);
                object retValue = SqlMapper.ExecuteScalar(_dBConnection.Connection(), spName, param, commandType: CommandType.StoredProcedure);
                if (retValue != null)
                {
                    Result = Convert.ToInt32(retValue);
                }
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return Result;
        }
        public List<string> GetInstructionBySearch(string FreeText)
        {
            List<string> lstResult = new List<string>();
            try
            {
                string spName = "GetInstructionBySearch";
                var param = new DynamicParameters();
                param.Add("@SearchTerm", FreeText);
                lstResult = SqlMapper.Query<string>(_dBConnection.Connection(), spName, param, commandType: CommandType.StoredProcedure).AsList<string>();
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return lstResult;
        }
        public List<CheckApproval> IsCheckApprovePatTreatment(string PatientID, string VisitID, string StartDatetime)
        //public int IsCheckApprovePatTreatment(string PatientID, string VisitID, string StartDatetime)
        {
            List<CheckApproval> Result = new List<CheckApproval>();
            try
            {
                string spName = "IsCheckApprovePatTreatment";
                var param = new DynamicParameters();
                param.Add("@PatientID", PatientID);
                param.Add("@VisitID", VisitID);
                param.Add("@StartDatetime", StartDatetime);
                Result = SqlMapper.Query<CheckApproval>(_dBConnection.Connection(), spName, param, commandType: CommandType.StoredProcedure).AsList<CheckApproval>();
                //object retValue = SqlMapper.ExecuteScalar(_dBConnection.Connection(), spName, param, commandType: CommandType.StoredProcedure);
                //if (retValue != null)
                //{
                //    //Result = Convert.ToInt32(retValue);
                //    Result = retValue;
                //}
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return Result;
        }
        public int UpdatePatientTreatmentHeader(PatientTreatmentHeader treatmentHeader)
        {
            int Result = 0;
            try
            {
                string spName = "UpdatePatientTreatment";
                var param = new DynamicParameters();
                param.Add("@SeqID", treatmentHeader.SeqID);
                param.Add("@Notes", treatmentHeader.Notes);
                param.Add("@Diet", treatmentHeader.Diet);
                param.Add("@GeneralRecommendation", treatmentHeader.GeneralRecommendation);
                param.Add("@ProcedureName", treatmentHeader.ProcedureName);
                param.Add("@ProcedureDate", treatmentHeader.ProcedureDate);
                param.Add("@PrecedureNotes", treatmentHeader.PrecedureNotes);
                param.Add("@Instruction", treatmentHeader.Instruction);
                param.Add("@InstructionNotes", treatmentHeader.InstructionNotes);
                param.Add("@ModifieDate", treatmentHeader.ModifieDate);
                param.Add("@ModifieUser", treatmentHeader.ModifieUser);
                param.Add("@IsActive", treatmentHeader.IsActive);
                Result = SqlMapper.Execute(_dBConnection.Connection(), spName, param, commandType: CommandType.StoredProcedure);
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return Result;
        }
        public int DeletePatDrugDetailsByID(long PatDrugHdtID)
        {
            int Result = 0;
            try
            {
                string spName = "DeletePatDrugDetailsByID";
                var param = new DynamicParameters();
                param.Add("@PatDrugHdtID", PatDrugHdtID);
                Result = SqlMapper.Execute(_dBConnection.Connection(), spName, param, commandType: CommandType.StoredProcedure);
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return Result;
        }
        public List<PatTreatmentView> GetLastPatientTreatmentHeader(string PatientId)
        {
            List<PatTreatmentView> lstResult = new List<PatTreatmentView>();
            try
            {
                string spName = "GetLastPatientTreatmentHeader";
                var param = new DynamicParameters();
                param.Add("@PatientID", PatientId);
                lstResult = SqlMapper.Query<PatTreatmentView>(_dBConnection.Connection(), spName, param, commandType: CommandType.StoredProcedure).AsList<PatTreatmentView>();
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return lstResult;
        }
        public List<DrugPickListView> GetPatDrugDetailsByID(long HeaderSeqId)
         {
            List<DrugPickListView> lstResult = new List<DrugPickListView>();
            try
            {
                string spName = "GetPatDrugDetailsByID";
                var param = new DynamicParameters();
                param.Add("@PatDrugHdtID", HeaderSeqId);
                lstResult = SqlMapper.Query<DrugPickListView>(_dBConnection.Connection(), spName, param, commandType: CommandType.StoredProcedure).AsList<DrugPickListView>();
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return lstResult;
        }
        public List<PatTreatmentView> GetAllTreatmentByPatientID(string PatientId, long HospitalID)
        {
            List<PatTreatmentView> lstResult = new List<PatTreatmentView>();
            try
            {
                string spName = "GetAllTreatmentByPatientID";
                var param = new DynamicParameters();
                param.Add("@PatientID", PatientId);
                param.Add("@HospitalID", HospitalID);
                lstResult = SqlMapper.Query<PatTreatmentView>(_dBConnection.Connection(), spName, param, commandType: CommandType.StoredProcedure).AsList<PatTreatmentView>();
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return lstResult;
        }
        public int CreateNewExamintion(ExaminationMaster examination)
        {
            int Result = 0;
            try
            {
                string spName = "CreateNewExamintion";
                var param = new DynamicParameters();
                param.Add("@ExaminationName", examination.ExaminationName);
                param.Add("@Option1", examination.Option1);
                param.Add("@Option2", examination.Option2);
                param.Add("@Option3", examination.Option3);
                param.Add("@Option4", examination.Option4);
                param.Add("@Option5", examination.Option5);
                param.Add("@Option6", examination.Option6);
                param.Add("@Option7", examination.Option7);
                param.Add("@Option8", examination.Option8);
                param.Add("@Option9", examination.Option9);
                param.Add("@Option10", examination.Option10);
                param.Add("@Option11", examination.Option11);
                param.Add("@Option12", examination.Option12);
                param.Add("@CreateUser", examination.CreateUser);
                param.Add("@CreateDatetime", examination.CreateDatetime);
                param.Add("@ModifieDatetime", examination.ModifieDatetime);
                param.Add("@ModifiedUser", examination.ModifiedUser);
                param.Add("@HospitalID", examination.HospitalID);
                object retValue = SqlMapper.ExecuteScalar(_dBConnection.Connection(), spName, param, commandType: CommandType.StoredProcedure);
                if (retValue != null)
                {
                    Result = Convert.ToInt32(retValue);
                }
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return Result;
        }
        public List<ExaminationMaster> GetExamintionBySearch(string FreeText, long Hospitalid)
        {
            List<ExaminationMaster> lstResult = new List<ExaminationMaster>();
            try
            {
                string spName = "GetExamintionBySearch";
                var param = new DynamicParameters();
                param.Add("@SearchTerm", FreeText);
                param.Add("@HospitalID", Hospitalid);
                lstResult = SqlMapper.Query<ExaminationMaster>(_dBConnection.Connection(), spName, param, commandType: CommandType.StoredProcedure).AsList<ExaminationMaster>();
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return lstResult;
        }
        public int UpdateExamintionByName(ExaminationMaster examination)
        {
            int Result = 0;
            try
            {
                string spName = "UpdateExamintionByName";
                var param = new DynamicParameters();
                param.Add("@ExaminationName", examination.ExaminationName);
                param.Add("@Option1", examination.Option1);
                param.Add("@Option2", examination.Option2);
                param.Add("@Option3", examination.Option3);
                param.Add("@Option4", examination.Option4);
                param.Add("@Option5", examination.Option5);
                param.Add("@Option6", examination.Option6);
                param.Add("@Option7", examination.Option7);
                param.Add("@Option8", examination.Option8);
                param.Add("@Option9", examination.Option9);
                param.Add("@Option10", examination.Option10);
                param.Add("@Option11", examination.Option11);
                param.Add("@Option12", examination.Option12);
                param.Add("@ModifieDatetime", examination.ModifieDatetime);
                param.Add("@ModifiedUser", examination.ModifiedUser);
                param.Add("@HospitalID", examination.HospitalID);
                Result = SqlMapper.Execute(_dBConnection.Connection(), spName, param, commandType: CommandType.StoredProcedure);
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return Result;
        }
        public int UpdatePicklistExamintionByName(ExaminationMaster examination)
        {
            int Result = 0;
            try
            {
                string spName = "UpdatePicklistExamintionByName";
                var param = new DynamicParameters();
                param.Add("@ExaminationName", examination.ExaminationName);
                param.Add("@Option1", examination.Option1);
                param.Add("@Option2", examination.Option2);
                param.Add("@Option3", examination.Option3);
                param.Add("@Option4", examination.Option4);
                param.Add("@Option5", examination.Option5);
                param.Add("@Option6", examination.Option6);
                param.Add("@Option7", examination.Option7);
                param.Add("@Option8", examination.Option8);
                param.Add("@Option9", examination.Option9);
                param.Add("@Option10", examination.Option10);
                param.Add("@Option11", examination.Option11);
                param.Add("@Option12", examination.Option12);
                Result = SqlMapper.Execute(_dBConnection.Connection(), spName, param, commandType: CommandType.StoredProcedure);
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return Result;
        }
        public List<ExaminationView> GetExamintionByName(string Examintion, long Hospitalid)
        {
            List<ExaminationView> lstResult = new List<ExaminationView>();
            try
            {
                string spName = "GetExamintionByName";
                var param = new DynamicParameters();
                param.Add("@Examintion", Examintion);
                param.Add("@HospitalID", Hospitalid);
                lstResult = SqlMapper.Query<ExaminationView>(_dBConnection.Connection(), spName, param,
                    commandType: CommandType.StoredProcedure).AsList<ExaminationView>();
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return lstResult;
        }
        public long IsExistsExmainationPicHdr(string PickListName, long HospitalID)
        {
            long Result = 0;
            try
            {
                string SpName = "IsExistsExmainationPicHdr";
                var param = new DynamicParameters();
                param.Add("@PickListName", PickListName);
                param.Add("@HospitalID", HospitalID);
                object retValue = SqlMapper.ExecuteScalar<object>(_dBConnection.Connection(), SpName, param, commandType: CommandType.StoredProcedure);
                if (retValue != null)
                {
                    Result = Convert.ToInt64(retValue);
                }
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return Result;
        }
        public int CreateNewExamnitionPickLstHeader(ExaminationPickLstHeader pickLstHeader)
        {
            int Result = 0;
            try
            {
                string spName = "CreateNewExamnitionPickLstHeader";
                var param = new DynamicParameters();
                param.Add("@PickListName", pickLstHeader.PickListName);
                param.Add("@CreateUser", pickLstHeader.CreateUser);
                param.Add("@CreateDatetime", pickLstHeader.CreateDatetime);
                param.Add("@ModifieDatetime", pickLstHeader.ModifieDatetime);
                param.Add("@ModifieUser", pickLstHeader.ModifieUser);
                param.Add("@HospitalID", pickLstHeader.HospitalID);
                object retValue = SqlMapper.ExecuteScalar(_dBConnection.Connection(), spName, param, commandType: CommandType.StoredProcedure);
                if (retValue != null)
                {
                    Result = Convert.ToInt32(retValue);
                }
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return Result;
        }
        public int CreateNewExamintionPickLstDtl(ExamintionPickLstDtl examintionPickLst)
        {
            int Result = 0;
            try
            {
                string spName = "CreateNewExamintionPickLstDtl";
                var param = new DynamicParameters();
                param.Add("@PickHtdSeqID", examintionPickLst.PickHtdSeqID);
                param.Add("@ExaminationName", examintionPickLst.ExaminationName);
                param.Add("@Option1", examintionPickLst.Option1);
                param.Add("@Option2", examintionPickLst.Option2);
                param.Add("@Option3", examintionPickLst.Option3);
                param.Add("@Option4", examintionPickLst.Option4);
                param.Add("@Option5", examintionPickLst.Option5);
                param.Add("@Option6", examintionPickLst.Option6);
                param.Add("@Option7", examintionPickLst.Option7);
                param.Add("@Option8", examintionPickLst.Option8);
                param.Add("@Option9", examintionPickLst.Option9);
                param.Add("@Option10", examintionPickLst.Option10);
                param.Add("@Option11", examintionPickLst.Option11);
                param.Add("@Option12", examintionPickLst.Option12);
                Result = SqlMapper.Execute(_dBConnection.Connection(), spName, param, commandType: CommandType.StoredProcedure);
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return Result;
        }
        public int DeleteExamintionPickLstDtl(long PickHtdSeqID)
        {
            int Result = 0;
            try
            {
                string spName = "DeleteExamintionPickLstDtl";
                var param = new DynamicParameters();
                param.Add("@PickHtdSeqID", PickHtdSeqID);
                Result = SqlMapper.Execute(_dBConnection.Connection(), spName, param, commandType: CommandType.StoredProcedure);
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return Result;
        }
        public List<ExaminationPickLstHeader> GetExamintionPickNameBySearch(string FreeText, long Hospitalid)
        {
            List<ExaminationPickLstHeader> lstResult = new List<ExaminationPickLstHeader>();
            try
            {
                string spName = "GetExamintionPickNameBySearch";
                var param = new DynamicParameters();
                param.Add("@SearchTerm", FreeText);
                param.Add("@HospitalID", Hospitalid);
                lstResult = SqlMapper.Query<ExaminationPickLstHeader>(_dBConnection.Connection(), spName, param, commandType: CommandType.StoredProcedure).AsList<ExaminationPickLstHeader>();
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return lstResult;
        }
        public List<ExaminationView> GetPickLstByPickName(string PickLstName, long Hospitalid)
        {
            List<ExaminationView> lstResult = new List<ExaminationView>();
            try
            {
                string spName = "GetPickLstByPickName";
                var param = new DynamicParameters();
                param.Add("@PickListName", PickLstName);
                param.Add("@HospitalID", Hospitalid);
                lstResult = SqlMapper.Query<ExaminationView>(_dBConnection.Connection(), spName, param,
                    commandType: CommandType.StoredProcedure).AsList<ExaminationView>();
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return lstResult;
        }
        public int CreateNewPatientExamintionHrd(PatientExaminationHeader patientExamination)
        {
            int Result = 0;
            try
            {
                string spName = "CreateNewPatientExamintionHrd";
                var param = new DynamicParameters();
                param.Add("@PatientID", patientExamination.PatientID);
                param.Add("@VisitID", patientExamination.VisitID);
                param.Add("@Comments", patientExamination.Comments);
                param.Add("@SpecifiComments", patientExamination.SpecifiComments);
                param.Add("@CreateUser", patientExamination.CreateUser);
                param.Add("@CreateDatetime", patientExamination.CreateDatetime);
                param.Add("@ModifieDatetime", patientExamination.ModifieDatetime);
                param.Add("@ModifiedUser", patientExamination.ModifiedUser);
                param.Add("@IsActive", patientExamination.IsActive);
                param.Add("@HospitalID", patientExamination.HospitalID);
                object retValue = SqlMapper.ExecuteScalar(_dBConnection.Connection(), spName, param, commandType: CommandType.StoredProcedure);
                if (retValue != null)
                {
                    Result = Convert.ToInt32(retValue);
                }
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return Result;
        }
        public int CreateNewPatExaminationDtl(PatientExamintionDetails examintionDetails)
        {
            int Result = 0;
            try
            {
                string spName = "CreateNewPatExaminationDtl";
                var param = new DynamicParameters();
                param.Add("@PatExamSeqID", examintionDetails.PatExamSeqID);
                param.Add("@ExamintionName", examintionDetails.ExamintionName);
                param.Add("@Option1", examintionDetails.Option1);
                param.Add("@Option2", examintionDetails.Option2);
                param.Add("@Option3", examintionDetails.Option3);
                param.Add("@Option4", examintionDetails.Option4);
                param.Add("@Option5", examintionDetails.Option5);
                param.Add("@Option6", examintionDetails.Option6);
                param.Add("@Option7", examintionDetails.Option7);
                param.Add("@Option8", examintionDetails.Option8);
                param.Add("@Option9", examintionDetails.Option9);
                param.Add("@Option10", examintionDetails.Option10);
                param.Add("@Option11", examintionDetails.Option11);
                param.Add("@Option12", examintionDetails.Option12);
                param.Add("@OptChk1", examintionDetails.OptChk1);
                param.Add("@OptChk2", examintionDetails.OptChk2);
                param.Add("@OptChk3", examintionDetails.OptChk3);
                param.Add("@OptChk4", examintionDetails.OptChk4);
                param.Add("@OptChk5", examintionDetails.OptChk5);
                param.Add("@OptChk6", examintionDetails.OptChk6);
                param.Add("@OptChk7", examintionDetails.OptChk7);
                param.Add("@OptChk8", examintionDetails.OptChk8);
                param.Add("@OptChk9", examintionDetails.OptChk9);
                param.Add("@OptChk10", examintionDetails.OptChk10);
                param.Add("@OptChk11", examintionDetails.OptChk11);
                param.Add("@OptChk12", examintionDetails.OptChk12);
                param.Add("@Notes", examintionDetails.Notes);

                Result = SqlMapper.Execute(_dBConnection.Connection(), spName, param, commandType: CommandType.StoredProcedure);
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return Result;
        }
        public int DeletePatExamintionDetails(long PatExamSeqID)
        {
            int Result = 0;
            try
            {
                string spName = "DeletePatExamintionDetails";
                var param = new DynamicParameters();
                param.Add("@PatExamSeqID", PatExamSeqID);
                Result = SqlMapper.Execute(_dBConnection.Connection(), spName, param, commandType: CommandType.StoredProcedure);
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return Result;
        }
        public int IsCheckApprovePatExamintion(string PatientID, string VisitID, string CurrentDatetime)
        {
            int Result = 0;
            try
            {
                string spName = "IsCheckApprovePatExamintion";
                var param = new DynamicParameters();
                param.Add("@PatientID", PatientID);
                param.Add("@VisitID", VisitID);
                param.Add("@CurrentDatetime", CurrentDatetime);
                object retValue = SqlMapper.ExecuteScalar(_dBConnection.Connection(), spName, param, commandType: CommandType.StoredProcedure);
                if (retValue != null)
                {
                    Result = Convert.ToInt32(retValue);
                }
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return Result;
        }
        public int UpdatePatientExamintionHeader(PatientExaminationHeader examinationHeader)
        {
            int Result = 0;
            try
            {
                string spName = "UpdatePatientExamintionHeader";
                var param = new DynamicParameters();
                param.Add("@SeqID", examinationHeader.SeqID);
                param.Add("@Comments", examinationHeader.Comments);
                param.Add("@SpecifiComments", examinationHeader.SpecifiComments);
                param.Add("@ModifieDatetime", examinationHeader.ModifieDatetime);
                param.Add("@ModifiedUser", examinationHeader.ModifiedUser);
                param.Add("@IsActive", examinationHeader.IsActive);
                Result = SqlMapper.Execute(_dBConnection.Connection(), spName, param, commandType: CommandType.StoredProcedure);
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return Result;
        }
        public List<ExaminationView> GetLastPatinetExamintion(long SeqID)
        {
            List<ExaminationView> lstResult = new List<ExaminationView>();
            try
            {
                string spName = "GetLastPatinetExamintion";
                var param = new DynamicParameters();
                param.Add("@SeqID", SeqID);
                lstResult = SqlMapper.Query<ExaminationView>(_dBConnection.Connection(), spName, param, commandType: CommandType.StoredProcedure).AsList<ExaminationView>();
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return lstResult;
        }
        public List<PatientExamintionView> GetLastPatExamHdr(string PatientId)
        {
            List<PatientExamintionView> lstResult = new List<PatientExamintionView>();
            try
            {
                string spName = "GetLastPatExamHdr";
                var param = new DynamicParameters();
                param.Add("@PatientID", PatientId);
                lstResult = SqlMapper.Query<PatientExamintionView>(_dBConnection.Connection(), spName, param, commandType: CommandType.StoredProcedure).AsList<PatientExamintionView>();
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return lstResult;
        }
        public List<PatientExamintionView> GetLastPatExamHdrNotVerify(string Patientid, string VisitID)
        {
            List<PatientExamintionView> lstResult = new List<PatientExamintionView>();
            try
            {
                string spName = "GetLastPatExamHdrNotVerify";
                var param = new DynamicParameters();
                param.Add("@PatientID", Patientid);
                param.Add("@VisitID", VisitID);
                lstResult = SqlMapper.Query<PatientExamintionView>(_dBConnection.Connection(), spName, param, commandType: CommandType.StoredProcedure).AsList<PatientExamintionView>();
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return lstResult;
        }
        public List<PatientExamintionView> GetAllPatientExamination(string PatientID)
        {
            List<PatientExamintionView> lstResult = new List<PatientExamintionView>();
            try
            {
                string spName = "GetAllPatientExamination";
                var param = new DynamicParameters();
                param.Add("@PatientID", PatientID);
                lstResult = SqlMapper.Query<PatientExamintionView>(_dBConnection.Connection(), spName, param, commandType: CommandType.StoredProcedure).AsList<PatientExamintionView>();
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return lstResult;
        }
        public List<PatientTreatmentHeader> GetTreatmentByID(long SeqID)
        {
            List<PatientTreatmentHeader> lstResult = new List<PatientTreatmentHeader>();
            try
            {
                string spName = "GetTreatmentByID";
                var param = new DynamicParameters();
                param.Add("@SeqID", SeqID);
                lstResult = SqlMapper.Query<PatientTreatmentHeader>(_dBConnection.Connection(),
                    spName, param, commandType: CommandType.StoredProcedure).AsList<PatientTreatmentHeader>();
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return lstResult;
        }
        public int AddNewFrequecy(string Frequecy)
        {
            int Result = 0;
            try
            {
                string spName = "AddNewFrequecy";
                var param = new DynamicParameters();
                param.Add("@Frequency", Frequecy);
                object retValue = SqlMapper.ExecuteScalar(_dBConnection.Connection(), spName, param, commandType: CommandType.StoredProcedure);
                if (retValue != null)
                {
                    Result = Convert.ToInt32(retValue);
                }
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return Result;
        }
        public List<string> SelectFrequecyByText(string FreeText)
        {
            List<string> lstResult = new List<string>();
            try
            {
                string spName = "SelectFrequecyByText";
                var param = new DynamicParameters();
                param.Add("@Frequency", FreeText);
                lstResult = SqlMapper.Query<string>(_dBConnection.Connection(), spName, param, commandType: CommandType.StoredProcedure).AsList<string>();
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return lstResult;
        }
        public long IsLISUnitFormExists(string Unit, long HospitalId)
        {
            long Result = 0;
            try
            {
                string spName = "IsLISUnitFormExists";
                var param = new DynamicParameters();
                param.Add("@LIS_UNITS", Unit);
                param.Add("@HospitalID", HospitalId);
                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Emr")))
                {
                    object RetValue = db.ExecuteScalar(spName, param, commandType: CommandType.StoredProcedure);
                    if (RetValue != null)
                    {
                        Result = Convert.ToInt64(RetValue);
                    }
                }
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return Result;
        }
        public int CreateUnitForm(LISServiceUom lisServiceUom)
        {
            int retvalue = 0;
            try
            {
                string spName = "CreateUnitForm";
                var param = new DynamicParameters();
                param.Add("@LIS_UNITS", lisServiceUom.LIS_UNITS);
                param.Add("@LIS_CREATEDDTM", lisServiceUom.LIS_CREATEDDTM);
                param.Add("@LIS_CREATEDBY", lisServiceUom.LIS_CREATEDBY);
                param.Add("@LIS_IsActive", lisServiceUom.LIS_IsActive);
                param.Add("@LIS_HospitalID", lisServiceUom.LIS_HospitalID);
                param.Add("@ISCommon", lisServiceUom.ISCommon);
                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Emr")))
                {
                    retvalue = db.Execute(spName, param, commandType: CommandType.StoredProcedure);
                }
                return retvalue;
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return retvalue;
        }
        public List<UnitFormView> GetAllUnitFormbyHospitalID(long HospitalID, string? Search)
        {
            List<UnitFormView> lstResult = new List<UnitFormView>();
            try
            {
                string spName = "GetAllUnitFormbyHospitalID";
                var param = new DynamicParameters();
                param.Add("@HospitalID", HospitalID);
                param.Add("@Search", Search);
                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Emr")))
                {
                    lstResult = db.Query<UnitFormView>(spName, param, commandType: CommandType.StoredProcedure).AsList<UnitFormView>();
                }
            }
            catch(Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return lstResult;
        }
        public int AddNewRemarks(string Remarks)
        {
            int Result = 0;
            try
            {
                string spName = "AddNewRemarks";
                var param = new DynamicParameters();
                param.Add("@Remarks", Remarks);
                object retValue = SqlMapper.ExecuteScalar(_dBConnection.Connection(), spName, param, commandType: CommandType.StoredProcedure);
                if (retValue != null)
                {
                    Result = Convert.ToInt32(retValue);
                }
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return Result;
        }
        public List<string> SelctRemarksByText(string FreeText)
        {
            List<string> lstResult = new List<string>();
            try
            {
                string spName = "SelctRemarksByText";
                var param = new DynamicParameters();
                param.Add("@Remarks", FreeText);
                lstResult = SqlMapper.Query<string>(_dBConnection.Connection(), spName, param, commandType: CommandType.StoredProcedure).AsList<string>();
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return lstResult;
        }
        public int AddNewDrugDuration(string Duration)
        {
            int Result = 0;
            try
            {
                string spName = "AddNewDrugDuration";
                var param = new DynamicParameters();
                param.Add("@Duration", Duration);
                object retValue = SqlMapper.ExecuteScalar(_dBConnection.Connection(), spName, param, commandType: CommandType.StoredProcedure);
                if (retValue != null)
                {
                    Result = Convert.ToInt32(retValue);
                }
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return Result;
        }
        public List<string> SelectDurationByText(string FreeText)
        {
            List<string> lstResult = new List<string>();
            try
            {
                string spName = "SelectDurationByText";
                var param = new DynamicParameters();
                param.Add("@FreeText", FreeText);
                lstResult = SqlMapper.Query<string>(_dBConnection.Connection(), spName, param, commandType: CommandType.StoredProcedure).AsList<string>();
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return lstResult;
        }
        public List<string> SelectFunPickLstByText(string FreeText, long HospitalID)
        {
            List<string> lstResult = new List<string>();
            try
            {
                string spName = "SelectFunPickLstByText";
                var param = new DynamicParameters();
                param.Add("@FreeText", FreeText);
                param.Add("@HospitalID", HospitalID);
                lstResult = SqlMapper.Query<string>(_dBConnection.Connection(), spName, param, commandType: CommandType.StoredProcedure).AsList<string>();
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return lstResult;
        }
        public int AddPatFunStatusHeader(PatientFunctionalStatusHeader patientFunctional)
        {
            int Result = 0;
            try
            {
                string spName = "AddPatFunStatusHeader";
                var param = new DynamicParameters();
                param.Add("@PatientID", patientFunctional.PatientID);
                param.Add("@VisitID", patientFunctional.VisitID);
                param.Add("@CreateUser", patientFunctional.CreateUser);
                param.Add("@ModifieDatetime", patientFunctional.ModifieDatetime);
                param.Add("@ModifieUser", patientFunctional.ModifieUser);
                param.Add("@IsActive", patientFunctional.IsActive);

                object retValue = SqlMapper.ExecuteScalar(_dBConnection.Connection(), spName, param, commandType: CommandType.StoredProcedure);
                if (retValue != null)
                {
                    Result = Convert.ToInt32(retValue);
                    patientFunctional.SeqID = Result;
                }
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return Result;
        }
        public int AddPatFunStatusDtl(PatientFunctionalStatusDetails pickListDetails)
        {
            string spName = "AddPatFunStatusDtl";
            int retValue = 0;
            try
            {
                var param = new DynamicParameters();
                param.Add("@HeaderSeqID", pickListDetails.HeaderSeqID);
                param.Add("@FunctionalStatus", pickListDetails.FunctionalStatus);
                param.Add("@Comments", pickListDetails.Comments);
                retValue = SqlMapper.Execute(_dBConnection.Connection(), spName, param, commandType: CommandType.StoredProcedure);
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return retValue;
        }
        public int CreateNewSurgicalHistory(SurgicalHistoryInfo surgicalHistory)
        {
            int Result = 0;
            try
            {
                string spName = "CreateNewSurgicalHistory";
                var param = new DynamicParameters();
                param.Add("@SurgicalHistory", surgicalHistory.SurgicalHistory);
                param.Add("@HospitalID", surgicalHistory.HospitalID);
                param.Add("@CreateUser", surgicalHistory.CreateUser);
                object retValue = SqlMapper.ExecuteScalar(_dBConnection.Connection(), spName, param, commandType: CommandType.StoredProcedure);
                if (retValue != null)
                {
                    Result = Convert.ToInt32(retValue);
                    surgicalHistory.SeqID = Result;
                }
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return Result;
        }
        public List<SurgicalHistoryInfo> SurgicalHistoryhBySearch(string FreeText, long Hospitalid)
        {
            List<SurgicalHistoryInfo> lstResult = new List<SurgicalHistoryInfo>();
            try
            {
                string spName = "SurgicalHistoryhBySearch";
                var param = new DynamicParameters();
                param.Add("@SearchTerm", FreeText);
                param.Add("@HospitalID", Hospitalid);
                lstResult = SqlMapper.Query<SurgicalHistoryInfo>(_dBConnection.Connection(), spName, param, commandType: CommandType.StoredProcedure).AsList<SurgicalHistoryInfo>();
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return lstResult;
        }
        public int CreateNewPatSurgicalHistory(PatientSurgicalHistory patientSurgical)
        {
            int Result = 0;
            try
            {
                string spName = "CreateNewPatSurgicalHistory";
                var param = new DynamicParameters();
                param.Add("@PatientID", patientSurgical.PatientID);
                param.Add("@VisitID", patientSurgical.VisitID);
                param.Add("@HistoryID", patientSurgical.HistoryID);
                param.Add("@SurgicalHistory", patientSurgical.SurgicalHistory);
                param.Add("@Comments", patientSurgical.Comments);
                param.Add("@CreateUser", patientSurgical.CreateUser);
                int retValue = SqlMapper.Execute(_dBConnection.Connection(), spName, param, commandType: CommandType.StoredProcedure);
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return Result;
        }
        public List<PatientSurgicalHistory> GetPatSurgicalHistoryByHistoryID(long HistoryID)
        {
            List<PatientSurgicalHistory> lstResult = new List<PatientSurgicalHistory>();
            try
            {
                string spName = "GetPatSurgicalHistoryByHistoryID";
                var param = new DynamicParameters();
                param.Add("@HistoryID", HistoryID);
                lstResult = SqlMapper.Query<PatientSurgicalHistory>(_dBConnection.Connection(), spName, param, commandType: CommandType.StoredProcedure).AsList<PatientSurgicalHistory>();
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return lstResult;
        }
        public int DeletePatSurgicalHistory(long PickHtdSeqID)
        {
            int Result = 0;
            try
            {
                string spName = "DeletePatSurgicalHistory";
                var param = new DynamicParameters();
                param.Add("@HistoryID", PickHtdSeqID);
                Result = SqlMapper.Execute(_dBConnection.Connection(), spName, param, commandType: CommandType.StoredProcedure);
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return Result;
        }
        public int AddFinalDignosisHeader(PatientFinalDignosisHeader finalDignosisHeader)
        {
            int Result = 0;
            try
            {
                string spName = "AddFinalDignosisHeader";
                var param = new DynamicParameters();
                param.Add("@PatientID", finalDignosisHeader.PatientID);
                param.Add("@VisitID", finalDignosisHeader.VisitID);
                param.Add("@CreateUser", finalDignosisHeader.CreateUser);
                param.Add("@ModifieDatetime", finalDignosisHeader.ModifieDatetime);
                param.Add("@ModifieUser", finalDignosisHeader.ModifieUser);
                param.Add("@IsActive", finalDignosisHeader.IsActive);
                param.Add("@HospitalID", finalDignosisHeader.HospitalID);
                object retValue = SqlMapper.ExecuteScalar(_dBConnection.Connection(), spName, param, commandType: CommandType.StoredProcedure);
                if (retValue != null)
                {
                    Result = Convert.ToInt32(retValue);
                }
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return Result;
        }
        public int AddPatientfinalDignosisDtl(PatientFinalDignosisDetails patientFinalDignosis)
        {
            int Result = 0;
            try
            {
                string spName = "AddPatientfinalDignosisDtl";
                var param = new DynamicParameters();
                param.Add("@HeaderSeqID", patientFinalDignosis.HeaderSeqID);
                param.Add("@FinalDignosis", patientFinalDignosis.FinalDignosis);
                param.Add("@DignosisSeqID", patientFinalDignosis.DignosisSeqID);
                Result = SqlMapper.Execute(_dBConnection.Connection(), spName, param, commandType: CommandType.StoredProcedure);
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return Result;
        }
        public int DeletePatientfinalDignosisDtl(long HeaderSeqID)
        {
            int Result = 0;
            try
            {
                string spName = "DeletePatientfinalDignosisDtl";
                var param = new DynamicParameters();
                param.Add("@HeaderSeqID", HeaderSeqID);
                Result = SqlMapper.Execute(_dBConnection.Connection(), spName, param, commandType: CommandType.StoredProcedure);
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return Result;
        }
        public List<CommonSymptomsMaster> GetAllCommonSymptomMaster()
        {
            List<CommonSymptomsMaster> lstResult = new List<CommonSymptomsMaster>();
            try
            {
                string spName = "GetAllCommonSymptomMaster";
                lstResult = SqlMapper.Query<CommonSymptomsMaster>(_dBConnection.Connection(), spName, null, commandType: CommandType.StoredProcedure).AsList<CommonSymptomsMaster>();
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return lstResult;
        }
        public List<CommonHealthHabitsMaster> GetAllHealthHabitsMaster()
        {
            List<CommonHealthHabitsMaster> lstResult = new List<CommonHealthHabitsMaster>();
            try
            {
                string SpName = "GetAllCommonHeathHabitMaster";
                lstResult = SqlMapper.Query<CommonHealthHabitsMaster>(_dBConnection.Connection(), SpName, null, commandType: CommandType.StoredProcedure).AsList<CommonHealthHabitsMaster>();
            }
            catch (Exception exp)
            {
                _errorlog.WriteErrorLog(exp.ToString());
            }
            return lstResult;
        }
        public List<CommonDiagnosisMaster> GetAllCommonDiagnosisMaster()
        {
            List<CommonDiagnosisMaster> lstResult = new List<CommonDiagnosisMaster>();
            try
            {
                string spName = "GetAllCommonDiagnosisMaster";
                lstResult = SqlMapper.Query<CommonDiagnosisMaster>(_dBConnection.Connection(), spName, null, commandType: CommandType.StoredProcedure).AsList<CommonDiagnosisMaster>();
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return lstResult;
        }
        public List<CommonInvestigationMaster> GetAllCommonInvestigationMaster()
        {
            List<CommonInvestigationMaster> lstResult = new List<CommonInvestigationMaster>();
            try
            {
                string spName = "GetAllCommonInvestigationMaster";
                lstResult = SqlMapper.Query<CommonInvestigationMaster>(_dBConnection.Connection(), spName, null,
                    commandType: CommandType.StoredProcedure).AsList<CommonInvestigationMaster>();
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return lstResult;
        }
        public List<CommonDiseaseMaster> GetAllCommonDiseaseMaster()
        {
            List<CommonDiseaseMaster> lstResult = new List<CommonDiseaseMaster>();
            try
            {
                string spName = "GetAllCommonDiseaseMaster";
                lstResult = SqlMapper.Query<CommonDiseaseMaster>(_dBConnection.Connection(), spName, null,
                    commandType: CommandType.StoredProcedure).AsList<CommonDiseaseMaster>();
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return lstResult;
        }
        public List<CommonAllergyMaster> GetAllCommonAllergyMaster()
        {
            List<CommonAllergyMaster> lstResult = new List<CommonAllergyMaster>();
            try
            {
                string spName = "GetAllCommonAllergyMaster";
                lstResult = SqlMapper.Query<CommonAllergyMaster>(_dBConnection.Connection(), spName, null,
                    commandType: CommandType.StoredProcedure).AsList<CommonAllergyMaster>();
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return lstResult;
        }
        public List<CommonDrugMaster> GetAllCommonDrug()
        {
            List<CommonDrugMaster> lstResult = new List<CommonDrugMaster>();
            try
            {
                string spName = "GetAllCommonDrug";
                lstResult = SqlMapper.Query<CommonDrugMaster>(_dBConnection.Connection(), spName, null,
                    commandType: CommandType.StoredProcedure).AsList<CommonDrugMaster>();
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return lstResult;
        }

        #region Raffi for Treatment plan report
        public List<PatientTreatmentHeader> GetTreatmentByVisit(string Visitid)
        {
            List<PatientTreatmentHeader> lstResult = new List<PatientTreatmentHeader>();
            try
            {
                string spName = "GetTreatmentByVisit";
                var param = new DynamicParameters();
                param.Add("@Visitid", Visitid);
                lstResult = SqlMapper.Query<PatientTreatmentHeader>(_dBConnection.Connection(),
                    spName, param, commandType: CommandType.StoredProcedure).AsList<PatientTreatmentHeader>();
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return lstResult;
        }
        public List<PatientDrugDetails> GetTreatmentDetailsByVisit(string Visitid)
        {
            List<PatientDrugDetails> lstResult = new List<PatientDrugDetails>();
            try
            {
                string spName = "GetTreatmentDetailsByVisit";
                var param = new DynamicParameters();
                param.Add("@Visitid", Visitid);
                lstResult = SqlMapper.Query<PatientDrugDetails>(_dBConnection.Connection(),
                    spName, param, commandType: CommandType.StoredProcedure).AsList<PatientDrugDetails>();
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return lstResult;
        }
        #endregion
        #region Raffi for Examination Report
        public List<PatientExaminationHeader> GetExamHeaderByVisitid(string Visitid)
        {
            List<PatientExaminationHeader> lstResult = new List<PatientExaminationHeader>();
            try
            {
                string spName = "GetExaminationHeaderByVisitid";
                var param = new DynamicParameters();
                param.Add("@Visitid", Visitid);
                lstResult = SqlMapper.Query<PatientExaminationHeader>(_dBConnection.Connection(),
                    spName, param, commandType: CommandType.StoredProcedure).AsList<PatientExaminationHeader>();
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return lstResult;
        }
        public List<PatientExamintionDetails> GetExamDetailsByVisitid(string Visitid)
        {
            List<PatientExamintionDetails> lstResult = new List<PatientExamintionDetails>();
            try
            {
                string spName = "GetExamDetailsByVisitid";
                var param = new DynamicParameters();
                param.Add("@Visitid", Visitid);
                lstResult = SqlMapper.Query<PatientExamintionDetails>(_dBConnection.Connection(),
                    spName, param, commandType: CommandType.StoredProcedure).AsList<PatientExamintionDetails>();
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return lstResult;
        }
        #endregion
        #region Raffi for get All visit by Patid
        public List<PatientRegistration> GetAllVisitByPatid(string Patid)
        {
            List<PatientRegistration> lstResult = new List<PatientRegistration>();
            try
            {
                string spName = "GetAllVisitByPatid";
                var param = new DynamicParameters();
                param.Add("@Patid", Patid);
                lstResult = SqlMapper.Query<PatientRegistration>(_dBConnection.Connection(), spName, param,
                    commandType: CommandType.StoredProcedure).AsList<PatientRegistration>();
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return lstResult;
        }
        #endregion
        #region Raffi for Get PatientScreenVerify Details for save and verify button Enable
        public bool GetVerifyDetail(int PatientSubmenu, long Roleid)
        {
            bool Result = false;
            try
            {
                string SpName = "GetVerifyDetailByRoleid";
                var param = new DynamicParameters();
                param.Add("@Submenuid", PatientSubmenu);
                param.Add("@Roleid", Roleid);
                object retValue = SqlMapper.ExecuteScalar<object>(_dBConnection.Connection(), SpName, param, commandType: CommandType.StoredProcedure);
                if (retValue != null)
                {
                    Result = Convert.ToBoolean(retValue);
                }
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return Result;
        }
        #endregion

        public int UpdateExamNotes(string Examination, string Notes, long HospitalID)
        {
            int Result = 0;
            try
            {
                string spName = "UpdateExamNotes";
                var param = new DynamicParameters();
                param.Add("@ExaminationName", Examination);
                param.Add("@Notes", Notes);
                param.Add("@HospitalID", HospitalID);
                Result = SqlMapper.Execute(_dBConnection.Connection(), spName, param, commandType: CommandType.StoredProcedure);
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return Result;
        }
        public int UpdatePickLstExamNotes(string Examination, string Notes)
        {
            int Result = 0;
            try
            {
                string spName = "UpdatePickLstExamNotes";
                var param = new DynamicParameters();
                param.Add("@ExaminationName", Examination);
                param.Add("@Notes", Notes);
                Result = SqlMapper.Execute(_dBConnection.Connection(), spName, param, commandType: CommandType.StoredProcedure);
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return Result;
        }
        public int NewEventCreateion(EventManagemntInfo eventManagemnt)
        {
            int Result = 0;
            try
            {
                string spName = "NewEventCreateion";
                var param = new DynamicParameters();
                param.Add("@EventName", eventManagemnt.EventName);
                param.Add("@UserID", eventManagemnt.UserID);
                param.Add("@HospitalID", eventManagemnt.HospitalID);
                Result = SqlMapper.Execute(_dBConnection.Connection(), spName, param, commandType: CommandType.StoredProcedure);
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return Result;
        }
        public List<EventManagemntInfo> GetEventByUserId(long UserID, long Hospitalid)
        {
            List<EventManagemntInfo> lstResult = new List<EventManagemntInfo>();
            try
            {
                string spName = "GetEventByUserId";
                var param = new DynamicParameters();
                param.Add("@UserID", UserID);
                param.Add("@HospitalID", Hospitalid);
                lstResult = SqlMapper.Query<EventManagemntInfo>(_dBConnection.Connection(), spName, param,
                    commandType: CommandType.StoredProcedure).AsList<EventManagemntInfo>();
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return lstResult;
        }

        public List<CommonExamintion> GetAllCommonExamintion()
        {
            List<CommonExamintion> lstResult = new List<CommonExamintion>();
            try
            {
                string spName = "GetAllCommonExamintion";
                lstResult = SqlMapper.Query<CommonExamintion>(_dBConnection.Connection(), spName, null, commandType: CommandType.StoredProcedure).AsList<CommonExamintion>();
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return lstResult;
        }
        public int IsAlreadyVitalsExists(string PatientID, string VisitID)
        {
            int Result = 0;
            try
            {
                string spName = "IsAlreadyVitalsExists";
                var param = new DynamicParameters();
                param.Add("@PatientID", PatientID);
                param.Add("@VisitID", VisitID);
                object retValue = SqlMapper.ExecuteScalar(_dBConnection.Connection(), spName, param,
                    commandType: CommandType.StoredProcedure);
                if (retValue != null)
                {
                    Result = Convert.ToInt32(retValue);
                }
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return Result;
        }
        public int IsAlreadyNotverifyVitals(string PatientID, string VisitID)
        {
            int Result = 0;
            try
            {
                string spName = "IsAlreadyNotverifyVitals";
                var param = new DynamicParameters();
                param.Add("@PatientID", PatientID);
                param.Add("@VisitID", VisitID);
                object retValue = SqlMapper.ExecuteScalar(_dBConnection.Connection(), spName, param,
                    commandType: CommandType.StoredProcedure);
                if (retValue != null)
                {
                    Result = Convert.ToInt32(retValue);
                }
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return Result;
        }
        public int IsAlreadyComplaintsExists(string PatientID, string VisitID)
        {
            int Result = 0;
            try
            {
                string spName = "IsAlreadyComplaintsExists";
                var param = new DynamicParameters();
                param.Add("@PatientID", PatientID);
                param.Add("@VisitID", VisitID);
                object retValue = SqlMapper.ExecuteScalar(_dBConnection.Connection(), spName, param,
                    commandType: CommandType.StoredProcedure);
                if (retValue != null)
                {
                    Result = Convert.ToInt32(retValue);
                }
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return Result;
        }
        public int IsAlreadyNotVerifyComplaints(string PatientID, string VisitID)
        {
            int Result = 0;
            try
            {
                string spName = "IsAlreadyNotVerifyComplaints";
                var param = new DynamicParameters();
                param.Add("@PatientID", PatientID);
                param.Add("@VisitID", VisitID);
                object retValue = SqlMapper.ExecuteScalar(_dBConnection.Connection(), spName, param,
                    commandType: CommandType.StoredProcedure);
                if (retValue != null)
                {
                    Result = Convert.ToInt32(retValue);
                }
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return Result;
        }
        public int IsAlreadyHistoryExists(string PatientID, string VisitID)
        {
            int Result = 0;
            try
            {
                string spName = "IsAlreadyHistoryExists";
                var param = new DynamicParameters();
                param.Add("@PatientID", PatientID);
                param.Add("@VisitID", VisitID);
                object retValue = SqlMapper.ExecuteScalar(_dBConnection.Connection(), spName, param,
                    commandType: CommandType.StoredProcedure);
                if (retValue != null)
                {
                    Result = Convert.ToInt32(retValue);
                }
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return Result;
        }
        public int IsAlreadyNotVerifyHistory(string PatientID, string VisitID)
        {
            int Result = 0;
            try
            {
                string spName = "IsAlreadyNotVerifyHistory";
                var param = new DynamicParameters();
                param.Add("@PatientID", PatientID);
                param.Add("@VisitID", VisitID);
                object retValue = SqlMapper.ExecuteScalar(_dBConnection.Connection(), spName, param,
                    commandType: CommandType.StoredProcedure);
                if (retValue != null)
                {
                    Result = Convert.ToInt32(retValue);
                }
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return Result;
        }
        public int IsAlreadyExaminationExists(string PatientID, string VisitID)
        {
            int Result = 0;
            try
            {
                string spName = "IsAlreadyExaminationExists";
                var param = new DynamicParameters();
                param.Add("@PatientID", PatientID);
                param.Add("@VisitID", VisitID);
                object retValue = SqlMapper.ExecuteScalar(_dBConnection.Connection(), spName, param,
                    commandType: CommandType.StoredProcedure);
                if (retValue != null)
                {
                    Result = Convert.ToInt32(retValue);
                }
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return Result;
        }
        public int IsAlreadyNotVerifyExam(string PatientID, string VisitID)
        {
            int Result = 0;
            try
            {
                string spName = "IsAlreadyNotVerifyExam";
                var param = new DynamicParameters();
                param.Add("@PatientID", PatientID);
                param.Add("@VisitID", VisitID);
                object retValue = SqlMapper.ExecuteScalar(_dBConnection.Connection(), spName, param,
                    commandType: CommandType.StoredProcedure);
                if (retValue != null)
                {
                    Result = Convert.ToInt32(retValue);
                }
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return Result;
        }
        public int IsAlreadyDiagnosisExists(string PatientID, string VisitID)
        {
            int Result = 0;
            try
            {
                string spName = "IsAlreadyDiagnosisExists";
                var param = new DynamicParameters();
                param.Add("@PatientID", PatientID);
                param.Add("@VisitID", VisitID);
                object retValue = SqlMapper.ExecuteScalar(_dBConnection.Connection(), spName, param,
                    commandType: CommandType.StoredProcedure);
                if (retValue != null)
                {
                    Result = Convert.ToInt32(retValue);
                }
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return Result;
        }
        public int IsAlreadyTreatmentExists(string PatientID, string VisitID)
        {
            int Result = 0;
            try
            {
                string spName = "IsAlreadyTreatmentExists";
                var param = new DynamicParameters();
                param.Add("@PatientID", PatientID);
                param.Add("@VisitID", VisitID);
                object retValue = SqlMapper.ExecuteScalar(_dBConnection.Connection(), spName, param,
                    commandType: CommandType.StoredProcedure);
                if (retValue != null)
                {
                    Result = Convert.ToInt32(retValue);
                }
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return Result;
        }
        public int IsAlreadyNotVerifyTreatement(string PatientID, string VisitID)
        {
            int Result = 0;
            try
            {
                string spName = "IsAlreadyNotVerifyTreatement";
                var param = new DynamicParameters();
                param.Add("@PatientID", PatientID);
                param.Add("@VisitID", VisitID);
                object retValue = SqlMapper.ExecuteScalar(_dBConnection.Connection(), spName, param,
                    commandType: CommandType.StoredProcedure);
                if (retValue != null)
                {
                    Result = Convert.ToInt32(retValue);
                }
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return Result;
        }
        public DataSet GetOldTreatmentDiagnosis(string Patientid, string Visitid, long PatSeqid)
        {
            DataSet ds = new DataSet();
            try
            {
                using (SqlConnection con = new SqlConnection(_configuration.GetConnectionString("Emr")))
                {
                    using (SqlCommand cmd = new SqlCommand("GetOldDiagnosis", con))
                    {
                        cmd.CommandType = CommandType.StoredProcedure;
                        cmd.Parameters.Add("@Patientid", SqlDbType.BigInt).Value = PatSeqid;
                        cmd.Parameters.Add("@Visitid", SqlDbType.VarChar).Value = Visitid;
                        con.Open();
                        SqlDataAdapter da = new SqlDataAdapter(cmd);
                        da.Fill(ds);
                        ds.Tables[0].TableName = "LastDiagnosisDetails";
                    }
                }
                using (SqlConnection con = new SqlConnection(_configuration.GetConnectionString("Emr")))
                {
                    using (SqlCommand cmd = new SqlCommand("GetOldTreatement", con))
                    {
                        cmd.CommandType = CommandType.StoredProcedure;
                        cmd.Parameters.Add("@Patientid", SqlDbType.VarChar).Value = Patientid;
                        cmd.Parameters.Add("@Visitid", SqlDbType.VarChar).Value = Visitid;
                        con.Open();
                        SqlDataAdapter da = new SqlDataAdapter(cmd);
                        da.Fill(ds);
                        ds.Tables[1].TableName = "LastTreatmentDetails";
                    }
                }
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return ds;
        }
        public List<PatientHistoryView> GetLatestPatHistoryByPatVisitID(string Patientid, string VisitID)
        {
            List<PatientHistoryView> lstResult = new List<PatientHistoryView>();
            try
            {
                string spName = "GetLatestPatHistoryByPatVisitID";
                var parm = new DynamicParameters();
                parm.Add("@PatientId", Patientid);
                parm.Add("@Visitid", VisitID);
                lstResult = SqlMapper.Query<PatientHistoryView>(_dBConnection.Connection(), spName, parm, commandType: CommandType.StoredProcedure).AsList<PatientHistoryView>();
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return lstResult;
        }
        public List<PatientHistoryView> GetNewReportPatHistoryByPatVisitID(string Patientid, string VisitID)
        {
            List<PatientHistoryView> lstResult = new List<PatientHistoryView>();
            try
            {
                string spName = "GetNewReportPatHistoryByPatVisitID";
                var parm = new DynamicParameters();
                parm.Add("@PatientId", Patientid);
                parm.Add("@Visitid", VisitID);
                lstResult = SqlMapper.Query<PatientHistoryView>(_dBConnection.Connection(), spName, parm, commandType: CommandType.StoredProcedure).AsList<PatientHistoryView>();
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return lstResult;
        }
        public List<PatientAllergies> GetAllergies(string VisitID)
        {
            List<PatientAllergies> lstResult = new List<PatientAllergies>();
            try
            {
                string spName = "GetAllergies";
                var param = new DynamicParameters();
                param.Add("@VisitID", VisitID);
                lstResult = SqlMapper.Query<PatientAllergies>(_dBConnection.Connection(), spName, param,
                    commandType: CommandType.StoredProcedure).AsList<PatientAllergies>();
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return lstResult;
        }
        public List<CommonHISInvestigation> GetAllCommonHISInvestigation()
        {
            List<CommonHISInvestigation> lstResult = new List<CommonHISInvestigation>();
            try
            {
                string spName = "GetAllCommonHISInvestigation";
                lstResult = SqlMapper.Query<CommonHISInvestigation>(_dBConnection.Connection(), spName, null,
                    commandType: CommandType.StoredProcedure).AsList<CommonHISInvestigation>();
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return lstResult;
        }
        public long CreateNewTestParameter(CommonHISInvestigation order)
        {
            long isResult = 0;
            try
            {
                string spName = "CreateNewTestParameter";
                var param = new DynamicParameters();
                param.Add("@TestName", order.TestName);
                param.Add("@TestShortCode", order.TestShortCode);
                param.Add("@TestAliasNames", order.TestAliasNames);
                param.Add("@DeptType", order.DeptType);
                param.Add("@Sampletype", order.Sampletype);
                param.Add("@ContainerType", order.ContainerType);
                param.Add("@TestType", order.TestType);
                param.Add("@Format", order.Format);
                param.Add("@IsParameter", order.IsParameter);
                param.Add("@IsInterface", order.IsInterface);
                param.Add("@IsProfile", order.IsProfile);
                param.Add("@ProfileID", order.ProfileID);
                param.Add("@IsPackage", order.IsPackage);
                param.Add("@PackageID", order.PackageID);
                param.Add("@TestActive", order.TestActive);
                param.Add("@CreateDT", order.CreateDT);
                param.Add("@ServiceId", order.ServiceId);
                param.Add("@MSERVICESCODE", order.MSERVICESCODE);
                param.Add("@HospitalID", order.HospitalID);
                param.Add("@QTY_Enable", order.QTY_Enable);
                param.Add("@RATE_Enable", order.RATE_Enable);

                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Emr")))
                {
                    object retValue = db.ExecuteScalar<object>(spName, param, commandType: CommandType.StoredProcedure);
                    if (retValue != null)
                    {
                        isResult = Convert.ToInt64(retValue);
                    }
                }
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return isResult;
        }
        public int CreateNewTestParameterRate(CommonHISInvestigation patHabitDetails)
        {
            int Result = 0;
            try
            {
                string spName = "CreateNewTestParameterRate";
                var param = new DynamicParameters();
                param.Add("@TestId", patHabitDetails.TestId);
                param.Add("@TestRateCommon", patHabitDetails.TestRateCommon);
                param.Add("@Isactive", patHabitDetails.Isactive);
                param.Add("@CreatedUser", patHabitDetails.CreatedUser);
                param.Add("@MSERVICESCODE", patHabitDetails.MSERVICESCODE);
                param.Add("@ServiceId", patHabitDetails.ServiceId);
                param.Add("@HospitalID", patHabitDetails.HospitalID);
                Result = SqlMapper.Execute(_dBConnection.Connection(), spName, param, commandType: CommandType.StoredProcedure);
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return Result;
        }
        #region Habib
        public List<EventManagemntInfo> GetEventBySearch(long UserID, long Hospitalid, string Search, string FromDate, string ToDate)
        {
            List<EventManagemntInfo> lstResult = new List<EventManagemntInfo>();
            try
            {
                string spName = "GetEventBySearch";
                var param = new DynamicParameters();
                param.Add("@UserID", UserID);
                param.Add("@HospitalID", Hospitalid);
                param.Add("@Search", Search);
                param.Add("@FromDate", FromDate);
                param.Add("@ToDate", ToDate);
                lstResult = SqlMapper.Query<EventManagemntInfo>(_dBConnection.Connection(), spName, param,
                    commandType: CommandType.StoredProcedure).AsList<EventManagemntInfo>();
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return lstResult;
        }
        public VersionHistory GetApplicationVersion()
        {
            VersionHistory Result = new VersionHistory();
            try
            {
                string SpName = "GetApplicationVersion";
                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Emr")))
                {
                    Result = db.QueryFirstOrDefault<VersionHistory>(SpName, null, commandType: CommandType.StoredProcedure);
                }
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }

            return Result;
        }
        #endregion
    }
}
