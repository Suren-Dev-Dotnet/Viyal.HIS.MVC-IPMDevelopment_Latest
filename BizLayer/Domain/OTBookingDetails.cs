using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BizLayer.Domain
{
    public class OTBookingDetails
    {
        public long? PatSeqID { get; set; }
        public string PatientID { get; set; }
        public string? AdmitId { get; set; }
        //public int? AgeYear { get; set; }
        public string? AgeYear { get; set; }
        //public string? Title { get; set; }
        //public string? FirstName { get; set; }
        //public string? SecondName { get; set; }

        public string? PatientName { get; set; }
        public string? Gender { get; set; }
        //public string? HIS_M_BEDWardName { get; set; }
        ////public string CountryCode { get; set; }
        //public string? HIS_M_BEDDESC { get; set; }

        public string? WardBedNO { get; set; }
        public long? MobileNumber { get; set; }
       
        public string? NOK { get; set; } 
        public string? NOKNO { get; set; }                                       

        public string? Attender { get; set; }
        public string? AttenderNO { get; set; }
        public string? DeptID { get; set; }
        public string? BloodGroup { get; set; }
        public string? Reason { get; set; }
       // public int? PatientType { get; set; }
        //public string Age { get; set; }
        //public string HIS_DeptID { get; set; }
        public string? HospitalID { get; set; }
        public string? ClinicID { get; set; }
        public string? PatientType { get; set; }

        public string? MartialStatusName { get; set; }
        public string? Occupation { get; set; }
        public string? Email { get; set; }
        public string? CityName { get; set; }
        public string? StateName { get; set; }
        public string? CountryName { get; set; }

        public string? IDcardNumber { get; set; }
        public string? IDCardType { get; set; }

        public string? PhoneNumber { get; set; }
        public string? NationalityName { get; set; }


    }
}
