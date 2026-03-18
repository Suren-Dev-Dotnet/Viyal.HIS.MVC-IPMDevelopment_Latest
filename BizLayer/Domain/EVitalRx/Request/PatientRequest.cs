using System;
using System.Collections.Generic;
using System.Text;

namespace BizLayer.Domain.EVitalRx.Request
{
    public class PatientRequest
    {
        public string Apikey { get; set; }
        public string First_name { get; set; }
        public string? Last_name { get; set; }
        public string Mobile { get; set; }
        public long Zipcode { get; set; }
        public string Dob { get; set; }
        public DateTime? Birthdate { get; set; }
        public string Gender { get; set; }
        public string Blood_group { get; set; }
        public string Patient_id { get; set; }
        public string Parent_mobile_number { get; set; }
        public string Relation {  get; set; }
        public long Hospital_id { get; set; }
        public long Clinic_id { get; set; }
    }
}
