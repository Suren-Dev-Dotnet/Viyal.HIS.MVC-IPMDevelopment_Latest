using System;
using System.Collections.Generic;
using System.Text;

namespace BizLayer.Domain
{
    public class CommonHISTest
    {
        public int SNO { get; set; }
        public long TestId { get; set; }
        public string TestName { get; set; }
        public string TestShortCode { get; set; }
        public string TestAliasNames { get; set; }
        public string DeptType { get; set; }
        public int Sampletype { get; set; }
        public int ContainerType { get; set; }
        public int TestType { get; set; }
        public string Format { get; set; }
        public bool IsParameter { get; set; }
        public bool IsInterface { get; set; }
        public bool IsProfile { get; set; }
        public int ProfileID { get; set; }
        public int IsPackage { get; set; }
        public int PackageID { get; set; }
        public bool IsCalculated { get; set; }
        public bool TestActive { get; set; }
        public string CreateDT { get; set; }
        public int CreatedBy { get; set; }
        public long ServiceId { get; set; }
        public long HospitalID { get; set; }
        public string Gender { get; set; }
        public bool QTY_Enable { get; set; }
        public bool RATE_Enable { get; set; }
        public bool Printflag { get; set; }
        public string TestProperty { get; set; }
        public string TestUom { get; set; }
        public string ContainerColor { get; set; }
        public bool Is_Micro { get; set; }
        public string Method { get; set; }
        public long LabID { get; set; }
        public string SampleRunAt { get; set; }
        public string EffectiveDatetime { get; set; }

        #region Test Parameter Rate
        public decimal TestRateCommon { get; set; }
        public string RateCommonCreatDt { get; set; }
        public bool Isactive { get; set; }
        public long CreatedUser { get; set; }
        public decimal OPRate { get; set; }
        #endregion
    }
}
