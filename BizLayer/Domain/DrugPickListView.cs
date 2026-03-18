using System;
using System.Collections.Generic;
using System.Text;

namespace BizLayer.Domain
{
    public class DrugPickListView
    {
        public long PatDrugDtlSeqID { get; set; }
        public long PatDrugHdtID { get; set; }
        public string PickListName { get; set; }
        public int DrugCode { get; set; }
        public string DrugName { get; set; }
        public string DrugCat { get; set; }
        public string DrugStock { get; set; }
        public string Frequency { get; set; }
        public string Frequency1 { get; set; }
        public string Frequency2 { get; set; }
        public string Frequency3 { get; set; }
        public string Timing { get; set; }
        public string Duration { get; set; }
        public string Remarks { get; set; }
        public string UnitForm { get; set; }
        public string DPickClick { get; set; }
        public string EVitalRxMedicineID { get; set; }
        public string PatientID { get; set; }
    }
}
