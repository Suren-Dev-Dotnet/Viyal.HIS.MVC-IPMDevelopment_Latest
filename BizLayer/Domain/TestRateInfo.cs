using System;
using System.Collections.Generic;
using System.Text;

namespace BizLayer.Domain
{
    public class TestRateInfo
    {
        public long TestId { get; set; }
        public decimal TestRateCommon { get; set; }
        public decimal TestRateRefLab { get; set; }
        public decimal TestRateRefDr { get; set; }
        public decimal TestRateSPL { get; set; }
        public string RateCommonCreatDt { get; set; }
        public string RateRefLabCreateDt { get; set; }
        public string RateRefDrCreateDt { get; set; }
        public string RateRefSPLCreateDt { get; set; }
        public bool Isactive { get; set; }
        public int CreatedUser { get; set; }
        public int ModUser { get; set; }
        public string TestParameterActiveFrom { get; set; }
        public string LocationID { get; set; }
        public string MSERVICESCODE { get; set; }
        public string Mainlocationid { get; set; }
        public long ServiceId { get; set; }
        public long HospitalID { get; set; }
        public decimal OPRate { get; set; }
        public decimal IPRate { get; set; }
        public decimal RefDoctorAmt { get; set; }
        public decimal PreDoctorAmt { get; set; }
        public decimal HospitalRate { get; set; }
    }
}
