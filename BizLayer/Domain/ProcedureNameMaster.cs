using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BizLayer.Domain
{
    public class ProcedureNameMaster
    {
        public int SeqId { get; set; }
        public string? ProcedureName { get; set; }
        public int CreatedBy { get; set; }
        public string? CreatedDatetime { get; set; }
        public int ModifiedBy { get; set; }
        public string? ModifiedDatetime { get; set; }
        public int ClinicId { get; set; }
        public int HospitalId { get; set; }
        public bool? IsActive { get; set; }
    }
}
