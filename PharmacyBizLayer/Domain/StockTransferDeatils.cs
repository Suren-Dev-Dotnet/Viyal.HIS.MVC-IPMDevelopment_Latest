using System;
using System.Collections.Generic;
using System.Text;

namespace PharmacyBizLayer.Domain
{
    public class StockTransferDeatils
    {
        public int PH_SEQUENCEID { get; set; }
        public int PH_TRANSFERID { get; set; }
        public string ?PH_TRAN_BRANDNAME { get; set; }
        public string ?PH_TRAN_EXPIRYDATE { get; set; }
        public string ?PH_TRAN_BATCH { get; set; }
        public int PH_TRAN_STOCKTOTRANSFER { get; set; }
        public int PH_TRAN_STOCKTRANSFER { get; set; }
        public int PH_TRAN_STOCKBALANCE { get; set; }
        public bool PH_TRAN_ISACTIVE { get; set; }
        public int PH_TRAN_DRUGCODE { get; set; }
        public decimal MRP { get; set; }
        public decimal Cost { get; set; }
        public string ?PH_TRAN_PROCESSCOMPLETED { get; set; }
        public string ?FromAddress { get; set; }
        public string ?ToAddress { get; set; }
        public string ?FromClientName { get; set; } 
        public string ?ToClientName { get; set; }  
        public string ?FromClientAddress { get; set; } 
        public string? FromClientAddress2 { get; set; }
        public string ?ToClientAddress { get; set; } 
        public string ?FromAliasName { get; set; }  
        public string ?ToAliasName { get; set; } // suren code 
        public string FromphoneNumber { get; set; } // suren 
        public string FromGst { get; set; } // suren 
        public string FromDLNo2 { get; set; } // suren 
        public string ToPhoneNumber { get; set; }// suren 
        public string ToGst { get; set; } // suren 
        public string ToDLNo2 { get; set; } // suren 
        public string ?ClientName { get; set; }  
        public string ?ClientAddress { get; set; }
        public string ?ToClientAddress2 { get; set; }
        public string ?FromDLNo { get; set; }
        public string ?ToDLNo { get; set; }

    }
}
