using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BizLayer.Domain
{
    public class PatientCategoryInfo
    {
        public long? SeqID { get; set; }
        public string? Code { get; set; }
        public string? Description { get; set; }
        public bool? IsActive { get; set; }
        public long? HospitalID { get; set; }
        public long? ClinicID { get; set; }
        public bool? ISCommon { get; set; }
        public string? CreatedBy { get; set; }
        public string? ModifiedBy { get; set; }
        public string? CreatedDatetime { get; set; }
        public string? ModifiedDatetime { get; set; }
        public string? CodeDescription { get; set; }
        public decimal? DiscountAmt { get; set; }
    }
}
