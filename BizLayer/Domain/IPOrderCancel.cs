using System;
using System.Collections.Generic;
using System.Text;

namespace BizLayer.Domain
{
    public class IPOrderCancel
    {
        public string RelationName { get; set;}
        public string PATIENT_NAME { get; set;}
        public string DOB { get; set;}
        public long  HIS_PAT_ADMISSIONID { get; set;}
        public string DoctorName { get; set;}
        public string SNO { get; set;}
        public string HIS_PATIENTID { get; set;}
        public string HIS_ADMITDTTIME { get; set;}
        public string FirstName { get; set;}
        public string SecondName { get; set;}
        public long PatSeqID { get; set;}
        public long TestId { get; set;}
        public string TestName { get; set;}
        public string HIS_IP_OrderCreatedDttime { get; set;}
        public string HIS_IP_Ord_RowTotal { get; set;}
        public bool HIS_IP_ORDER_CANCELFLAG { get; set;}
        public long HIS_IP_ORDER_TRANSID { get; set;}
        public long HIS_IP_ORDERID { get; set;}
        public string Reason { get; set;}
        public long HospitalId { get; set;}
        public string HIS_IP_PatOrderID { get; set;}
        public string OrderDate { get; set;}
        public string PatientName { get; set;}
        public string AdmissionID { get; set; }
        public long HIS_OP_Orderid { get; set; }

    }
}
