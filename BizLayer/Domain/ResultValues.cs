using System;
using System.Collections.Generic;
using System.Text;

namespace BizLayer.Domain
{
    public class ResultValues
    {
        public long LIS_NID { get; set; }
        public long LIS_ORDERID { get; set; }
        public long LIS_TESTID { get; set; }
        public int LIS_PROFILEID { get; set; }
        public int LIS_PACKAGEID { get; set; }
        public string LIS_RESULT_PARAGRAPH { get; set; }
        public string LIS_RESULT { get; set; }
        public string LIS_REMARKS { get; set; }
        public string LIS_MACHINEVALUE { get; set; }
        public string LIS_MACHINEVALUE1 { get; set; }
        public string LIS_MACHINEVALUE2 { get; set; }
        public int LMM_ID { get; set; }
        public string LIS_MAXVALUE { get; set; }
        public string LIS_MINVALUE { get; set; }
        public string LIR_AGEVALUE { get; set; }
        public int LIS_AGE { get; set; }
        public string LIS_AGETYPE { get; set; }
        public string LIS_GENDER { get; set; }
        public string LIS_UNITS { get; set; }
        public string LIS_REFRANGE { get; set; }
        public int LIS_CREATEBY { get; set; }
        public string CREATEDDTTM { get; set; }
        public int LIS_MODIFYBY { get; set; }
        public string MODIFYDTTM { get; set; }
        public int RESULTENTERED { get; set; }
        public string RESULTENTERED_DATETIME { get; set; }
        public int RESULTENTEREDBY { get; set; }
        public int RESULT_VERIFIED { get; set; }
        public string Lis_Result_Range { get; set; }
        public string LIS_VERIFYDTTM { get; set; }
        public int LIS_VERIFYBY { get; set; }
        public int LIS_AUTHBY { get; set; }
        public string LIS_AUTHDTTM { get; set; }
        public long HospitalID { get; set; }
        public string LIS_Testcomment { get; set; }
        public int LIS_RID { get; set; }
        public string LIS_Result_value_remarks { get; set; }
        public string Ref_comments { get; set; }
        public string LIS_ICMR_RegNo { get; set; }
        public string LIS_SRF_ID { get; set; }
        public string LIS_PicklistID { get; set; }
        public  string MethodName { get; set; }
        public string MachineName { get; set; }
        public string IsReported { get; set; } 
        public bool IsEdited { get; set; }
    }
}
