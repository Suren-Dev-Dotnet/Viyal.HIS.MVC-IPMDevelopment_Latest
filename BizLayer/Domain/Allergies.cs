using System;
using System.Collections.Generic;
using System.Text;

namespace BizLayer.Domain
{
    public class Allergies
    {
        public long SeqID { get; set; }
        public string Allergy { get; set; }
        public string Createdatetime { get; set; }
        public string Modifiedatetime { get; set; }
        public string CreateUser { get; set; }
        public string ModifiedUser { get; set; }
    }
}
