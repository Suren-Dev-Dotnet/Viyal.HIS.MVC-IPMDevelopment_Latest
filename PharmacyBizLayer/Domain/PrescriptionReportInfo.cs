namespace PharmacyBizLayer.Domain
{
    public class PrescriptionReportInfo
    {
        public string DOS { get; set; }

        public long BillNo { get; set; }

        public string NameOfDoctor { get; set; }

        public string PatientSaluation { get; set; }

        public string PatientName { get; set; }

        public string DrugName { get; set; }

        public long Quantity { get; set; }

        public string Manufacture { get; set; }

        public string BatchNo { get; set; }

        public string DrugExpiryDate { get; set; }
    }
}
