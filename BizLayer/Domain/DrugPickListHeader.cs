using System;
using System.Collections.Generic;
using System.Text;

namespace BizLayer.Domain
{
    public class DrugPickListHeader
    {
        public long SeqID { get; set; }
        public string PickListName { get; set; }
        public string CreateDate { get; set; }
        public string CreateUser { get; set; }
        public string ModifieDate { get; set; }
        public string ModifiedUser { get; set; }
        public long HospitalID { get; set; }
    }
}
