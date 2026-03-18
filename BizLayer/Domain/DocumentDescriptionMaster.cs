using System;
using System.Collections.Generic;
using System.Text;

namespace BizLayer.Domain
{
    public class DocumentDescriptionMaster
    {
        public long DescriptionID { get; set; }
        public string DescriptionName { get; set; }
        public string Createdatetime { get; set; }
        public string CreateUser { get; set; }
        public string Modifiedatetime { get; set; }
        public string ModifiedUser { get; set; }
        public bool IsActive { get; set; }
    }
}
