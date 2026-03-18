using System;
using System.Collections.Generic;
using System.Text;

namespace BizLayer.Domain
{
    public class OrderHeader
    {
        public long OrderID { get; set; }
        public string CancelReason { get; set; }
        public long TestID { get; set; }
        public string TestName {get;set;}
        public long OrderQty { get; set; }
        public long Rate { get; set; }
        public long Amount { get; set; }
        public long NetAmount { get; set; } 
        public string OrderPatID { get; set; }
        public string VisitID { get; set; }
        public int OrderType { get; set; }
        public int OrderDocCode { get; set; }
        public bool IsOrderActive { get; set; }
        public decimal Ord_Grandtotal { get; set; }
        public decimal Ord_Granddiscount { get; set; }
        public decimal granddiscount { get; set; }
        public decimal Ord_GranddistypeID { get; set; }
        public decimal Ord_nettotal { get; set; }
        public string Finyear { get; set; }
        public decimal RECIEVEDAMT { get; set; }
        public decimal PENDINGTOPAY { get; set; }
        public long HospitalID { get; set; }
        public decimal Currentpendingamount { get; set; }
        public int IsSentforAuthorise { get; set; }
        public int AuthoriseUserCode { get; set; }
        public int OP_RefundAmt { get; set; }
        public decimal OP_Current_Refund { get; set; }
        public string CreateDt { get; set; }
        public int CreatedBy { get; set; }
        public string ModifyDt { get; set; }
        public int ModifiedBy { get; set; }
        public bool IsCreditBill { get; set; }
        public long CorporateId { get; set; }
        public string FirstName { get; set; }
        public string SecondName { get; set; }
        public string HIS_TransID { get; set; }
        public string PatOrderID { get; set; }
        public byte[] LastTimeStamp { get; set; }
        public long GroupId { get; set; }
        public bool IsCompanyBill { get; set; }
        public bool HIS_Active { get; set; }
        public bool IsCorporateBill { get; set; }
        public string AgreementDate { get; set; }
        public string AgreementTime { get; set; }
        public string ServiceFromDate { get; set; }
        public string ServiceToDate { get; set; }


        public string GroupName { get; set; }
        public string GroupPanNo { get; set; }
        public string GroupAddress1 { get; set; }
        public string GroupAddress2 { get; set; }
        public string GroupArea { get; set; } // suren  GroupArea
        public string CityName { get; set; } // suren  cityname
        public string GroupCityId { get; set; } // suren GroupCityId
        public string GroupPincode { get; set; } // suren 
        public string HospitalName { get; set; }    // suren
        public string GroupStateName { get; set; }
        public string GroupGST { get; set; }
        public string ClinicName { get; set; }

        public long ClinicID { get; set; }


        public string? Procdurename { get; set; }
        public int? OTReferenceID { get; set; }

    }
}
