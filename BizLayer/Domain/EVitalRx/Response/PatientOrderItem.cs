using BizLayer.Domain.EVitalRx.Request;
using System;
using System.Collections.Generic;
using System.Text;

namespace BizLayer.Domain.EVitalRx.Response
{
    public class PatientOrderItem
    {
        public string? Id { get; set; }
        public string? Order_number { get; set; }
        public string? Bill_no { get; set; }
        public string? Created_date { get; set; }
        public decimal Amount { get; set; }
        public string? Remark { get; set; }
        public string? Order_status { get; set; }
        public int Payment_status { get; set; }
        public string? Payment_method_name { get; set; }
    }
    public class PatientOrderResponse
    {
        public List<PatientOrderItem>? Results { get; set; }
    }
}
