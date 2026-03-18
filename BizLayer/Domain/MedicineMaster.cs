using System;
using System.Collections.Generic;
using System.Text;

namespace BizLayer.Domain
{
    public class MedicineMaster
    {
        public long SeqID { get; set; }
        public string Medicine { get; set; }
        public string CreateDatetime { get; set; }
        public string ModifieDatetime { get; set; }
        public string CreatedUser { get; set; }
        public string ModifiedUser { get; set; }
    }
}
