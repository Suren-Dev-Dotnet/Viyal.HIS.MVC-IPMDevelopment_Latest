using BizLayer.Domain;
using System;
using System.Collections.Generic;
using System.Data;
using System.Text;

namespace BizLayer.Interface
{
    public interface IOPCollectionRepo
    {
        DataTable Get_AllPatient_CollectionReport(string StartDate, string EndDate, long HospitalID, string PatientType, string User, long ClinicID);
        DataTable Get_AllPatient_DueCollectionReport(string StartDate, string EndDate, long HospitalID, string PatientType, string User, long ClinicID);
        DataTable Get_AllPatient_RefundCollectionReport(string StartDate, string EndDate, long HospitalID, string PatientType, string User, long ClinicID);
        List<OPCollectionReport> GetUserCollectionDeatilsByUserId(string StartDate, string EndDate, long HospitalID, string PatientType, string User, long ClinicID);
        List<OPCollectionReport> GetUserDueDeatilsByUserId(string StartDate, string EndDate, long HospitalID, string PatientType, string User, long ClinicID);
        List<OPCollectionReport> GetUserRefundDeatilsByUserId(string StartDate, string EndDate, long HospitalID, string PatientType, string User, long ClinicID);
        List<OPCollectionReport> GetDoctorDeatilsByUserId(string StartDate, string EndDate, long HospitalID, string PatientType, string User, long ClinicID);
        List<OPCollectionReport> GetReferralDueDeatilsByUserId(string StartDate, string EndDate, long HospitalID, string PatientType, string User, long ClinicID);
        List<OPCollectionReport> GetReferralRefundDeatilsByUserId(string StartDate, string EndDate, long HospitalID, string PatientType, string User, long ClinicID);
        List<OPCollectionReport> GetReferralCurrentDueDeatilsByUserId(string StartDate, string EndDate, long HospitalID, string PatientType, string User, long ClinicID);
        List<Login> GetUserListByHospitalId(long HospitalId, long ClinicID);
        int FromTimePinclick(OrderScreenPin orderScreenPin);
        int ToTimePinclick(OrderScreenPin orderScreenPin);
        List<OrderScreenPin> GetPinFromToTime(long UserId);
        List<IPCollectionReport> Get_AllIP_CollectionReport(string StartDate, string EndDate, long HospitalID, string PatientType, string User);
        DataTable GetAllPatientStudyWiseReport(string StartDate, string EndDate, long HospitalID, string PatientType, string User, long ClinicID);
        List<DepartmentMaster> GetDepartmentWiseReport(long HospitalId);
    }
}
