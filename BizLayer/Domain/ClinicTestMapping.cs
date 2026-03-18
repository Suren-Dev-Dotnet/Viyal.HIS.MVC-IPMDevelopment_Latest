using System;
using System.Collections.Generic;
using System.Text;

namespace BizLayer.Domain
{
    public class ClinicTestMapping
    {
        public long SeqId { get; set; }
        public long TestId { get; set; }
        public decimal GroupOPRate { get; set; }
        public decimal GroupIPRate { get; set; }
        public bool TestDisallow { get; set; }
        public int CreatedBy { get; set; }
        public string? CreatedDatetime { get; set; }
        public int ModifiedBy { get; set; }
        public string? ModifiedDatetime { get; set; }
        public bool IsActive { get; set; }
        public long ClinicID { get;set; }
        public long HospitalID { get; set; }
        #region Other variables
        public string? Operator { get; set; }
        public decimal Percentage { get; set; }
        public string? OPIP { get; set; }
        #endregion
    }
}
