using System;
using System.Collections.Generic;
using System.Text;

namespace BizLayer.Domain
{
    public class PatientDashboard
    {
        #region Common
        public int RowNumber { get; set; }
        public long Seqid { get; set; }
        public long SeqID { get; set; }
        public string PatientId { get; set; }
        public string PatientID { get; set; }
        public string VisitID { get; set; }
        public string Comments { get; set; }
        public DateTime CreateDatetime { get; set; }
        public string CreateUser { get; set; }
        public DateTime ModifieDatetime { get; set; }
        public string ModifiedUser { get; set; }
        public bool IsActive { get; set; }
        public string CreatedUser { get; set; }
        public bool IsVerified { get; set; }
        public long HospitalID { get; set; }
        public long ClinicID { get; set; }
        public DateTime VisitDatetime { get; set; }
        #endregion

        #region Patient Registration
        public int PatSeqID { get; set; }
        public string FirstName { get; set; }
        public string SecondName { get; set; }
        public string BirthDate { get; set; }
        public string Gender { get; set; }
        public string Status { get; set; }
        public string ClinicName { get; set; }
        public int City { get; set; }
        public string CityName { get; set; }
        public int State { get; set; }
        public string StateName { get; set; }
        public int Country { get; set; }
        public string CountryName { get; set; }
        public int AgeYear { get; set; }
        public int AgeMonth { get; set; }
        public int AgeDay { get; set; }
        public int DoctorID { get; set; }
        public string VisitId { get; set; }
        public string MobileNumber { get; set; }
        public string PhoneNumber { get; set; }
        public string Email { get; set; }
        public string RelationName { get; set; }
        public string RelationType { get; set; }
        public string PatientAddress { get; set; }
        public string PatientAddress1 { get; set; }
        public string PatientAddress2 { get; set; }
        public string DoctorName { get; set; }
        public string DepartmentName { get; set; }
        #endregion

        #region Diagnosis
        public string DignosisType { get; set; }
        public string DiagnosisName { get; set; }
        public long DetailSeqid { get; set; }
        public long HeaderSeqid { get; set; }
        public long DiagnosisId { get; set; }
        #endregion

        #region Symptoms
        public long PshSeqID { get; set; }
        public string HistoryNotes { get; set; }
        public string PainScale { get; set; }
        public string VisitDate { get; set; }
        public int SNO { get; set; }
        public long PsdSeqId { get; set; }
        public long SymHeaderSeqId { get; set; }
        public string SymptomName { get; set; }
        public string duration { get; set; }
        public long SymptomId { get; set; }
        public string Remarks { get; set; }
        #endregion

        #region Investigation
        public string Patientid { get; set; }
        public string Visitid { get; set; }
        public decimal GrandTotal { get; set; }
        public decimal GrandDiscount { get; set; }
        public decimal NetTotal { get; set; }
        public string InvestigationNotes { get; set; }
        public long Departmentid { get; set; }
        public string DepartmentRefNotes { get; set; }
        public long Doctorid { get; set; }
        public string DoctorRefNotes { get; set; }
        public string CreatedDatetime { get; set; }
        public string ModifiedDatetime { get; set; }
        public int HIS_Orderid { get; set; }
        public decimal TotalVisitAmt { get; set; }
        public long PatInvestDetSeqid { get; set; }
        public long PatInvestHeaderSeqid { get; set; }
        public long InvestigationSeqid { get; set; }
        public string InvestigationName { get; set; }
        public decimal InvestigationTotal { get; set; }
        public decimal InvestigationDiscount { get; set; }
        public decimal InvestigationNetAmt { get; set; }
        public string LIS_RESULT { get; set; }
        public bool HIS_PackageActive { get; set; }
        public int LIS_Profileid { get; set; }
        public int LIS_Packageid { get; set; }
        #endregion

        #region Treatment and Drug
        public string Notes { get; set; }
        public string Diet { get; set; }
        public string GeneralRecommendation { get; set; }
        public string ProcedureName { get; set; }
        public DateTime? ProcedureDate { get; set; }
        public string PrecedureNotes { get; set; }
        public string Instruction { get; set; }
        public string InstructionNotes { get; set; }
        public DateTime CreateDate { get; set; }
        public DateTime ModifieDate { get; set; }
        public string ModifieUser { get; set; }
        public string TreatmentDate { get; set; }
        public long PatDrugDtlSeqID { get; set; }
        public long PatDrugHdtID { get; set; }
        public int DrugCode { get; set; }
        public string DrugName { get; set; }
        public string DrugCat { get; set; }
        public string Frequency { get; set; }
        public string Duration { get; set; }

        #endregion

        #region Examination
        public string SpecifiComments { get; set; }
        public long PatExamSeqID { get; set; }
        public string ExamintionName { get; set; }
        public string Option1 { get; set; }
        public string Option2 { get; set; }
        public string Option3 { get; set; }
        public string Option4 { get; set; }
        public string Option5 { get; set; }
        public string Option6 { get; set; }
        public string Option7 { get; set; }
        public string Option8 { get; set; }
        public string Option9 { get; set; }
        public string Option10 { get; set; }
        public string Option11 { get; set; }
        public string Option12 { get; set; }
        public bool OptChk1 { get; set; }
        public bool OptChk2 { get; set; }
        public bool OptChk3 { get; set; }
        public bool OptChk4 { get; set; }
        public bool OptChk5 { get; set; }
        public bool OptChk6 { get; set; }
        public bool OptChk7 { get; set; }
        public bool OptChk8 { get; set; }
        public bool OptChk9 { get; set; }
        public bool OptChk10 { get; set; }
        public bool OptChk11 { get; set; }
        public bool OptChk12 { get; set; }
        #endregion
        #region PatientHx
        public string MedicalHistory { get; set; }
        public string Medicine { get; set; }
        public string SurgicalHistory { get; set; }
        public string Remark { get; set; }
        #endregion
        public string Allergy { get; set; }

        #region Patient History
        public long HistorySeqID { get; set; }
        public string SimilarEpisodes { get; set; }
        public string TreatmentTaken { get; set; }
        public bool BloodTransfusion { get; set; }
        public string ReactionComments { get; set; }
        public string GenitalReproductiveHistory { get; set; }
        public string Gravida { get; set; }
        public string Para { get; set; }
        public string Abortion { get; set; }
        public string Proterm { get; set; }
        public string FullTerm { get; set; }
        public string LivingChildren { get; set; }
        public string MenstrualHistory { get; set; }
        public bool Menopause { get; set; }
        public string MenopauseText { get; set; }
        public DateTime? LMPDate { get; set; }
        public bool ASNSAD { get; set; }
        public bool COX2 { get; set; }
        public bool Insulin { get; set; }
        public bool Anticoagulant { get; set; }
        public bool AntibioticProphylaxis { get; set; }
        public string RelevantHistory { get; set; }
        public DateTime Createdatetime { get; set; }
        public DateTime Modifiedatetime { get; set; }
        #endregion
    }
}
