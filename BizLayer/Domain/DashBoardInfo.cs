using System;
using System.Collections.Generic;
using System.Text;

namespace BizLayer.Domain
{
 public  class DashBoardInfo
    {
        public  decimal OP_OrderTotal { get; set; }
        public  decimal IP_OrderTotal { get; set; }
        public decimal Ord_nettotal { get; set; }
        public decimal OP_PrevoiusDay_NetTotal { get; set; }
        public decimal OP_YEAR_NetTotal { get; set; }
        public decimal IP_Year_NetTotal { get; set; }
        public decimal IP_PrevoiusDay_NetTotal { get; set; }
        public decimal IP_Today_NetTotal { get; set; }
        public decimal IP_TotalOrder { get; set; }
        public int HIS_PatTypeCount { get; set; }
        public int HIS_PatType { get; set; }
        public int VisitTypeCount { get; set; }
        public string VisitType { get; set; }
        public int IPAdmissionYearCount { get; set; }
        public int IPAdmissionTodayCount { get; set; }
        public int IPAdmissionPreviousDayCount { get; set; }
        public int IPDischargeYearCount { get; set; }
        public int IPDischargeTodayCount { get; set; }
        public int IPDischargePreviousDayCount { get; set; }
        public int IPTotalBedCount { get; set; }
        public int IPBedCount { get; set; }
        public string HIS_STATUSDesc { get; set; }
        public decimal TotalRecviableAmount { get; set; }
        public decimal YearTotalRecviableAmount { get; set; }
        public decimal PreviousdayTotalRecviableAmount { get; set; }
        public decimal TodayTotalRecviableAmount { get; set; }
        public decimal HIS_OPIP_RecvdAmt { get; set; }
        public string CreateDate { get; set; }
        public int FromWeeKdays { get; set; }
        public int TotalActiveBed { get; set; }
        public int TotalOccupiedBeds { get; set; }
        public decimal CurrentStock { get; set; }
        public decimal PreviousDay_TotalCurrentStock { get; set; }
        public decimal Today_TotalCurrentStock { get; set; }
        public decimal TotalPurchaseAmount { get; set; }
        public decimal PreviousDay_TotalPurchaseAmount { get; set; }
        public decimal Today_TotalPurchaseAmount { get; set; }
        public decimal PharmacyRevenue { get; set; }
        public decimal PreviousDay_PharmacyRevenue { get; set; }
        public decimal Today_PharmacyRevenue { get; set; }
        public decimal OrderBedTotal { get; set; }
        //public Array[] Patientdates { get; set; }
    }
}
