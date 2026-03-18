using System;
using System.Collections.Generic;
using System.Text;

namespace BizLayer.Domain
{
    public  class PatientExamintionView
    {
        public long SeqID { get; set; }
        public string PatientID { get; set; }
        public string VisitID { get; set; }
        public string Comments { get; set; }
        public string SpecifiComments { get; set; }
        public bool IsActive { get; set; }
        public string EntryDate { get; set; }
        public ExaminationView[] GetExamination { get; set; }
    }
}
