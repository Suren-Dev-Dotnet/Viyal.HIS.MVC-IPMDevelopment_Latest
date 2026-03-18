using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BizLayer.Domain
{
    public class LabReagentMapping
    {
        public long? SeqId { get; set; }
        public int? HIS_PH_STOREMASTER { get; set; }
        public string? HIS_PH_STORENAME { get; set; }
        public long? PH_CUR_STOCK { get; set; }
        public string? ReagentName { get; set; }
        public long? Qty { get; set; }
        public string? PH_CUR_STOCK_BATCHNO { get; set; }
        public string? TestName { get; set; }
        public int? TestId { get; set; }
        public long OrderID { get; set; }
        public string? Batch1 { get; set; }
        public string? Batch2 { get; set; }
        public string? Batch3 { get; set; }
        public int? TestOrderId { get; set; }
        public string? ReagentName1 { get; set; }
        public string? ReagentName2 { get; set; }
        public string? ReagentName3 { get; set; }
        public int? qty1 { get; set; }
        public int? qty2 { get; set; }
        public int? qty3 { get; set; }
        public string? UOM1 { get; set; }
        public string? UOM2 { get; set; }
        public string? UOM3 { get; set; }
        public long HospitalID { get; set; }
        public long ClinicID { get; set; } // added clinic id by suren for clinic wise reagent.
        public string? ClinicName { get; set; } // added clinic id by suren for clinic wise reagent
        public bool? TestActive { get; set; }

        public bool? IsActive { get; set; }
        public bool IsStatus { get; set; }

        public long? PH_ITEM_DrugCode { get; set; }
    }
}
