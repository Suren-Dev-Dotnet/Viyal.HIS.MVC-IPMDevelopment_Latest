using System;
using System.Collections.Generic;
using System.Text;

namespace BizLayer.Domain
{
    public class DrugStockDetails
	{
		public string DrugName { get; set; }
		public string DrugCode { get; set; }
		public long Stock {  get; set; }
	}
}
