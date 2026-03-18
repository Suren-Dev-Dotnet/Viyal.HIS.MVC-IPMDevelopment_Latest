using System;
using System.Collections.Generic;
using System.Text;

namespace BizLayer.Domain
{
    public class ExaminationMaster
    {
        public long SeqID { get; set; }
        public string ExaminationName { get; set; }
        public string Option1 { get; set; }
        public string Option2 { get; set; }
        public string Option3 { get; set; }
        public string Option4 { get; set; }
        public string Option5 { get; set; }
        public string Option6 { get; set; }
        public string Option7 { get; set; }
        public string Option8 { get; set; }
        public string Option9 { get; set; }
        public string Option10 { get; set; }
        public string Option11 { get; set; }
        public string Option12 { get; set; }
        public string CreateDatetime { get; set; }
        public string CreateUser { get; set; }
        public string ModifieDatetime { get; set; }
        public string ModifiedUser { get; set; }
        public long HospitalID { get; set; }
    }
}
