using System;
using System.Collections.Generic;
using System.Text;

namespace BizLayer.Domain
{
    public class IPBedResolveDetails
    {
        public long HIS_IP_BEDTRANSID { get; set; }
        public int HIS_IP_ADMITID { get; set; }
        public int HIS_IP_BEDID { get; set; }
        public string ?HIS_IP_BED_DATE { get; set; }
        public string HIS_IP_BED_TIME { get; set; }
        public decimal HIS_IP_BED_AMOUNT { get; set; }
        public int HIS_IP_BED_MOVEMENTID { get; set; }
        public bool IsActive { get; set; }
        public int CREATEDUSER { get; set; }
        public string CREATEDDATETIME { get; set; }
        public int MODIFIEDUSER { get; set; }
        public string MODIFIEDDATETIME { get; set; }
        public string Comments { get; set; }
        public long HospitalID { get; set; }
        public TimeSpan ResolveBedTime { get; set; }

        public string HIS_M_BEDDESC { get; set; }
        public string HIS_IP_BED_INDATE { get; set; }
        public string HIS_IP_BED_OUTDATE { get; set; }
        public long BedDays { get; set; }
        public bool IsBedCalc { get; set; }
        public string AdmissionID { get; set; }
    }
}
