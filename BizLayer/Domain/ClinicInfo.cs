using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BizLayer.Domain
{
    public class ClinicInfo
    {
        public int ClinicID { get; set; }
        public string? ClinicName { get; set; }

        public string? GrouperClinicType { get; set; }
        public string? BillingClinicType { get; set; }

    }


    public class ClinicInfoQueue
    {
        public int ClinicID { get; set; }
        public string? ClinicName { get; set; }
        public int HospitalID { get; set; }
        public string? GrouperClinicType { get; set; }
        public string? BillingClinicType { get; set; }

    }
}
