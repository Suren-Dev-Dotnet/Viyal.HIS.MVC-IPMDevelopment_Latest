using System;
using System.Collections.Generic;
using System.Text;

namespace BizLayer.Domain
{
    public class PackageTest
    {
        public int LIS_Transid { get; set; }
        public int LIS_PackageID { get; set; }
        public int LIS_TestID { get; set; }
        public int LIS_DISPLAYORDER { get; set; }
        public bool LIS_isPackageactive { get; set; }
        public string LIS_PackageCreatDt { get; set; }
        public string LIS_PackageModifiedDt { get; set; }
        public int LIS_CreateUser { get; set; }
        public int LIS_ModUser { get; set; }
        public decimal LIS_TestRatioAmtCommon { get; set; }
        public decimal LIS_TestRatioAmtRefDr { get; set; }
        public decimal LIS_TestRatioAmtRefLab { get; set; }
        public decimal LIS_TestRatioAmtSPL { get; set; }
        public string LIS_ProfileActiveFrom { get; set; }
        public string LIS_LocationID { get; set; }
        public long HospitalID { get; set; }
        public decimal OPRate { get; set; }
        public decimal IPRate { get; set; }
        public string PackageDiscountType { get; set; }
        public decimal PackageDiscountAmt { get; set; }
        public decimal PackageAdjustedAmt { get; set; }
        public decimal PackageTotalAmt { get; set; }
        public string OPPackageDiscountType { get; set; }
        public decimal OPPackageDiscountAmt { get; set; }
        public decimal OPPackageAdjustedAmt { get; set; }
        public decimal OPPackageTotalAmt { get; set; }
    }
}
