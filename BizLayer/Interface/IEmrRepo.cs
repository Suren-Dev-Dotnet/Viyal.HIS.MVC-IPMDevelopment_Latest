using System;
using System.Collections.Generic;
using System.Data;
using System.Text;
using BizLayer.Domain;

namespace BizLayer.Interface
{
    public interface IEmrRepo
    {
        List<DrugStockDetails> GetDrugStockbyCodeFromDrugMaster(string PH_ITEM_DRUGCODE, long HospitalId);
        int CreateNewPatinetHistory(PatientHistory history);
        int UpdatePatinetHistory(PatientHistory history);
        long IsUpdateCheck(string VisitID,string CurrentDateTime);
        List<PatientHistoryView> GetLatestPatHistoryByVisitID(string VisitID);
        List<PatientHistoryView> GetPatientHistoryByHistoryID(long SeqID);
        List<HealthHabit> GetAllHealthHabits(long Hospitalid);
        List<HealthHabit> GetAllHealthHabitsBySearchTearm(long Hospitalid, string SearchTerm);
        int CreateNewHealthHabit(HealthHabit habit);
        int CreateNewHbitPickListHeader(HealthHabitPicklistMaster picklistMaster);
        int CreateNewHbitPickListDetails(HealthHabitPickDetails pickDetails);
        long IsExistsHabitPicHdr(string PickListName, long HospitalID);
        int DeleteHealthHabitsDetails(long HabitHeaderSeqID);
        List<HabitView> GetHabitsByPickListName(string PickListName,long Hospitalid);
        List<HabitView> GetHabitPickListHeaderSearch(string Search,long Hospitalid);
        List<Allergies> GetAllergiesSearch(string Search);
        int CreateNewAllergy(Allergies allergies);
        int CreateNewDiseases(Diseases diseases);
        List<Diseases> GetAllDiseases(long Hospitalid);
        List<Diseases> GetAllDiseasesBySearch(long Hospitalid, string Search);
        long IsExistsDiseasesPicHdr(string PickListName, long HospitalID);
        int CreateNewDiseasesPickLstHeader(DiseasesPicLstHeader picLstHeader);
        int CreateNewDiseasesPickLstDetails(DiseasesPickLstDeatils pickLstDeatils);
        List<DiseasesView> GetAllDiseasesByPickName(string PickName,long Hospitalid);
        List<DiseasesPicLstHeader> GetDiseasesPickListHeaderSearch(string Search,long Hospitalid);
        int CreateNewMedicine(MedicineMaster medicine);
        List<MedicineMaster> GetMedicineSearch(string Search);
        long IsLISUnitFormExists(string Unit, long HospitalId);
        int CreateUnitForm(LISServiceUom lisServiceUom);
        List<UnitFormView> GetAllUnitFormbyHospitalID(long HospitalID, string? Search);
        int CreateNewPatHabitHeader(PatHealthHabitHeader patHealthHabit);
        int CreateNewPatHabitDetails(PatHabitDetails patHabitDetails);
        int DeletePatHbitByID(long HistoryID);
        long GetPatHabitHeaderByID(long HeaderID);
        List<PatHabitView> GetPatinetHabitsByID(long HistoryID);
        int CreatePatientAllergy(PatientAllergies allergies);
        int DeleteAllergiesByID(long HistoryID);
        List<string> GetPatinetAllergiesByHistoryID(long HistoryID);
        int CreateNewPatMedicalHistory(PatientMedicalHistory patientMedical);
        int DeletePatMedicalHistoryByID(long HistoryID);
        List<PatMedicalHistoryView> GetPatMedicalHistoryByID(long HistoryID);
        int CreateNewPatMedicine(PatCurrentMedicine patCurrent);
        int DeletePatMedicine(long HistoryID);
        List<PatientMedicineView> GetPatCurrentMedicineById(long HistoryID);
        List<DrugMasterInfo> GetPhmacyFreeTextDrug(string FreeText, long HospitalID);
        long IsExistsDrugPicHdr(string PickListName, long HospitalID);
        int CreateNewDrugListHeader(DrugPickListHeader pickListHeader);
        int CreateNewDrugPickLstDetails(DrugPickListDetails drugPickList);
        List<DrugPickListHeader> GetDrugPicklistFreeText(string FreeText, long HospitalID);
        int DeleteDrugPickListById(long DrugPicklstID);
        List<DrugPickListView> GetDrugPickLstByName(string PickLstName, long HospitalID);
        int CreateNewPatientTreatmentHeader(PatientTreatmentHeader treatmentHeader);
        int CreateNewPatDrugDtl(PatientDrugDetails drugDetails);
        int DeletePatDrugDtlByID(long PatDrugHdtID);
        int CreateNewProcedure(ProcedureMaster procedure);
        List<ProcedureMaster> GetProcedureBySearch(string FreeText);
        int CreateNewInstruction(InstructionMaster instruction);
        List<string> GetInstructionBySearch(string FreeText);
        List<CheckApproval> IsCheckApprovePatTreatment(string PatientID, string VisitID, string StartDatetime);
        //int IsCheckApprovePatTreatment(string PatientID, string VisitID,string StartDatetime);
        int UpdatePatientTreatmentHeader(PatientTreatmentHeader treatmentHeader);
        int DeletePatDrugDetailsByID(long PatDrugHdtID);
        List<PatTreatmentView> GetLastPatientTreatmentHeader(string VisitID);
        List<DrugPickListView> GetPatDrugDetailsByID(long HeaderSeqId);
        List<PatTreatmentView> GetAllTreatmentByPatientID(string PatientId,long HospitalId);
        int CreateNewExamintion(ExaminationMaster examination);
        List<ExaminationMaster> GetExamintionBySearch(string FreeText,long HospitalId);
        int UpdateExamintionByName(ExaminationMaster examination);
        int UpdatePicklistExamintionByName(ExaminationMaster examination);
        List<ExaminationView> GetExamintionByName(string Examintion,long HospitalId);
        long IsExistsExmainationPicHdr(string PickListName, long HospitalID);
        int CreateNewExamnitionPickLstHeader(ExaminationPickLstHeader pickLstHeader);
        int CreateNewExamintionPickLstDtl(ExamintionPickLstDtl examintionPickLst);
        int DeleteExamintionPickLstDtl(long PickHtdSeqID);
        List<ExaminationPickLstHeader> GetExamintionPickNameBySearch(string FreeText,long HospitalId);
        List<ExaminationView> GetPickLstByPickName(string PickLstName,long HospitalId);
        int CreateNewPatientExamintionHrd(PatientExaminationHeader patientExamination);
        int CreateNewPatExaminationDtl(PatientExamintionDetails examintionDetails);
        int DeletePatExamintionDetails(long PatExamSeqID);
        int IsCheckApprovePatExamintion(string PatientID, string VisitID, string CurrentDatetime);
        int UpdatePatientExamintionHeader(PatientExaminationHeader examinationHeader);
        List<ExaminationView> GetLastPatinetExamintion(long SeqID);
        List<PatientExamintionView> GetLastPatExamHdr(string VisitID);
        List<PatientExamintionView> GetLastPatExamHdrNotVerify(string Patientid,string VisitID);
        List<PatientExamintionView> GetAllPatientExamination(string PatientID);
        List<string> GetPatinetAllergiesByPatient(string PatientId);
        List<PatientHistoryView> GetLatestPatientHistoryByPatientID(string PatientId,long HospitalID);
        List<PatientTreatmentHeader> GetTreatmentByID(long SeqID);
        int AddNewFrequecy(string Frequecy);
        List<string> SelectFrequecyByText(string FreeText);
        int AddNewRemarks(string Remarks);
        List<string> SelctRemarksByText(string FreeText);
        int AddNewDrugDuration(string Duration);
        List<string> SelectDurationByText(string FreeText);
        List<string> SelectFunPickLstByText(string FreeText, long HospitalID);
        int AddPatFunStatusHeader(PatientFunctionalStatusHeader patientFunctional);
        int AddPatFunStatusDtl(PatientFunctionalStatusDetails pickListDetails);
        int CreateNewSurgicalHistory(SurgicalHistoryInfo surgicalHistory);
        List<SurgicalHistoryInfo> SurgicalHistoryhBySearch(string FreeText, long Hospitalid);
        int CreateNewPatSurgicalHistory(PatientSurgicalHistory patientSurgical);
        List<PatientSurgicalHistory> GetPatSurgicalHistoryByHistoryID(long HistoryID);
        int DeletePatSurgicalHistory(long PickHtdSeqID);
        int AddFinalDignosisHeader(PatientFinalDignosisHeader finalDignosisHeader);
        int AddPatientfinalDignosisDtl(PatientFinalDignosisDetails patientFinalDignosis);
        int DeletePatientfinalDignosisDtl(long HeaderSeqID);
        List<CommonSymptomsMaster> GetAllCommonSymptomMaster();
        List<CommonHealthHabitsMaster> GetAllHealthHabitsMaster();
        List<CommonDiagnosisMaster> GetAllCommonDiagnosisMaster();
        List<CommonInvestigationMaster> GetAllCommonInvestigationMaster();
        List<CommonDiseaseMaster> GetAllCommonDiseaseMaster();
        List<CommonAllergyMaster> GetAllCommonAllergyMaster();
        List<CommonDrugMaster> GetAllCommonDrug();
        int UpdateExamNotes(string Examination, string Notes, long HospitalID);
        int UpdatePickLstExamNotes(string Examination, string Notes);

        #region Raffi for Treatment plan report
        List<PatientTreatmentHeader> GetTreatmentByVisit(string Visitid);
        List<PatientDrugDetails> GetTreatmentDetailsByVisit(string Visitid);
        #endregion
        #region Raffi for Examination Report
        List<PatientExaminationHeader> GetExamHeaderByVisitid(string Visitid);
        List<PatientExamintionDetails> GetExamDetailsByVisitid(string Visitid);
        #endregion
        #region Raffi for get All visit by Patid
        List<PatientRegistration> GetAllVisitByPatid(string Patid);
        #endregion
        #region Raffi for Get PatientScreenVerify Details for save and verify button Enable
        bool GetVerifyDetail(int PatientSubmenu,long Roleid);
        #endregion
        int NewEventCreateion(EventManagemntInfo eventManagemnt);
        List<EventManagemntInfo> GetEventByUserId(long UserID, long Hospitalid);
        List<CommonExamintion> GetAllCommonExamintion();
        int IsAlreadyVitalsExists(string PatientID, string VisitID);
        int IsAlreadyNotverifyVitals(string PatientID, string VisitID);
        int IsAlreadyComplaintsExists(string PatientID, string VisitID);
        int IsAlreadyNotVerifyComplaints(string PatientID, string VisitID);
        int IsAlreadyHistoryExists(string PatientID, string VisitID);
        int IsAlreadyNotVerifyHistory(string PatientID, string VisitID);
        int IsAlreadyExaminationExists(string PatientID, string VisitID);
        int IsAlreadyNotVerifyExam(string PatientID, string VisitID);
        int IsAlreadyDiagnosisExists(string PatientID, string VisitID);
        int IsAlreadyTreatmentExists(string PatientID, string VisitID);
        int IsAlreadyNotVerifyTreatement(string PatientID, string VisitID);
        DataSet GetOldTreatmentDiagnosis(string Patientid, string Visitid,long PatSeqid);
        List<PatientHistoryView> GetLatestPatHistoryByPatVisitID(string Patientid,string VisitID);
        List<PatientAllergies> GetAllergies(string VisitID);
        List<PatientHistoryView> GetNewReportPatHistoryByPatVisitID(string Patientid, string VisitID);
        List<CommonHISInvestigation> GetAllCommonHISInvestigation();
        long CreateNewTestParameter(CommonHISInvestigation order);
        int CreateNewTestParameterRate(CommonHISInvestigation order);
        #region Habib
        List<EventManagemntInfo> GetEventBySearch(long UserID, long Hospitalid, string Search, string FromDate, string ToDate);
        //To show application version in Log In page - Habib 20/09/2021
        VersionHistory GetApplicationVersion();
        #endregion
    }
}
