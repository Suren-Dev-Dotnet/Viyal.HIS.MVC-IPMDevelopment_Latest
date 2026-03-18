using System;
using System.Collections.Generic;
using System.Text;

namespace BizLayer.Domain
{
    public  class PatientDocments
    {
        public long SeqId { get; set; }
        public string PatientId { get; set; }
        public string PatientVisitId { get; set; }
        public byte[] PatientScanDocments { get; set; }
        public string PatientDocmentsPath { get; set; }
        public string ContentDisposition { get; set; }
        public string ContentType { get; set; }
        public string FileName { get; set; }
        public string TagName { get; set; }
        public long DescriptionID { get; set; }
        public string CreatedDatetime { get; set; }
        public bool IsActive { get; set; }
        public string CreateUser { get; set; }
        public long DoctorID { get; set; }
        public long FileSize { get; set; }
        public long PatMobileNo { get; set; }
        public string ModifiedUser { get; set; }
        public string ModifieDatetime { get; set; }
        public string DescriptionName { get; set; }
        public long MobileUserSeqID { get; set; }
        public long FamilyMemberSeqID { get; set; }
        public int OrderID { get; set; }
        public string VisitDatetime { get; set; }

    }
}
