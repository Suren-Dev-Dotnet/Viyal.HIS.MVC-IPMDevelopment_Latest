using System;
using System.Collections.Generic;
using System.Text;

namespace BizLayer.Domain
{
    public class VitalsView
    {
        public long VitlasSeqId { get; set; }
        public string VisitId { get; set; }
        public string PatientID { get; set; }
        public int DoctorId { get; set; }
        public decimal? Weight { get; set; }
        public decimal? Height { get; set; }
        public decimal? BPSystolic { get; set; }
        public decimal? BPDiastolic { get; set; }
        public decimal? Pulse { get; set; }
        public decimal? Respiration { get; set; }
        public decimal? Temperature { get; set; }
        public decimal? OxygenSaturation { get; set; }
        public decimal? BMI { get; set; }
        public decimal? BloodSugar { get; set; }
        public string Notes { get; set; }
        public string CreatedUser { get; set; }
        public DateTime CreayedDate { get; set; }
        public string ModifiedUser { get; set; }
        public string ModifiedDate { get; set; }
        public bool IsVerfied { get; set; }
        public string VitalDate { get; set; }
    }
}
