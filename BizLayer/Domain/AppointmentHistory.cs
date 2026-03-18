using System;
using System.Collections.Generic;
using System.Text;

namespace BizLayer.Domain
{
    public class AppointmentHistory
    {
        public long SeqID { get; set; }
        public string Name { get; set; }
        public string OthersName { get; set; }
        public string Startime { get; set; }
        public string HospitalName { get; set; }
        public string DoctorName { get; set; }
        public string Date { get; set; }
        public string ConsultationType { get; set; }
        public string StatusText { get; set; }
        public string CallDuration { get; set; }
        public bool IsAppointmentEnd { get; set; }
        public int Status { get; set; }
        public long MobileNo { get; set; }
        public long DoctorID { get; set; }
        public string VisitID { get; set; }
        public string Save { get; set; }
        public string SaveAndVerify { get; set; }
        public string StatusColour { get; set; }
        public string StartDatetime { get; set; }
        public string EndDatetime { get; set; }
    }
}
