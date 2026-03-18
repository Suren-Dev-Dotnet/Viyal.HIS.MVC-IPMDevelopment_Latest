using System;
using System.Collections.Generic;
using System.Text;

namespace BizLayer.Domain
{
    public class LandingScreen
    {
        public long LIS_LSID { get; set; }
        public long LIS_ORDERID { get; set; }
        public string LIS_VISITID { get; set; }
        public int LIS_TOTALSAMPLE { get; set; }
        public int LIS_PENDINGSAMPLE { get; set; }
        public int LIS_COLLECTEDSAMPLE { get; set; }
        public int LIS_RECEIVEDSAMPLE { get; set; }
        public int LIS_REJECTEDSAMPLE { get; set; }
        public int LIS_RECOLLECTEDSAMPLE { get; set; }
        public int LIS_RESULTENTERD { get; set; }
        public int LIS_RESULTVERIFIED { get; set; }
        public int LIS_REPORTAUTHENTICATED { get; set; }
        public int LIS_REPORTPRINTED { get; set; }
        public long HospitalID { get; set; }
        public bool LIS_HistoFlag { get; set; }
        public bool HL7_Generated_Flag { get; set; }
        public bool LIS_Micro_Flag { get; set; }
        public string LIS_OtherLocationID { get; set; }
        public string HIS_CreatDt { get; set; }
        public int CreatedBy { get; set; }
        public string HIS_ModifyDt { get; set; }
        public int ModifiedBy { get; set; }
    }
}
