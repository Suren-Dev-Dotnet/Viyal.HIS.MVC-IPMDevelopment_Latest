using System;
using System.Collections.Generic;
using System.Text;

namespace BizLayer.Domain
{
    public class CommonHISInvestigation
    {
        public long TestId { get; set; }
        public string TestName { get; set; }
        public string TestShortCode { get; set; }
        public string TestAliasNames { get; set; }
        public int DeptType { get; set; }
        public int Sampletype { get; set; }
        public int ContainerType { get; set; }
        public int TestType { get; set; }
        public int Format { get; set; }
        public bool IsParameter { get; set; }
        public bool IsInterface { get; set; }
        public bool IsProfile { get; set; }
        public int ProfileID { get; set; }
        public bool IsPackage { get; set; }
        public int PackageID { get; set; }
        public bool TestActive { get; set; }
        public string CreateDT { get; set; }
        public long ServiceId { get; set; }
        public string MSERVICESCODE { get; set; }
        public long HospitalID { get; set; }
        public bool QTY_Enable { get; set; }
        public bool RATE_Enable { get; set; }

        #region Test Parameter Rate
        public decimal TestRateCommon { get; set; }
        public string RateCommonCreatDt { get; set; }
        public bool Isactive { get; set; }
        public long CreatedUser { get; set; }
        #endregion
    }
}
