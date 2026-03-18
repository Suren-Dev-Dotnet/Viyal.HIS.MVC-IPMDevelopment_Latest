using System;
using System.Collections.Generic;
using System.Text;

namespace BizLayer.Domain.EVitalRx.Response
{
    public class PatientResponse
    {
        public string Firstname { get; set; }
        public string Lastname { get; set; }
        public string Zipcode { get; set; }
        public string Mobile { get; set; }
        public string Patient_id { get; set; }
        public string PatientID { get; set; }
        public string PatientName { get; set;}
        public string PatientType { get; set; }
        public long ClinicID { get; set;}
        public string PatientAdminDate { get;set;}
        public string EVitalRxPatientID { get; set;}
        public string TestName { get; set; }
        public string ServiceName { get; set; }
        public string patient_family_member_id { get; set; }
    }
}
