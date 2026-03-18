using System;
using System.Collections.Generic;
using System.Text;

namespace BizLayer.Domain
{
    public class VitalsDetails
    {
        public long VitalsDtlSeqId { get; set; }
        public long VitalSeqId { get; set; }
        public decimal? Weight { get; set; }
        public decimal? Height { get; set; }
        public decimal? BPSystolic { get; set; }
        public decimal? BPDiastolic { get; set; }
        public decimal? Pulse { get; set; }
        public decimal? Respiration { get; set; }
        public decimal? Temperature  { get; set; }
        public decimal? OxygenSaturation { get; set; }
        public decimal? BMI { get; set; }
        public decimal? BloodSugar { get; set; }
        public string Notes { get; set; }
        public string CreatedUser { get; set; }
        public string CreatedDate { get; set; }
        public string ModifiedUser { get; set; }
        public string ModifiedDate { get; set; }
        public bool IsVerfied { get; set; }
    }
}
