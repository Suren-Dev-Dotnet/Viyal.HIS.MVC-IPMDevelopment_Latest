using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BizLayer.Domain
{
    public class IPMOPPatient
    {

        public int ID { get; set; }
        public string? UHID { get; set; }
        public string? PatientName { get; set; }
        public string? AdmitID { get; set; }
        public string? AdmitDate { get; set; }
        public string? BedNo { get; set; }
        public string? AdmitDoctor { get; set; }
        public string? PatientType { get; set; }

        public int TotalCount { get; set; }
        public int RowNum { get; set; }

        public DateTime? CreatedDatetime { get; set; }

       // public int AgeYear { get; set; }

        public string? AgeYear { get; set; }
        public string DoctorName { get; set; }


        public string Gender { get; set; }
        public string CityName { get; set; }

        public long MobileNumber { get; set; }

    }
}
