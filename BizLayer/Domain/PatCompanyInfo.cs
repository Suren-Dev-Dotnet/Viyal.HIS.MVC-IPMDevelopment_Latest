using System;
using System.Collections.Generic;
using System.Text;

namespace BizLayer.Domain
{
    public class PatCompanyInfo
    {
        public long PatSeqID { get; set; }
        public string PatientID { get; set; }
        public string PatientName { get; set; }
        public string Gender { get; set; }
        public string GroupName { get; set; }
        public string StaffID { get; set; }
        public string StaffDepartment { get; set; }
        public int GroupId { get; set; }
        public string PatType { get; set; }
        public int PatientTypeID { get; set; }
        public string VisitDate { get; set; }
        public string VisitID { get; set; }
        public int AdmitID { get; set; }
        public  string AdmissionID {  get; set; }
        
    }
}
