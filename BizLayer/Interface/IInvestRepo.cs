using System;
using System.Collections.Generic;
using System.Data;
using System.Text;
using System.Threading.Tasks;
using BizLayer.Domain;
namespace BizLayer.Interface
{
    public interface IInvestRepo
    {
        List<InvestigationMaster> GetAllInvestigation(string IsConnectedHIS,long HospitalId);
        bool CreateNewInvestigation(InvestigationMaster investigationMaster,string IsConnectedHIS);
        string GetRates(long Investid,string IsConnectedHIS);
        List<string> GetDocDepartmentSearch(string Search, string IsConnectedHIS);
        List<string> GetRefDocSearch(string Search,string IsConnectedHIS);
        int IsPicNameExists(string PicName,long Hospitalid);
        bool IsInvestigationExists(long InvPickId, long InvestigationId);
        int CreateNewPickListDetails(InvestPickHeader deatils);
        bool CreateNewPickListHeader(InvestPickHeader header);
        List<DepartmentMaster> GetAllDepartment(string IsConnectedHIS);
        List<DoctorMaster> GetAllDoctors(string IsConnectedHIS);
        List<InvestigationMaster> GetAllInvestigationByDefault(string DefaultValue,long HospitalId);
        List<InvestigationMaster> GetHISInvestigationByDefault(string DefaultValue,long HospitalID);
        List<InvestigationMaster> GetAllHISInvestigationByDefault(string DefaultValue);
        int GetDepartmentid(int doctorid);
        int CreateNewLetter(Letter deatils);
        int CreateNewVisit(PatientRegistration deatils);
        long GetPatSeqid(string Patientid,long HospitalID);
        long IsPatInvVisitIDExists(string VisitId);
        int UpdatePatInvHeader(PatientInvestHeader InvHeader, string IsHISPatient, string HISVisitid, int HISDocid, int HISDeptid, string HISPatid,bool HISOrderInsert,out string OrderStatus);
        bool CreateNewPatInvHeader(PatientInvestHeader InvestHeader,string IsHISPatient,string HISVisitid,int HISDocid,int HISDeptid,string HISPatid, bool HISOrderInsert,out string OrderStatus);
        int DeletePatInvDtl(long SeqID);
        int CreateNewPatInvDtl(PatientInvestDetails details, string IsHISPatient, string HISVisitid, int HISDocid, int HISDeptid, string HISPatid,int Orderlistid,bool IsVerified);
        List<OldInvestigationView> GetInvestigationViewByID(long SeqID,string IsHISPatient);
        long GetInvHeaderSeqid(long Patseqid);
        List<PatientInvestHeader> GetInvestigationByPatid(long PatSeqid);
        List<PatientInvestDetails> GetInvestDetailsByPatid(long PatSeqid,string IsHISPatient);
        List<PatientInvestHeader> GetInvestigationByVisitid(string Visitid);
        List<PatientInvestDetails> GetInvestDetailsByVisitid(string Visitid,string IsHISPatient);
        decimal GetTotalOrderAmt(string Visitid);
        DataTable GetHISConfigDetails();
        bool UpdateConfigDetails(int orderid, int invoiceid);
        bool CreateNewDepartment(DepartmentMaster departmentMaster);
        decimal GetPackageHeaderAmt(long Packageid);
        int IsHISPicNameExists(string PicName, long HospitalID);
        bool IsHISInvestigationExists(long InvPickId, long InvestigationId);
        int CreateNewHISPickListDetails(HISPackageHeader deatils);
        long CreateNewHISPickListHeader(HISPackageHeader header,long HospitalID);
        List<int> GetOrderids(long Patseqid);
        List<HISProfile> GetProfilelist(int Orderid, int Profileid, int Packageid, long Investid);
        List<PatientInvestDetails> GetProfileDetailsPrint(int Profileid,int Orderid);
        List<PatientInvestDetails> GetPackageDetailsPrint(int Packageid, int Orderid);
        List<InvestigationMaster> GetInvestigationByName(string InvestName);
        DataSet GetOldInvestigation(long PatSeqid, string Visitid);
        List<PatientInvestView> GetLastPatientInvestHeader(string Patientid);
        List<PatientInvestDetails> GetPatInvestDetailsByID(long HeaderSeqId);
        int IsAlreadyInvestExists(long PatientID, string VisitID);
        int IsAlreadyNotVerifyInvest(long PatientID, string VisitID);
        long IsPatInvOrderExists(long Invheaderid, long Invdetailid);
        bool IsInvestigationActive(long InvestigationId);
    }
}
