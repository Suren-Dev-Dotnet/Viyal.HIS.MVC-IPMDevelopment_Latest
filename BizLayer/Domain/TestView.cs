using System;
using System.Collections.Generic;
using System.Text;

namespace BizLayer.Domain
{
    public class TestView
    {
        public string TestName { get; set; }
        public string TestShortCode { get; set; }
        public string TestAliasNames { get; set; }
        public int DeptType { get; set; }
        public int Sampletype { get; set; }
        public int ContainerType { get; set; }
        public int TestType { get; set; }
        public string Gender { get; set; }
        public int RequiredVolume { get; set; }
        public bool IsCalculated { get; set; }
        public bool TestActive { get; set; }
        public long ServiceId { get; set; }
        public bool QTY_Enable { get; set; }
        public bool RATE_Enable { get; set; }
        public int Outsourcelab_id { get; set; }
        public string Period { get; set; }
        public string Processingdays { get; set; }
        public string TestProperty { get; set; }
        public string TestUom { get; set; }
        public string RequiredVolumeUom { get; set; }
        public string ContainerColor { get; set; }
        public string EffectiveDate { get; set; }
        public string EffesctiveTime { get; set; }
        public string SampleRunAt { get; set; }
        public decimal OPRate { get; set; }
        public decimal IPRate { get; set; }
        public string TestTypeString { get; set; }
        public string Samnple { get; set; }
        public string TubeName { get; set; }
        public int TestId { get; set; }
        public int ProcedureName { get; set; }
        public int TemplateID { get; set; }
        public string Radio_Modality { get; set; }
        public string ProcedureType { get; set; }
        public int LabID { get; set; }
        public string DepartmentName { get; set; }
        public int TestOrderId { get; set; }
        public ComboInfo[] ComboArray { get; set; }
        public int ProfileID { get; set; }
        public int PackageID { get; set; }
        public bool IsProfile { get; set; }
        public bool IsParameter { get; set; }
        public  bool IsPackage { get; set; }
        public int LIS_RID { get; set; }
        public string LIR_RESULTVALUE { get; set; }
        public string comments { get; set; }
        public string RefComments { get; set; }
        public string Lis_Samplename { get; set; }
        public string Lis_Tubename { get; set; }
        public string Status { get; set; }
        public string LIS_RESULT { get; set; }
        public string DoctorName { get; set; }
        public string CollectedDatetime { get; set; }
        public string ReportedDatetime { get; set; }
        public bool PrintFlag { get; set; }
        public string Centerflag { get; set; }
        public string TypeName { get; set; }
        public string LIS_VERIFYBY { get; set; }
        public string RESULTENTEREDBY { get; set; }
        public bool IsNABL { get; set; }
        public string Method { get; set; }
        public string BillingDatetime { get; set; }
        public string IsReported { get; set; }
        public int RESULT_VERIFIED { get; set; }
        public string CorporateTestRate { get; set; }
        public decimal GroupOPRate { get; set; }
        public decimal GroupIPRate { get; set; }
        public bool TestDisallow { get; set; }
        public bool PreDocRate { get; set; }
        public bool RefDocRate { get; set; }
        public decimal RefDoctorAmt { get; set; }
        public decimal PreDoctorAmt { get; set; }
        public decimal HospitalRate { get; set; }
        public bool IsDoctorOnly { get; set; }
        public int ServiceUom { get; set; }
        public decimal IPRefDoctorAmt { get; set; }
        public decimal IPPreDoctorAmt { get; set; }
        public decimal IPHospitalRate { get; set; }
        public bool IsInterface { get; set; }

        public int TestId_Unique { get; set; } //Ticekt no 432
        public string DepNamedknow { get; set; } //Ticekt no 432

    }
}
