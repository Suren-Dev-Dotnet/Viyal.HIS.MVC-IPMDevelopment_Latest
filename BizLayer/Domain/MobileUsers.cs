using System;
using System.Collections.Generic;
using System.Text;

namespace BizLayer.Domain
{
    public class MobileUsers
    {
        public long UserSeqId { get; set; }
        public string? FirstName { get; set; }
        public string? LastName { get; set; }
        public string? Gender { get; set; }
        public long MobileNo { get; set; }
        public string? Email { get; set; }
        public bool IsActive { get; set; }
        public string? UserType { get; set; }
        public string? City { get; set; }
        public string? ZipCode { get; set; }
        public string? CreateDatetime { get; set; }
        public int MobileOTP { get; set; }
        public int SNO { get; set; }
    }
}
