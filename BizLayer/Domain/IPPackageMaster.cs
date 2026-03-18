using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BizLayer.Domain
{
    public class IPPackageMaster
    {

        public int SeqId { get; set; }
        public int PackageNameseqId { get; set; }
        public int PackageCodeSeqId { get; set; }
        public int ProcedureSeqId { get; set; }
        public int ProcedureCodeSeqId { get; set; }
        public decimal Price { get; set; }
        public int SepicaltyId { get; set; }
        public int GroupTypeId { get; set; }
        public int GroupNameSeqId { get; set; }
        public int ReasonAdmissionID { get; set; }
        public int StayDays { get; set; }
        public bool DrugPackageInclude { get; set; }
        public decimal DrugPackageValue { get; set; }
        public decimal Discount { get; set; }
        public string? EffectiveDatetime { get; set; }
        public string? DiscountType { get; set; }
        public int? StatusID { get; set; }
        public int CreatedBy { get; set; }
        public string? CreatedDatetime { get; set; }
        public int ModifiedBy { get; set; }
        public string? ModifiedDatetime { get; set; }
        public int ClinicID { get; set; }
        public int HospitalID { get; set; }
        public bool IsActive { get; set; }
        public int OutsidePackage { get; set; }
        public string? PackageCode { get; set; }
        public string? ProcedureCode { get; set; }
        public string? CategoryCode { get; set; }
        public int? CategoryID { get; set; }
    }
}
