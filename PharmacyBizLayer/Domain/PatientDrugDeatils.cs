using System;
using System.Collections.Generic;
using System.Text;

namespace PharmacyBizLayer.Domain
{
    public class PatientDrugDeatils
    {
        public int DrugCode { get; set; }
        public string DrugName { get; set; }
        public string Frequency { get; set; }
        public string Duration { get; set; }
        public string Remarks { get; set; }
        public string DrugCat { get; set; }
    }
}
