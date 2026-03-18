using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BizLayer.Domain
{
    public class IPMDischargeRequest
    {
        public string AdmissionID { get; set; }

        public string Timezoneid { get; set; }

        public bool isClinicalDischarge { get; set; }

        public bool isPhysicalDischarge { get; set; }

        public int ClinicalDischargeType { get; set; }

        public string? ClinicalRemarks { get; set; }

        public long HospitalId { get; set; }

        public bool IsDischargeFinalized { get; set; }
    }
}
