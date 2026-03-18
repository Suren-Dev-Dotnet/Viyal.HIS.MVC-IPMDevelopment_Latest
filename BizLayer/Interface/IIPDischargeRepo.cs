using BizLayer.Domain;
using System;
using System.Collections.Generic;
using System.Text;

namespace BizLayer.Interface
{
    public interface IIPDischargeRepo
    {
        List<AdmissionInfo> GetDischagePatientDeatils(long HospitalID, string searchText, long ClinicID);
        List<PickList> GetDischargePickListByHospital(long HospitalID);
        List<PickList> GetDischargePickListByID(int PickListID);
        int CreateNewDischargeSummary(DischargeSummaryInfo dischargeSummaryInfo);
        long IsDischargeSummaryExists(int AdmitID, long HospitalID);
        List<AdmissionInfo> GetDischargeSummaryByHospital(long HospitalID);
        List<DischargeTestDetails> GetIPTestDetailsByAdmitID(int AdmitID, long HospitalID);
        AdmissionInfo UpdateClinicalDischargeStatus(bool isClinicalDischarge, int AdmitID, string CurrentDateTime, int DischargeType, long HospitalID, string remarks);
        List<DischargeSummaryInfo> GetDischargeSummatyByAdmitID(int AdmitID, long HospitalID);
        int UpdateDischargeSummary(DischargeSummaryInfo dischargeSummaryInfo);
        string GetTestResultByOrderAndTest(int OrderID, int TestID);
        AdmissionInfo UpdatePhysicalDischargeStatus(bool isPhysicalDischarge, int AdmitID, string CurrentDateTime, long HospitalID);
        int UpdateBedOutTimeByBedID(int BedID, string OutDate, string OutTime, int AdmitID, long HospitalID);
        List<IPDischargeTypeMaster> GetDischargeType();
        List<AdmissionInfo> GetDischagePatientDetailsByAdmitID(int AdmitID, long HospitalID);
        List<AdmissionInfo> GetDischageReprintPatientDeatils(long HospitalID, long ClinicID);//add new parameter home page ipdischarereprint
        List<AdmissionInfo> GetDischageReprintPatientDeatilsBySearch(string Search, long HospitalID, long ClinicID); //add new parameter search page ipdischarereprint
        List<AdmissionInfo> CheckBabyAdmitExists(int AdmitID, long HospitalID);

    }
}
