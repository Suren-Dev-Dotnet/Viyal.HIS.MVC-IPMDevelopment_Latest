using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BizLayer.Domain
{
    public class PackageServiceDetails
    {
        public long SeqId { get; set; }
        public int PackageSeqId { get; set; }
        public int ServiceSeqId { get; set; }
        public decimal Rate { get; set; }
        public int Qty { get; set; }
        public string? UOM { get; set; }
        public decimal? Discount { get; set; }
        public bool IsChangeQty { get; set; }
        public decimal PackageRate { get; set; }
        public bool IsActive { get; set; }
        public bool IsBedService { get; set; }
        public string? TestName { get; set; }
        public string? DiscountType { get; set; }
        public decimal? DiscountAmount { get; set; }
        public decimal? DiscountRate { get; set; }
    }
}
