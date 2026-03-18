using System;
using System.Collections.Generic;
using System.Text;
using PharmacyBizLayer.Domain;

namespace PharmacyBizLayer.Interface
{
    public interface IDueCollectionRepo
    {
        List<DuePatient> GetDuePatientsByHospital(long HospitalID, string Flag, long ClinicID, string FromDate, string ToDate);
        List<DuePatient> GetDuePatientsByHospital(long HospitalID, string SearchTerm, string Flag, long ClinicID, string FromDate, string ToDate);
        List<DueBills> GetDueBillByPatinetID(string PatientID, long HospitalID, long ClinicID);
        int UpdateDueCollection(int BillNo, decimal CashAmount, decimal PendingAmt);
        int CreateDueCollection(DueCollectionInfo dueCollectionInfo);
        List<DueCollectionReport> GetDueCollectionByDate(string StartDt, string EndDt, long HospitalID, string StoreName, long ClinicID);
        List<DueBills> GetDueBillByPatinetIDByPaymentMode(string PatientID, long HospitalID,long ClinicID, string PH_CSH_PAYMENTMODE);
        List<DueBills> GetDueBillByPatinetName(string PatientName, long HospitalID,long ClinicID, string PH_CSH_PAYMENTMODE);
    }
}
