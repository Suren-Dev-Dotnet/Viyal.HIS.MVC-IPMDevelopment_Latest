using System;
using System.Collections.Generic;
using System.Text;

namespace BizLayer.Domain
{
    public class ServicePackage
    {
        public int PackageID { get; set; }
        public string PackageName { get; set; }
        public string SampleRunAt { get; set; }
        public decimal HospitalRate { get; set; }
        public decimal OPRate { get; set; }
        public bool IsActive { get; set; }
        public string PackageDiscountType { get; set; }
        public decimal PackageDiscountAmt { get; set; }
        public decimal PackageAdjustedAmt { get; set; }
        public decimal PackageTotalAmt { get; set; }
        public decimal IPRate { get; set; }
        public string OPPackageDiscountType { get; set; }
        public decimal OPPackageDiscountAmt { get; set; }
        public decimal OPPackageAdjustedAmt { get; set; }
        public decimal OPPackageTotalAmt { get; set; }
    }
}
