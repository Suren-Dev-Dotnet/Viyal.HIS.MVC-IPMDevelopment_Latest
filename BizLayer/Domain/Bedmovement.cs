using System;
using System.Collections.Generic;
using System.Text;

namespace BizLayer.Domain
{
    public class Bedmovement
    {
        public int HIS_IP_BEDTRANSID { get; set; }
        public int HIS_IP_ADMITID { get; set; }
        public int HIS_IP_BEDID { get; set; }
        public string HIS_IP_BED_INDATE { get; set; }
        public string HIS_IP_BED_INTIME { get; set; }
        public string HIS_IP_BED_OUTDATE { get; set; }
        public bool HIS_IP_BED_PRIMARY { get; set; }
        public string HIS_IP_BED_OUT_TIME { get; set; }
        public string HIS_IP_BED_STAY_TIME { get; set; }
        public int HIS_IP_BED_SECOND_BEDID { get; set; }
        public string HIS_IP_TRANSFER_USERCODE { get; set; }
        public string HIS_IP_TRANSACT_DTTIME { get; set; }
        public bool HIS_IP_IS_BEDMOVEMENT_Active { get; set; }
        public string HIS_IP_CREATEDDATETIME { get; set; }
        public int HIS_IP_CREATEDUSER { get; set; }
        public string HIS_IP_MODIFIEDDATETIME { get; set; }
        public int HIS_IP_MODIFIEDUSER { get; set; }
        public long HospitalID { get; set; }
        public string Comments { get; set; }
        public string HIS_IP_MOVEMENT_TYPE { get; set; }
    }
}
