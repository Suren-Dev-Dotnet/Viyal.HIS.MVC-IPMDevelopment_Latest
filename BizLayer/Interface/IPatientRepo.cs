using BizLayer.Domain;
using System;
using System.Collections.Generic;
using System.Data;
using System.Text;
using System.Threading.Tasks;

namespace BizLayer.Interface
{
    public interface IPatientRepo
    {
        List<CityMaster> GetCityList();
        List<CityMaster> GetCityListBySearch(string Search);
        List<DoctorMaster> GetDoctorByHospitalID(long HospitalId);
        List<DepartmentMaster> GetDepartmentByHospitalID();
        DepartmentMaster GetDepartmentByDoctID(long DocID);
        List<StateMaster> GetAllState();
        List<ProMaster> GetAllPro(long HospitalId);
        List<CountryMaster> GetAllCountry();
        string AutoGenreationPatientID(long Hospitalid);
        int UpdateMaxPatientID(long Hospitalid);
        List<Patient> IsPatientIDExists(string PatientID, long HospitalID);
        bool CreateNewPatient(Patient patient);
        int CreateNewVist(PatientRegistrationDetails details);
        Task<IEnumerable<MyPatient>> GetAllPatientPageIndex(long HospitalID, long Doctorid, string StartDatetime);
        List<MyPatient> GetMyPatientWithCheck_In(long DocSeqID, long Hospitalid, string StartDatetime);
        Task<IEnumerable<MyPatient>> GetMyPatient(long DocSeqID, long Hospitalid, string StartDatetime);
        Task<IEnumerable<MyPatient>> GetAllDoctorWithCheck_In(long HospitalID, long Doctorid, string StartDatetime);
        void UpdateStatus(string CurrentDatetime);
        List<Patient> GetPatientIDList(string Search, long Hospitalid);
        List<Patient> GetPatientNameList(string Search, long Hospitalid);
        DataTable GetPatientByID(string PatientID, long HospitalID);
        bool IsPatientExists(string PatientID, long HospitalID);
        bool IsRegTodayDocPatientExists(string PatientID, int DocId, string CurrentDateTime, long ClinicID);
        bool IsTodayDocPatientExists(string PatientID, int DocId, string CurrentDateTime);
        Task<IEnumerable<MyPatient>> GetEmrAllPatient(int PageIndex, int PageSize, long Hospitalid, long Doctorid);
        Task<IEnumerable<MyPatient>> GetEmrAllPatientbySearch(int PageIndex, int PageSize, string Search, long Hospitalid, long Doctorid);
        int PatientCount();
        bool CheckSpecialPwd(string splpwd);
        bool CheckUsername(string username);
        bool CheckUserid(string userid);
        bool CheckUseremail(string useremail);
        bool CheckUserRole(string role, long Hospitalid);
        DataTable GetAllRoleNames();
        DataTable GetAllHospitals();
        DataTable GetAllClinic(long Hospitalid);
        DataTable GetAllMainmenus(long roleid);
        DataTable GetAllsubmenus(long Mainmenuid, long roleid);
        bool CheckLoginUsername(string username, long Hospitalid);
        bool CheckLoginUserID(string userid);
        DataTable GetAllDepartmentNames();
        DataTable GetAllSpecialityNames();
        DataTable GetAllUserTypeNames();
        DataTable GetAllUseridNames(long Roleid);
        bool Checkemail(string useremail);
        bool CheckHospital(string hosname);
        bool CheckClinic(string clinicname, long hosid);
        string GetHospitalname(string Userseqid);
        DataTable GetHISPatientByID(string PatientID);
        List<DoctorMaster> GetAllDoctorNames(long Hospitalid);
        List<DoctorMaster> GetOTDoctorNames(long Hospitalid, long DoctorSeqID);
        DataSet GetDoctorandDept(long Doctorid);
        bool CheckUseridExist(string userid);
        List<DoctorMaster> GetHISDoctorname(long HISDocid);
        List<DoctorMaster> GetDoctorDetails(long Doctorid);
        List<Config> GetConfig();
        bool UpdateConfigDetails(bool ConnectedHIS, bool CnnectedPharmacy);
        string GetSpeciality(string Speciality);
        List<string> GetCountryCodelist(string Search);
        List<string> GetCityCodelist(string Search);
        bool UpdatePatient(Patient patient);
        List<ClinicMaster> GetClinicByHospitalID(long HospitalId);
        string GetVisitid(long PatSeqid, int Doctorid);
        int UpdateVist(PatientRegistrationDetails details);
        int UpdateCompanyDetails(PatientRegistrationDetails details);
        List<Patient> GetEmptyPatientIDList(string Search, long Hospitalid);
        List<MyPatient> GetAllEmrPatinetByHospoital(long Hospitalid);
        List<MyPatient> GetAllPatinetByHospoital(long Hospitalid);
        List<MyPatient> GetAllEmrLabPatinetByHospoital(long Hospitalid);
        List<MyPatient> GetAllEmrPatinetBySearch(long Hospitalid, string SearchTerm, string Fromdate, string Todate);
        List<MyPatient> GetAllIPPatinetBySearch(long Hospitalid, string SearchTerm);
        List<MyPatient> GetAllIPPatinetByHospitalId(long Hospitalid);
        List<MyPatient> GetAllEmrPatinetByDateSearch(long Hospitalid, string Fromdate, string Todate, string Searchterm);
        List<MyPatient> GetAllIPPatinetByDateSearch(long Hospitalid, string Fromdate, string Todate);
        decimal GetMalePatientCount(string Fromdate, string Todate, long Hospitalid);
        decimal GetFeMalePatientCount(string Fromdate, string Todate, long Hospitalid);
        decimal GetOtherPatientCount(string Fromdate, string Todate, long Hospitalid);
        List<string> GetGenderwiseDiagnosis(string Fromdate, string Todate, long Hospitalid);
        decimal DiagnosiscountbyGender(string Fromdate, string Todate, long Hospitalid, string Diagnosisname, string Gender);
        List<string> TopFiveDiagnosis(string Fromdate, string Todate, long Hospitalid);
        decimal Diagnosiscount(string Fromdate, string Todate, long Hospitalid, string Diagnosisname);
        bool CheckIdentifier(string Identifier, long hosid);
        List<SpecialityMaster> GetAllSpeciality();
        List<GenderMaster> GetAllGender();
        List<BloodGroupMaster> GetAllBloodGroup();
        List<MedicalCouncilMaster> GetAllMedicalCouncil();
        bool UpdatePatientHospital(string HospitalId, string PatientId);
        bool CreateNewMobileUser(MobileUsers mobileUsers);
        string GetUserTypeByID(long UserTypeSeqId);
        string GetGenderByID(long GenderId);
        string GetCityByID(long CityId);
        int CreateNewSuggestion(ContactUs model);
        long GetDoctorMobileno(long Doctorid);
        Task<IEnumerable<MyPatient>> TodayMyPatientlistbypatid(long DocSeqID, long Hospitalid, long MobileNo, string Fromdate, string Todate);
        string GetDoctorNameByID(long DoctorID);
        string GetHISConnected(long UserSeqID);
        List<MainMenu> GetAllMainmenusByRole(long roleid);
        List<SubMenu> GetAllsubmenuByMainMenu(long roleid, long MainmenuID);
        List<UserRequirement> GetUserRequirement(long HospitalID);
        long GetCountyIDByHospitalID(long HospitalID);
        List<CountryMaster> GetCountryDetails(long HospitalID, long CountryID);
        List<IPAdmission> GetAllAdmissionPatientBySearch(long Hospitalid, string SearchTerm, string fromDate, string toDate, long ClinicID,bool IsBedCalc);
        //List<IPAdmission> GetAllAdmissionPatientBySearch(long Hospitalid, string SearchTerm, string fromdate, string todate, long ClinicID);
        List<IPAdmission> GetAllAdmissionPatientByHospital(long Hospitalid,string fromDate,string toDate, long ClinicID, bool IsBedCalc);
        //List<IPAdmission> GetAllAdmissionPatientByHospital(long Hospitalid, string fromdate, string todate, long ClinicID);
        List<AdvanceInfo> GetAllAdvancePatinetAmt(long Hospitalid, string PatID, int AdmitID);
        List<IPAdmission> GetAllStatementPatientBySearch(long Hospitalid, string SearchTerm, long ClinicID, bool IsBedCalc);
        List<IPAdmission> GetAllStatementPatientByHospital(long Hospitalid, long ClinicID, bool IsBedCalc);
        //List<IPAdmission> GetAllStatementPatientBySearch(long Hospitalid, string SearchTerm, long ClinicID);
        //List<IPAdmission> GetAllStatementPatientByHospital(long Hospitalid, long ClinicID);
        List<IPAdmission> GetAllFinalBillPatientBySearch(long Hospitalid, string SearchTerm, long ClinicID);
        List<IPAdmission> GetInsuranceFinalBillPatientBySearch(long Hospitalid, string SearchTerm, long ClinicID); //add new parameter T_NO_245 finalbill insurance search page);
        List<IPAdmission> GetAllFinalBillPatientByHospital(long Hospitalid, long ClinicID);
        List<IPAdmission> GetInsuranceFinalBillPatientByHospital(long Hospitalid, long ClinicID); //add new parameter T_NO_245 finalbill insurance home page

        #region Analytics
        List<GenderCountChart> GetGenderCount(long HospitalId);
        List<GenderwiseCollection> GetGenderCollection(long HospitalId);
        #endregion

        #region Habib
        List<CityMaster> GetCityBySearch(string Search);
        List<StateMaster> GetStateBySearch(string Search);
        List<CountryMaster> GetCountryBySearch(string Search);
        string NumberToWords(decimal total_price);
        DataTable GetAllCommonMenu();
        List<MainMenu> GetAllCommonMenuList();
        long UpdatePatientEmailId(long PatSeqID, string EmailId);
        long IsReferredByCorporate(int ReferredByID);
        #endregion

        #region Habib_HIS_API
        DataTable GetReprintPatients(string Search, int PageIndex, int PageSize);
        DataTable GetFinalBillDetails(string AdmitId, string BillNo);
        DataTable GetIPBedDetails(string AdmitId);
        DataSet labheaderclass(string LIS_LocationID);
        bool Print_Header_YesorNO();
        string GetSurgery_Date(string AdmitId);
        DataTable GetIPFinalBillOrderDetails(string AdmitId, string BillNo, string PatientId);
        DataTable GetIPStamentHeaderByAdmitID(string PatientID, string AdmitId);
        DataTable GetServiceWiseTestDetails(string ServiceName, string AdmitId);
        DataTable GetAdvanceByAdmitID(string AdmitId);
        DataTable GetOrderTotalByAdmitID(string AdmitId, string PatientId);
        DataTable GetLastBedByAdmitId(string AdmitId);
        #endregion

        #region Habib Patient Migration
        List<Patient> GetAllPatients(long HospitalId);
        bool UpdatePatientIdIn_HIS_PatientRegs(long PatSeqId, string PatientId, int AgeYear, int AgeMonth, int AgeDays);

        #endregion

        #region ABDULLAH 
        long GetGenderBySalutaionsByTitle(long HospitalId, string Title);
        List<SalutaionMaster> GetGenderBySalutaions(long HospitalId, long TitleId);
        List<SalutaionMaster> GetSalutaionsDetails(long HospitalId);
        List<MaritalStatusMaster> GetMaritalStatuseDetails(long HospitalId);
        List<DoctorMaster> GetRefferedByDetails(long HospitalId);

        List<OccupationMaster> GetOccupationDetails(long HospitalId);
        long GetMaritalStatusByName(string MaritalStatus, long HospitalId);
        int CreateMaritalStatus(string MartialStatus, long HospitalId);
        long GetOccupationDetailsByName(string Occupation, long HospitalId);
        int CreateNewOccupation(string Occupation, long HospitalId);
        int CreatetitleMaster(string title, long HospitalId);
        List<Patient> GetPatientMobileNoBySearch(long HospitalId, string Search);
        List<Patient> GetPatientDeatilsByMobileNo(long HospitalId, string MobileNo);
        bool IsTodayDocPatientExistsForLab(string PatientID, int DocId, string CurrentDateTime);
        int CreateOrUpdateRegistrationClinicPin(OrderScreenPin orderScreenPin);
        List<OrderScreenPin> GetPinnedRegistrationClinic(long UserId);
        #endregion

        #region ABdullah
        int CreateRefferedTypeMaster(string RefferedType, long HospitalId);
        int CreateNewNationality(string Nationality, long HospitalId);
        int CreateNewProMaster(ProMaster proMaster);
        int CreateIdCardMaster(string IdCardType, long HospitalId);
        List<RefferalTypeMaster> GetRefferedTypeDetails(long HospitalId);
        List<NationalityMaster> GetNationalItyDetails(long HospitalId);
        List<IdCardTypeMaster> GetIdCardTypeDetails(long HospitalId);
        List<DoctorMaster> GetDoctorTypeByDoctorId(long Doctorid);
        long GetNationalItyByName(string Nationality, long HospitalId);
        long GetIdCardDeatils(string IdCardType, long HospitalId);
        List<ReleationTypeMaster> GetReleationTypeByHospitalId(long HospitalId);
        DataTable GetPatientIPAdmissionByID(string PatientID);
        List<OTBookingDetails> GetOTSBookingDetailsByPatientID(string PatientID, int PatientType);

        List<OTBookingDetails> GetOTcalendarviewsearch(long HospitalID, string Search);

        List<ProMaster> CheckProExistsByHospitalId(long MobileNo, long HospitalId);

        #endregion

        #region Patient Duplicate Entry Correction - Habib
        List<Patient> GetLastRegisteredPatient(long HospitalID, long ClinicID);
        #endregion

        long UpdateCompanyInVisitByPatientID(PatientRegistrationDetails details);
        int CityRegistrationPin(OrderScreenPin orderScreenPin);
        long UpdateCompanyBillByVisitDate(string VisitID, long GroupId, long Hospitalid);
        DataTable GetPrescriptionHospitalName();

        long GetCompanyBillValueByCompanyId(long CompanyId, long HospitalID);
        long CreateCompanyDepartmentMaster(long HospitalId, CompanyDepartmentMaster CompanyDepartment);

        //List<IPAdmission> GetInsuranceFinalBillPatientByHospital(long FinalBill, long AdmitId, long HospitalID);
        List<Patient> GetPatientByCompanyId(string Search, long GroupId, long HospitalId);
        List<Patient> GetAllPatientsDetails(string Search, long HospitalId);

        bool UpdateNewPatient(Patient patient);
        bool UpdateCheckedOutStatus(int AdmitID, long HospitalID);
        List<PatientRegistrationDetails> GetAllVisitByPatientID(string PatientID, long HospitalID);
        List<IPAdmission> GetAllPreInsuranceFinalBillPatientByHospital(long Hospitalid, long ClinicID);//add new parameter T_NO_245 finalbill insurance approval home page
        List<IPAdmission> GetAllPreInsuranceFinalBillPatientBySearch(long Hospitalid, string SearchTerm, long ClinicID);//add new parameter T_NO_245 finalbill insurance approval search home page
        long CreateNewGroupPatientDraft(GroupRegDraft groupRegDraft);

        long CreateNewSelfPatientDraft(GroupRegDraft groupRegDraft);

        bool UpdateGroupPatientDraft(GroupRegDraft groupRegDraft);

        bool UpdateSelfPatientDraft(GroupRegDraft groupRegDraft); 
        List<GroupRegDraft> GetDraftPatientByCompany(long GroupId, int UserId, long ClinicID, long HospitalID);
        bool DeleteGroupDraftPatientByUser(int UserID, long GroupId, string ModifiedDatetime, long ClinicID, long HospitalID);
        long CreateNewStaffDepartment(StaffDepartmentMaster staffDepartment);
        long CreateNewStaffDesignation(StaffDesignationMaster staffDesignation);
        bool IsStaffDepartmentExists(StaffDepartmentMaster staffDepartment,out long DepartmentID);
        bool IsStaffDesignationExists(StaffDesignationMaster staffDesignation,out long DesignationID);
        List<MyPatient> GetMedicalExaminationPatient(long Hospitalid, DateTime FromDate, DateTime ToDate, string SearchTerm);//add framdate and todate
        List<MyPatient> GetAllEmrPatinetByFromDateSearch(long Hospitalid, DateTime FromDate, DateTime ToDate);//add framdate and todate

        List<MyPatient> GetMedicalExaminationWithDateFilter(long Hospitalid, string FromDate, string ToDate, string SearchTerm);//add framdate and todate
        List<ClinicConfig> GetClinicConfigByID(string ContentType, long ClinicId, long HospitalID);
        List<ClinicConfig> GetClinicConfigTimeStamp(string ContentType, long ClinicId, long HospitalID, byte[] TimeStamp);
        List<ClinicConfig> GetClinicConfigByHospital(long HospitalID);
        long GetPatientClinicIDByVisitID(string VisitID);
        bool UpdatedPatientDetails(Patient patient);
        string GetNameSpace(string TransactionType);
        List<DoctorMaster> GetAllDoctorsOfAllHospital();
        List<DoctorMaster> GetIPMAllDoctorByHospitalID(long hospitalId);

    }
}
