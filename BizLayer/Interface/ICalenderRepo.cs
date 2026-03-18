using BizLayer.Domain;
using System;
using System.Collections.Generic;
using System.Text;

namespace BizLayer.Interface
{
    public interface ICalenderRepo
    {
        List<AppointmentHistory> GetAppointHistoryByDoctorID(long DoctorID, long HospitalID);
    }
}
