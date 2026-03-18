using System;
using System.Collections.Generic;
using System.Text;

namespace BizLayer.Domain
{
    public class MediviewPatientInfo
    {
        public int PatSeqID { get; set; }
        public string PatientID { get; set; }
        public string PatientIDIssuer { get; set; }
        public string Name { get; set; }
        public string Sex { get; set; }
        public DateTime? BirthDate { get; set; }
        public string MotherName { get; set; }
        public string OtherPatientID { get; set; }
        public bool IsEmergency { get; set; }
        public DateTime RegisteredDateTime { get; set; }
        public string PatientAddress1 { get; set; }
        public string PatientAddress2 { get; set; }
        public string City { get; set; }
        public string Country { get; set; }
        public string EthnicName { get; set; }
        public string PatientPhoneNumber { get; set; }
        public string PatientComment { get; set; }
        public string Custom1 { get; set; }
        public string Custom2 { get; set; }
        public string ZipCode { get; set; }
        public bool IsActive { get; set; }
        public string Email { get; set; }
    }
}
