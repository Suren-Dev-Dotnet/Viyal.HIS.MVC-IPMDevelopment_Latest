using BizLayer.Domain;
using System;
using System.Collections.Generic;
using System.Text;

namespace BizLayer.Interface
{
    public interface IDoctorPaymentRepo
    {
        List<DoctorAmtInfo> GetPerforamingDoctorAmt(string StartDate, string EndDate, long HospitalID, int PerfomaingDr);
        string GetPerforamingDoctorFromdate(long HospitalID, int PerfomaingDr, string Types);
        List<DoctorAmtInfo> GetAllDoctorAmt(string StartDate, string EndDate, long HospitalID, int PerfomaingDr);
        List<DoctorAmtInfo> GetRefDoctorAmt(string StartDate, string EndDate, long HospitalID, int PerfomaingDr);
        bool CreateNewDocPaymentHdr(DoctorPaymentHeadr doctorPaymentHeadr);
        int CreateNewPaymentDtl(DoctorPaymentDtl doctorPaymentDtl);
        List<DoctorPaymentHeadr> GetDoctorPaymentHdrByDrID(long HospitalID, int PerfomaingDr);
        List<DoctorPaymentHeadr> GetAllDoctorPaymentHdrByDrID(long HospitalID, int PerfomaingDr);
        List<DoctorPaymentHeadr> GetDoctorPaymentHdrByVocID(int VocID);
        List<DoctorMaster> SearchAllDoctorByHospitlID(string Search, long Hospitalid);
        List<DoctorPaymentHeadr> GetAllDoctorPaymentHdrByHospital(long HospitalID);
        List<DoctorAmtInfo> GetPerforamingDoctorAmtByDate(string StartDate, string EndDate, long HospitalID);
        List<DoctorAmtInfo> GetPerforamingDoctorAmtByDoctID(string StartDate, string EndDate, long HospitalID, int PerfomaingDr);
    }
}
