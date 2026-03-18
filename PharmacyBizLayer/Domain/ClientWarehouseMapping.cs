using System;
using System.Collections.Generic;
using System.Text;

namespace PharmacyBizLayer.Domain
{
    public class ClientWarehouseMapping
    {
        public long SeqID { get; set; }
        public long ClientID { get; set; }
        public long WarehouseID { get; set; }
        public string? CreatedDatetime { get; set; }
        public bool IsActive { get; set; }
        public bool NoDue { get; set; }
        public long ClinicID { get; set; }
    }
}
