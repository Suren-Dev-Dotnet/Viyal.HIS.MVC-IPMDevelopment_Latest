using System;
using System.Collections.Generic;
using System.Text;

namespace BizLayer.Domain.EVitalRx.Response
{
    public class EVitalRxResponse<T>
    {
        public string Status_code { get; set; }
        public string Status_message { get; set; }
        public string Datetime { get; set; }
        public T Data { get; set; }
    }
}
