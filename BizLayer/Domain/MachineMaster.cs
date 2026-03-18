using System;
using System.Collections.Generic;
using System.Text;

namespace BizLayer.Domain
{
    public class MachineMaster
    {
        public int RID { get; set; }
        public int LIS_MMID { get; set; }
        public string LIS_MachineName { get; set; }
        public string LIMM_COMMUNICATIONTYPE { get; set; }
        public string L_MultiLocation { get; set; }
        public int LIS_Depttypeid { get; set; }
        public string LIMM_CREATEDDTTM { get; set; }
        public string ModifiedDttime { get; set; }
        public string LIMM_CREATEDBY { get; set; }
        public int LIS_Ismactive { get; set; }
        public int UpdateFlg { get; set; }
        public int TransferFlg { get; set; }
        public string TransferDttm { get; set; }
        public bool IsActive { get; set; }
        public long HospitalID { get; set; }
        public string CreatedDttime { get; set; }
    }
}
