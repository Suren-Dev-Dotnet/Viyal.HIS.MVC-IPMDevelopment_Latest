using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BizLayer.Domain
{
    public class IPPackaageMasterInfo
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

        public string? PackageName { get; set; }
        public string? PackageCode { get; set; }
        public string? ProcedureName { get; set; }
        public string? ProcedureCode { get; set; }
        public string? SpecilityName { get; set; }
        public string? GroupTypeName { get; set; }
        public string? GroupName { get; set; }
        public string? StatusText { get; set; }
        public int OutsidePackage { get; set; }
        public string? Diseases { get; set; }
        public int? StatusID { get; set; }
        public string? SepicaltyCode { get; set; }
        public string? Speciality_Name { get; set; }
        public string? CategoryCode { get; set; }
        public int? CategoryID { get; set; }
        public string? CategoryText { get; set; }
        public string? GroupCode { get; set; }
        public decimal? DiscountAmt { get; set; }
        public PackageServiceDetails[]? packageServiceDetails { get; set; }
    }
}
