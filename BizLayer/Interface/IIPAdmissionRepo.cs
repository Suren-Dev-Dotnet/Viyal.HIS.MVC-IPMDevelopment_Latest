using System;
using System.Collections.Generic;
using System.Text;
using BizLayer.Domain;
namespace BizLayer.Interface
{
    public interface IIPAdmissionRepo
    {
        int CreateNewIpAdmissionByHospitalId(IPAdmission iPAdmission);
        int UpdateIpAdmissionByHospitalId(IPAdmission iPAdmission);
        int UpdateToInsuranceByAdmissionId(IPAdmission iPAdmission);
        List<IPAdmission> GetReasonForAdmissionByHospitalId(string Search, long HospitalID);
        List<BedMasterInfo> GetBedStatusIdByBedStatus(string BedStatus);
        int UpdateBedStatusByBedId(long bedStatusId, long BedId, long HospitalId);
        List<HolderReleationInfo> GetInsuranceHolderRelationship(long SeqID);
        List<IPAdmission> ChekPatientAdmitornot(string PatientId, long HospitalId);
        List<Patient> GetPatientVisitDate(long PatSeqID);
        int GetIPAdmissionIdByHospitalId(long HospitalID);
        int UpdateAdmitIdByHospitalId(int AdmissionId, long HospitalID);
        int CreateNewIPBedMovement(IPAdmission iPAdmission);
        int UpdateIPBedMovement(IPAdmission iPAdmission);
        List<IPAdmission> GetPrintAdmissionDetailsByAdmissionId(long AdmissionId, long HospitalID);
        List<IPPatAdmissionMain> GetBedListByBedStatusID(int BedStatusID, long AdmitID, long HospitalID);
        List<Patient> GetAdmittedFemalePatientIDbySearch(string Search, long Hospitalid, long ClinicID);
        List<HolderReleationInfo> GetHolderReleation();
        List<IPAdmission> CheckBedOccupiedOrNot(string AdmitDate, string AdmitTime, long bedId, long HospitalID);
        int ConvertIPAdmissionToCompany(IPAdmission iPAdmission);
        List<IPAdmission> GetNonCompanyIPPatient(string Search, long HospitalID, long ClinicID);// add new parameter for patient convert to company patient home page
        List<PatCompanyInfo> GetCompanyPatinetByHospital(long HospitalID, string Search, long ClinicID); // add new parameter for patient convert to direct patient home page
        List<PatCompanyInfo> GetCompanyPatByPatientID(long HospitalID, string PatientID,long ClinicID);
        int UpdateCompanyChangesByVisit(PatCompanyInfo patCompanyInfo);
        int ChangeCompanyOrderByVisit(string VisitID, int GroupId, int UserID);
        int ChangeCompanyByAdmitID(int AdmitID,bool IsCompany, int GroupID, long HospitalID);
        List<PatCompanyInfo> GetIPCompanyPatByPatientID(long HospitalID, string PatientID,long ClinicID);
        List<CompanyIPorder> GetCompanyIPorderByAdmitID(int AdmitID, long HospitalID);
        int UpdateCompanyIPorderDtlByAdmitID(CompanyIPorder companyIPorder,long HospitalID);
        List<IPSurgeonview> GetIPSurgeonView(string FromDate, string ToDate, long HospitalID, string Search, string PatType, int PageIndex, int PageSize);
        List<IPSurgeonview> GetPatientTypeDetailsByPatientID(string UHID);
        List<IPAdmission> CreateNewIpAdmissionByAdmissionID(string AdmissionID);


        List<IPMOPPatient> GetOPPatientDetails(string? startDate, string? endDate, long hospitalId,string FilterField,string FilterOperator,string FilterValue, string Search, string patientType, int pageNumber, int pageSize,
    string? sortColumn, string? sortOrder);



    }
}
