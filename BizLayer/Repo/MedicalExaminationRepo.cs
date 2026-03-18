using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Text;
using BizLayer.Domain;
using BizLayer.Interface;
using BizLayer.Utilities;
using Dapper;
using Microsoft.Extensions.Configuration;

namespace BizLayer.Repo
{
    
    public class MedicalExaminationRepo:IMedicalExaminationRepo
    {
        private readonly IDBConnection _dBConnection;
        private readonly IHISDBconnection _hISDBconnection;
        private readonly IConfiguration _configuration;
        private readonly IErrorlog _errorlog;
        public MedicalExaminationRepo(IDBConnection dBConnection, IHISDBconnection hISDBconnection, IConfiguration configuration, IErrorlog errorlog)
        {
            _dBConnection = dBConnection;
            _hISDBconnection = hISDBconnection;
            _configuration = configuration;
            _errorlog = errorlog;
        }
        public int CreateNewMedicalExamination(MedicalExaminationInfo medicalExaminationInfo)
        {
            int Result = 0;
            string spName = "CreateNewMedicalExamination";
            var param = new DynamicParameters();
            param.Add("@EMR_PatientID", medicalExaminationInfo.patient_id);
            param.Add("@EMR_Pat_Hieght", medicalExaminationInfo.Height);
            param.Add("@EMR_Pat_Weight", medicalExaminationInfo.Weight);
            param.Add("@EMR_PAT_PULSE", medicalExaminationInfo.Pulse);
            param.Add("@EMR_Pat_Respiration", medicalExaminationInfo.Respiratory_System);
            param.Add("@EMR_PAT_OtherNotes", medicalExaminationInfo.Other_Reports);
            param.Add("@EMR_PAT_VISITID", medicalExaminationInfo.visit_id);
            param.Add("@EMR_PAT_Mental_Illness", medicalExaminationInfo.Mental_illness);
            param.Add("@EMR_PAT_Smoking", medicalExaminationInfo.smoking);
            param.Add("@EMR_PAT_Epliepsy", medicalExaminationInfo.Epliepsy);
            param.Add("@EMR_PAT_Alcohol", medicalExaminationInfo.alcohol);
            param.Add("@EMR_PAT_Chronic_Asthma", medicalExaminationInfo.Chronic_Asthma);
            param.Add("@EMR_PAT_Tobacco", medicalExaminationInfo.tobacco);
            param.Add("@EMR_PAT_Diabetes", medicalExaminationInfo.Diabetes_Mellitus);
            param.Add("@EMR_PAT_skin", medicalExaminationInfo.skin);
            param.Add("@EMR_PAT_hyper_tension", medicalExaminationInfo.Hypertension);
            param.Add("@EMR_PAT_chronic_illness", medicalExaminationInfo.chronic_illness);
           // param.Add("@EMR_PAT_TB", "");
            param.Add("@EMR_PAT_TB", medicalExaminationInfo.Tuberculosis); //ticket no 501
            param.Add("@EMR_PAT_Distant_verson_L", medicalExaminationInfo.Distant_Verson_L);
            param.Add("@EMR_PAT_Distant_verson_R", medicalExaminationInfo.Distant_Verson_R);
            param.Add("@EMR_PAT_Heart_disease", medicalExaminationInfo.Heart_Disease);
            param.Add("@EMR_PAT_Color_Verson_L", medicalExaminationInfo.Color_Verson_L);
            param.Add("@EMR_PAT_Color_Verson_R", medicalExaminationInfo.Color_Verson_R);
            param.Add("@EMR_PAT_Malaria", medicalExaminationInfo.Malaria);
            param.Add("@EMR_PAT_Tremors", medicalExaminationInfo.Tremors);
            param.Add("@EMR_PAT_Operations", medicalExaminationInfo.Operations);
            param.Add("@EMR_PAT_Reflex", medicalExaminationInfo.Reflex);
            param.Add("@EMR_PAT_CVS", medicalExaminationInfo.CVS);
            param.Add("@EMR_PAT_Per_Abdomen", medicalExaminationInfo.Per_Abdomen);
            param.Add("@EMR_PAT_Upper", medicalExaminationInfo.Upper);
            param.Add("@EMR_PAT_CNS", medicalExaminationInfo.CNS);
            param.Add("@EMR_PAT_Lower", medicalExaminationInfo.Lower);
            param.Add("@EMR_PAT_Pallor", medicalExaminationInfo.Pallor);
            param.Add("@EMR_PAT_Head_Neck", medicalExaminationInfo.head_neck);
            param.Add("@EMR_PAT_Icterus", medicalExaminationInfo.Icterus);
            param.Add("@EMR_PAT_Ear_R", medicalExaminationInfo.Ear_L);
            param.Add("@EMR_PAT_Ear_L", medicalExaminationInfo.Ear_R);
            param.Add("@EMR_PAT_Oedema", medicalExaminationInfo.Oedema);
            param.Add("@EMR_PAT_Throat", medicalExaminationInfo.Throat);
            param.Add("@EMR_PAT_Teeth", medicalExaminationInfo.Teeth);
            param.Add("@EMR_PAT_XRAY_CHEST", medicalExaminationInfo.XRay_Chest_PA_View);
            param.Add("@EMR_PAT_Multichannel", medicalExaminationInfo.Multichannel_ECG_Rpt);
            param.Add("@EMR_PAT_PFT", medicalExaminationInfo.PFT);
            param.Add("@EMR_PAT_Blood_grouping", medicalExaminationInfo.Blood_Grouping);
            param.Add("@EMR_PAT_Lab_investigation", medicalExaminationInfo.Lab_Investigation);
            param.Add("@EMR_PAT_HB", medicalExaminationInfo.Hb);
            param.Add("@EMR_PAT_Audiometry", medicalExaminationInfo.Audiometry_Report);
            param.Add("@EMR_PAT_HBSAG", medicalExaminationInfo.HBSAG_Chord);
            param.Add("@EMR_PAT_Opinion", medicalExaminationInfo.opinion);
            param.Add("@EMR_PAT_VRDL", medicalExaminationInfo.VRDL);
            param.Add("@EMR_PAT_HIV", medicalExaminationInfo.HIV_I_II);
            param.Add("@EMR_PAT_BP", medicalExaminationInfo.BP);
            param.Add("@EMR_PAT_VISITDATE", medicalExaminationInfo.dateonly);
            param.Add("@EMR_PAT_VISITTIME", medicalExaminationInfo.timeonly);

            using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Emr")))
            {
                object RetValue = db.ExecuteScalar(spName, param, commandType: CommandType.StoredProcedure);
                if (RetValue != null)
                {
                    medicalExaminationInfo.EMR_SeqID = Convert.ToInt64(RetValue);
                    Result = 1;
                }
            }
            return Result;
        }
        public List<MedicalExaminationInfo> GetAllExaminationByHospitalID(string PatinetID)
        {
            List<MedicalExaminationInfo> lstResult = new List<MedicalExaminationInfo>();
            try
            {
                string spName = "GetAllExaminationByHospitalID";
                var param = new DynamicParameters();
                param.Add("@EMR_PatientID", PatinetID);
                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Emr")))
                {
                    lstResult = db.Query<MedicalExaminationInfo>(spName, param, commandType: CommandType.StoredProcedure).AsList<MedicalExaminationInfo>();
                }
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return lstResult;
        }
        public List<MedicalExaminationInfo> GetMedicalExaminationBySeqID(long SeqID)
        {
            List<MedicalExaminationInfo> lstResult = new List<MedicalExaminationInfo>();
            try
            {
                string spName = "GetMedicalExaminationBySeqID";
                var param = new DynamicParameters();
                param.Add("@EMR_SeqID", SeqID);
                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Emr")))
                {
                    lstResult = db.Query<MedicalExaminationInfo>(spName, param, commandType: CommandType.StoredProcedure).AsList<MedicalExaminationInfo>();
                }
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return lstResult;
        }
        public List<MedicalExaminationInfo> GetMedicalExaminationByPatientID(string PatientID)
        {
            List<MedicalExaminationInfo> lstResult = new List<MedicalExaminationInfo>();
            try
            {
                string spName = "GetMedicalExaminationByPatientID";
                var param = new DynamicParameters();
                param.Add("@EMR_PatientID", PatientID);
                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Emr")))
                {
                    lstResult = db.Query<MedicalExaminationInfo>(spName, param, commandType: CommandType.StoredProcedure).AsList<MedicalExaminationInfo>();
                }
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return lstResult;
        }
        public int IsExmainationPatientExits(string PatientID)
        {
            int Result = 0;
            try
            {
                string spName = "IsExmainationPatientExits";
                var param = new DynamicParameters();
                param.Add("@EMR_PatientID", PatientID);
                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Emr")))
                {
                    object retValue = db.ExecuteScalar<object>(spName, param, commandType: CommandType.StoredProcedure);
                    if (retValue != null)
                    {
                        int count = Convert.ToInt16(retValue);
                        Result = count;
                    }
                }

                return Result;
            }
            catch (Exception ex)
            {
                return Result;
            }
        }
        public int UpdateMedicalExaminationByPa(MedicalExaminationInfo medicalExaminationInfo)
        {
            int Result = 0;
            string spName = "UpdateMedicalExaminationByPa";
            var param = new DynamicParameters();
            param.Add("@EMR_PatientID", medicalExaminationInfo.patient_id);
            param.Add("@EMR_Pat_Hieght", medicalExaminationInfo.Height);
            param.Add("@EMR_Pat_Weight", medicalExaminationInfo.Weight);
            param.Add("@EMR_PAT_PULSE", medicalExaminationInfo.Pulse);
            param.Add("@EMR_Pat_Respiration", medicalExaminationInfo.Respiratory_System);
            param.Add("@EMR_PAT_OtherNotes", medicalExaminationInfo.Other_Reports);
            param.Add("@EMR_PAT_VISITID", medicalExaminationInfo.visit_id);
            param.Add("@EMR_PAT_Mental_Illness", medicalExaminationInfo.Mental_illness);
            param.Add("@EMR_PAT_Smoking", medicalExaminationInfo.smoking);
            param.Add("@EMR_PAT_Epliepsy", medicalExaminationInfo.Epliepsy);
            param.Add("@EMR_PAT_Alcohol", medicalExaminationInfo.alcohol);
            param.Add("@EMR_PAT_Chronic_Asthma", medicalExaminationInfo.Chronic_Asthma);
            param.Add("@EMR_PAT_Tobacco", medicalExaminationInfo.tobacco);
            param.Add("@EMR_PAT_Diabetes", medicalExaminationInfo.Diabetes_Mellitus);
            param.Add("@EMR_PAT_skin", medicalExaminationInfo.skin);
            param.Add("@EMR_PAT_hyper_tension", medicalExaminationInfo.Hypertension);
            param.Add("@EMR_PAT_chronic_illness", medicalExaminationInfo.chronic_illness);
            //param.Add("@EMR_PAT_TB", "");
            param.Add("@EMR_PAT_TB", medicalExaminationInfo.Tuberculosis); //ticket no 501
            param.Add("@EMR_PAT_Distant_verson_L", medicalExaminationInfo.Distant_Verson_L);
            param.Add("@EMR_PAT_Distant_verson_R", medicalExaminationInfo.Distant_Verson_R);
            param.Add("@EMR_PAT_Heart_disease", medicalExaminationInfo.Heart_Disease);
            param.Add("@EMR_PAT_Color_Verson_L", medicalExaminationInfo.Color_Verson_L);
            param.Add("@EMR_PAT_Color_Verson_R", medicalExaminationInfo.Color_Verson_R);
            param.Add("@EMR_PAT_Malaria", medicalExaminationInfo.Malaria);
            param.Add("@EMR_PAT_Tremors", medicalExaminationInfo.Tremors);
            param.Add("@EMR_PAT_Operations", medicalExaminationInfo.Operations);
            param.Add("@EMR_PAT_Reflex", medicalExaminationInfo.Reflex);
            param.Add("@EMR_PAT_CVS", medicalExaminationInfo.CVS);
            param.Add("@EMR_PAT_Per_Abdomen", medicalExaminationInfo.Per_Abdomen);
            param.Add("@EMR_PAT_Upper", medicalExaminationInfo.Upper);
            param.Add("@EMR_PAT_CNS", medicalExaminationInfo.CNS);
            param.Add("@EMR_PAT_Lower", medicalExaminationInfo.Lower);
            param.Add("@EMR_PAT_Pallor", medicalExaminationInfo.Pallor);
            param.Add("@EMR_PAT_Head_Neck", medicalExaminationInfo.head_neck);
            param.Add("@EMR_PAT_Icterus", medicalExaminationInfo.Icterus);
            param.Add("@EMR_PAT_Ear_R", medicalExaminationInfo.Ear_L);
            param.Add("@EMR_PAT_Ear_L", medicalExaminationInfo.Ear_R);
            param.Add("@EMR_PAT_Oedema", medicalExaminationInfo.Oedema);
            param.Add("@EMR_PAT_Throat", medicalExaminationInfo.Throat);
            param.Add("@EMR_PAT_Teeth", medicalExaminationInfo.Teeth);
            param.Add("@EMR_PAT_XRAY_CHEST", medicalExaminationInfo.XRay_Chest_PA_View);
            param.Add("@EMR_PAT_Multichannel", medicalExaminationInfo.Multichannel_ECG_Rpt);
            param.Add("@EMR_PAT_PFT", medicalExaminationInfo.PFT);
            param.Add("@EMR_PAT_Blood_grouping", medicalExaminationInfo.Blood_Grouping);
            param.Add("@EMR_PAT_Lab_investigation", medicalExaminationInfo.Lab_Investigation);
            param.Add("@EMR_PAT_HB", medicalExaminationInfo.Hb);
            param.Add("@EMR_PAT_Audiometry", medicalExaminationInfo.Audiometry_Report);
            param.Add("@EMR_PAT_HBSAG", medicalExaminationInfo.HBSAG_Chord);
            param.Add("@EMR_PAT_Opinion", medicalExaminationInfo.opinion);
            param.Add("@EMR_PAT_VRDL", medicalExaminationInfo.VRDL);
            param.Add("@EMR_PAT_HIV", medicalExaminationInfo.HIV_I_II);
            param.Add("@EMR_PAT_BP", medicalExaminationInfo.BP);
            param.Add("@EMR_PAT_VISITDATE", medicalExaminationInfo.dateonly);
            param.Add("@EMR_PAT_VISITTIME", medicalExaminationInfo.timeonly);
            param.Add("@EMR_SeqID", medicalExaminationInfo.EMR_SeqID);

            using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Emr")))
            {
                Result = db.Execute(spName, param, commandType: CommandType.StoredProcedure);
            }
            return Result;
        }
    }
}
