using System;
using System.Collections.Generic;
using System.Text;
using PharmacyBizLayer.Domain;
namespace PharmacyBizLayer.Interface
{
    public interface IDrugFreeSearchRepo
    {
        List<DrugFreeSearch> GetDrugSearchByFreeText(string SearchTearm, long HospitalID, string StoreName);
        List<DrugFreeSearch> GetStockTransferSearchByFreeText(string SearchTearm, long HospitalID, string StoreName);//Ticket no 425
        List<DrugInfo> GetCurrentStockByDrugCode(int DrugCode, long HospitalID, string StoreName,string GstType);
        List<DrugInfo> GetCurrentStockByDrugCodeAndBatch(int DrugCode, long HospitalID, string StoreName, string Batch, string GstType);
        List<string> GetPatientIDByFreeSearch(string SearchTearm);
        List<PatientInfo> GetPatDeatilsByPatID(string PatientID);
        List<PatientInfo> GetSearchPatDeatils();
        List<PatientInfo> GetSearchPatDeatilsBySearchTearm(string Search , string PatientType);
        List<DrugFreeSearch> GetDrugFromDrugMaster(string SearchTearm, long HospitalID);
        List<string> GetPatientIDBySearchTeram(string SearchTearm, long HospitalID);
        List<PatientInfo> GetNonHISPatinetDeatilsByPatID(string PatientID, long HospitalID,long ClinicID);
        List<PatientInfo> GetNonConnectedHISPatDeatils(string Fromdate,string Todate, long HospitalID);
        List<PatientInfo> GetNonConnectedHISPatDeatilsBySearch(string Fromdate, string Todate, long HospitalID, string SearchTearm,string PatientType);
        List<PatTreatmentHeader> GetTreatmentHeaderByPatientID(string PatinetID, long HospitalID);
        List<PatientDrugDeatils> GetPatientDrugDeatilsBySeqID(long PHeaderSeqID);
        List<PatientInfo> GetIPPatientDetails(long HospitalID, string SearchTearm);
        List<PatientInfo> GetIPPatientDetailsByPatID(string PatientID,long HospitalID,long ClinicID);
        List<DrugCalculation> DrugCalculation(int Qty, int DrugCode, long HospitalID, string StoreName, string Batch , bool Intent);
        //Sales Retrun
        List<DrugFreeSearch> GetDrugReturnSearchByFreeText(string SearchTearm, long HospitalID, string StoreName);
        List<DrugInfo> GetReturnCurrentStockByDrugCode(int DrugCode, long HospitalID, string StoreName, string GstType);
        List<DrugInfo> GetReturnCurrentStockByDrugCodeAndBatch(int DrugCode, long HospitalID, string StoreName, string Batch, string GstType);
        List<BillHoldInfo> GetBillHoldDeatilsBySeqID(long SeqID, decimal DiscountPre, string StoreName, long HospitalID);
    }
}
