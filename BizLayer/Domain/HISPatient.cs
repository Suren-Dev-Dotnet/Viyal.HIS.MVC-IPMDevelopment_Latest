using System;
using System.Collections.Generic;
using System.Text;

namespace BizLayer.Domain
{
    public class HISPatient
    {
        public string PatientID { get; set; }
        public string Name { get; set; }
        public string SecondName { get; set; }
        public string Gender { get; set; }
        public string Age { get; set; }
        public string Dob { get; set; }
        public string Phone { get; set; }
        public int RowNumber { get; set; }
        public string Visitid { get; set; }
        public int DoctorID { get; set; }
        public int DeptID { get; set; }
        public virtual string DoctorName { get; set; }
        public long Mobile { get; set; }
        public string Email { get; set; }
        public string RelationName { get; set; }
        public string RelationType { get; set; }
        public string PatientAddress1 { get; set; }
        public string PatientAddress2 { get; set; }
        public int? City { get; set; }
        public int? State { get; set; }
        public int? Country { get; set; }
        public int? AgeMonth { get; set; }
        public int? AgeDay { get; set; }

    }
}
