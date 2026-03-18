using System;
using System.Collections.Generic;
using System.Text;

namespace BizLayer.Domain
{
    public  class MediViewSeriesInfo
    {
        public int SeriesSeqID { get; set; }
        public int StudySeqID { get; set; }
        public string SeriesInstanceUID { get; set; }
        public string SeriesNumber { get; set; }
        public string Modality { get; set; }
        public DateTime SeriesDateTime { get; set; }
        public string SeriesDescription { get; set; }
        public string PerformingPhysician { get; set; }
        public string ProtocolName { get; set; }
        public string BodyPartExamined { get; set; }
        public string PatientPosition { get; set; }
        public string OperatorName { get; set; }
        public string InstrumentName { get; set; }
        public string Custom1 { get; set; }
        public string Custom2 { get; set; }
        public bool IsActive { get; set; }
    }
}
