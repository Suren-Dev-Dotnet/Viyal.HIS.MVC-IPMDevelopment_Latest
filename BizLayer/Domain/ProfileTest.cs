using System;
using System.Collections.Generic;
using System.Text;

namespace BizLayer.Domain
{
    public class ProfileTest
    {
        public int LIS_Transid { get; set; }
        public int LIS_ProfileID { get; set; }
        public int LIS_TestID { get; set; }
        public int LIS_DISPLAYORDER { get; set; }
        public bool LIS_isProfileparameteractive { get; set; }
        public string LIS_ProfileCreatDt { get; set; }
        public string LIS_ProfileModifiedDt { get; set; }
        public int LIS_CreateUser { get; set; }
        public int LIS_ModUser { get; set; }
        public decimal LIS_TestRatioAmtCommon { get; set; }
        public decimal LIS_TestRatioAmtRefDr { get; set; }
        public decimal LIS_TestRatioAmtRefLab { get; set; }
        public decimal LIS_TestRatioAmtSPL { get; set; }
        public string LIS_ProfileActiveFrom { get; set; }
        public string LIS_LocationID { get; set; }
        public long HospitalID { get; set; }
    }
}
