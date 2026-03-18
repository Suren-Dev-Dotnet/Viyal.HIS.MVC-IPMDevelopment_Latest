using System;
using System.Collections.Generic;
using System.Text;

namespace BizLayer.Domain
{
    public class BedDetailsView
    {
        public string HIS_IP_BEDID { get; set; }
        public decimal HIS_M_NursCharge_Rate { get; set; }
        public string INDATE { get; set; }
        public TimeSpan HIS_IP_BED_INTIME { get; set; }
        public string OUTDATE { get; set; }
        public TimeSpan HIS_IP_BED_OUT_TIME { get; set; }
        public TimeSpan UI_OUT_TIME { get; set; }
        public TimeSpan Trans_Out_Time { get; set; }
        public string  TransDate_LoG { get; set; }
        public int Admitted_Days { get; set; }
        public string HIS_M_BedCategoryName { get; set; }
        public long HIS_M_BedCategoryID { get; set; }
        public decimal HIS_M_Category_Rate { get; set; }
        public long BedId { get; set; }
        public string Totalhours { get; set; }
        public string InTime { get; set; }
        public string OutTime { get; set; }
        public string UI_Outtime { get; set; }
        public string BedComments { get; set; }
        public string HIS_M_BEDDESC { get; set; }
        public string HIS_M_BEDWardName { get; set; }
        public int HIS_IP_BEDTRANSID { get; set; }
        public string HIS_IP_MOVEMENT_TYPE { get; set; }
        public int GraceTime { get; set; }
        public int BedAmount { get; set; }
        public int NoofBedDays { get; set; }
    }
}
