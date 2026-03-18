using System;
using System.Collections.Generic;
using System.Text;

namespace BizLayer.Domain
{
    public class TestParameter
    {
        public long TestId { get; set; }
        public string TestOrderId { get; set; }
        public string TestName { get; set; }
        public string TestShortCode { get; set; }
        public string TestAliasNames { get; set; }
        public int DeptType { get; set; }
        public string Methodology { get; set; }
        public int Sampletype { get; set; }
        public int ContainerType { get; set; }
        public int TestType { get; set; }
        public int RequiredVolume { get; set; }
        public string Format { get; set; }
        public bool IsParameter { get; set; }
        public bool IsInterface { get; set; }
        public bool IsProfile { get; set; }
        public int ProfileID { get; set; }
        public bool IsPackage { get; set; }
        public int PackageID { get; set; }
        public bool IsCalculated { get; set; }
        public bool TestActive { get; set; }
        public string CreateDT { get; set; }
        public string LocationsID { get; set; }
        public long ServiceId { get; set; }
        public string MSERVICESCODE { get; set; }
        public string HospitalID { get; set; }
        public string Radio_Modality { get; set; }
        public bool StaticTestID { get; set; }
        public bool PrefixedTest { get; set; }
        public string Gender { get; set; }
        public bool Hemoflag { get; set; }
        public bool QTY_Enable { get; set; }
        public bool RATE_Enable { get; set; }
        public int Outsourcelab_id { get; set; }
        public bool Outsource_flag { get; set; }
        public string Period { get; set; }
        public bool Is_Micro { get; set; }
        public decimal RefDrRate { get; set; }
        public decimal PerformDrRate { get; set; }
        public decimal HospitalRate { get; set; }
        public bool Printflag { get; set; }
        public bool INVESTIGATIONFLAG { get; set; }
        public string Comments { get; set; }
        public string Centerflag { get; set; }
        public string Processingdays { get; set; }
        public string HSN_CODE_NUMBER { get; set; }
        public string EffectiveDatetime { get; set; }
        public string TestProperty { get; set; }
        public string TestUom { get; set; }
        public string RequiredVolumeUom { get; set; }
        public string ContainerColor { get; set; }
        public string SampleRunAt { get; set; }
        public ProfileTest[] profileTests { get; set; }
        public int FormulaId { get; set; }
        public int LIS_DISPLAYORDER { get; set; }
        public decimal OPRate { get; set; }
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
