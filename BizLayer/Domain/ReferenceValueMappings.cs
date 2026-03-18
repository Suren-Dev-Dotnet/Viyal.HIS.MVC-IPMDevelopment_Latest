using System;
using System.Collections.Generic;
using System.Text;

namespace BizLayer.Domain
{
   public class ReferenceValueMappings
    {
        public int LIS_TESTID { get; set; }
        public string TestName { get; set; }
        public string LIS_GENDER { get; set; }
        public string LIR_RESULTVALUE { get; set; }
        public bool IsActive { get; set; }
        public string Comments { get; set; }
        public int LIMM_ID { get; set; }
        public DateTime LIR_CREATEDDTTM { get; set; }
        public string LIR_CREATEDBY { get; set; }
        public string LIS_RID { get; set; }
        public string RefComments { get; set; }
        public string LIR_CONDITION1 { get; set; }
        public string LIR_VALUE1 { get; set; }
        public string LIR_AGEVALUE1 { get; set; }
        public string LIR_LOGIC1 { get; set; }
        public string LIR_CONDITION2 { get; set; }
        public string LIR_VALUE2 { get; set; }
        public string LIR_AGEVALUE2 { get; set; }
        public string LIR_REFFERENCENAME { get; set; }
        public string LIR_LocationID { get; set; }
        public string LIR_MINIMUM_VALUE_CONDITION { get; set; }
        public string LIR_MINIMUM_VALUE { get; set; }
        public string LIR_MAXIMUM_VALUE_CONDITION { get; set; }
        public string LIR_MAXIMUM_VALUE { get; set; }
        public string Abnormal_Result_Value { get; set; }
        public string Critical_Result_Value { get; set; }
        public string Highly_Critical_Result_Value { get; set; }
        public string Abnormal_Result_Percent_Value { get; set; }
        public string Critical_Result_Percent_Value { get; set; }
        public string Highly_Critical_Result_Percent_Value { get; set; }
        public string Abnormal_Result_Value_lower { get; set; }
        public string Critical_Result_Value_lower { get; set; }
        public string Highly_Critical_Result_Value_lower { get; set; }
        public string Critical_Result_Percent_Value_lower { get; set; }
        public string Highly_Critical_Result_Percent_Value_lower { get; set; }
        public string LIS_MachineName { get; set; }
        public string LowerComments { get; set; }
        public string HigherComments { get; set; }
        public string TestUom { get; set; } 
        public bool TestActive { get; set; }
        public bool IsProfile { get; set; }
        public bool IsPackage { get; set; }
        public int LIS_MMID { get; set; }
        public string IsLowerComments { get; set; }
    }
}
