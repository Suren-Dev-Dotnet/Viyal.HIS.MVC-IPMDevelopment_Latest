namespace BizLayer.Domain
{
    public class DischargeSummaryInfo
    {
        public int SEQID { get; set; }
        public int ADMISSIONID { get; set; }
        public string? HEADERNAME { get; set; }
        public string? SUMMARY { get; set; }
        public bool ISACTIVE { get; set; }
        public int TEMPLATEID { get; set; }
        public bool ISVERIFIED { get; set; }
        public string? CREATEDDATE { get; set; }
        public long HospitalID { get; set; }
    }
}
