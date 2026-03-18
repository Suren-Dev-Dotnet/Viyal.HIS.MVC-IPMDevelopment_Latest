using System;
using System.Collections.Generic;
using System.Text;
using BizLayer.Domain;

namespace BizLayer.Interface
{
    public interface IPatientAppointmentRepo
    {
        int CreateNewAppinntment(PatientAppointment patientAppointment);
        string GetStartDateBySlotID(long SlotID);
        bool IsCheckSlot(long SlotId);
        int UpdateBookingStatusBySlotID(long SlotID);
        List<AppointmentHistory> GetAppointHistoryByDoctorID(long DoctorID, long HospitalID);
        List<AppointmentHistory> GetAppointmenttHistoryByPatMobNo(long MobileNo);
      
        string DoctorNameByID(long SeqID);
        List<AppointmentHistory> UpCommingDoctorAppointment(long DoctorID, long HospitalID, string StartDate);
        List<AppointmentHistory> PastDoctorAppointment(long DoctorID, long HospitalID, string StartDate);
        List<AppointmentHistory> PastPatientAppointment(long MobileNo, string StartDate);
        List<AppointmentHistory> UpCommingPatientAppointment(long MobileNo, string StartDate);
        List<AppointmentHistory> DirectDoctorAppointment(long DoctorID, long HospitalID);
        List<AppointmentHistory> DirectPatientAppointment(long MobileNo);
       

        #region Habib
       
        int UpdateVisitIDInPayment(string VisitID, long SeqId);
        #endregion
    }
}
