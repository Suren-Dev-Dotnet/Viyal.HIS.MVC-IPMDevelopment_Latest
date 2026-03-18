using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BizLayer.Domain
{
    public class Grouperclinic
    {
        public int SeqID { get; set; }

        public int GrouperID { get; set; }

        public int BillingClinicID { get; set; }

        public bool IsActive { get; set; }

        public int HospitalID { get; set; }

        public string? CreateDateTime { get; set; }

        public int? CreatedBy { get; set; }

        public string? ModifiedDateTime { get; set; }

        public int ModifiedBy { get; set; }
    }
}
