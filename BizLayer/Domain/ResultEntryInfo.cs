using System;
using System.Collections.Generic;
using System.Text;

namespace BizLayer.Domain
{
    public class ResultEntryInfo
    {
        public long TestId { get; set; }
        public string TestName { get; set; }
        public string TestAliasNames { get; set; }
        public string TestUom { get; set; }
        public string TestProperty { get; set; }
        public string DepartmentName { get; set; }
        public string DepNamedknow { get; set; }
        public string ResultValue { get; set; }
        public string Comments { get; set; }
        public string RefComments { get; set; }
        public string Gender { get; set; }
        public int LIS_ProfileID { get; set; }
        public bool IsProfile { get; set; }
        public string LIS_RESULT { get; set; }
        public string LIS_RESULT_PARAGRAPH { get; set; }
        public long OrderID { get; set; }
        public string PicklistId { get; set; }
        public long TestOrderId { get; set; }
        public string CollectedDatetime { get; set; }
        public string ReportedDatetime { get; set; }
        public bool PrintFlag { get; set; }
        public string Centerflag { get; set; }
        public bool IsCalculated { get; set; }
        public string LIS_VERIFYBY { get; set; }
        public string RESULTENTEREDBY { get; set; }
        public bool IsNABL { get; set; }
        public string MinValue { get; set; }
        public string MaxValue { get; set; }
        public string Method { get; set; }
        public string MachineName { get; set; }
        public string Lis_Samplename { get; set; }
        public string Lis_Tubename { get; set; }
        public int LIS_PackageID { get; set; }
        public bool IsPackage { get; set; }
        public string VisitID { get; set; }
        public string QRCodeImg { get; set; }
        public string IsLowerComments { get; set; }
        public string LowerComments { get; set; }
        public string LIS_VERIFYBY_Sign { get; set; }
        public string RESULTENTEREDBY_Sign { get; set; }
        public string BillingDatetime { get; set; }
        public string IsReported { get; set; }
        public int RESULT_VERIFIED { get; set; }
        public bool Document { get; set; }
        public string LIS_Testcomment { get; set; }
        public string GroupName { get; set; } // suren code add for company name 
        public int ServiceId { get; set; }
        public bool IsInterface { get; set; }
        public string ResultType { get; set; }
    }
}
