using System;
using System.Collections.Generic;
using System.Text;

namespace BizLayer.Domain
{
	public class FontSize
	{
		public int Fontsize {  get; set; }
		public bool IsFontChecked { get; set; }
		public long ClinicID { get; set; }
		public long HospitalID { get; set; }
		public string CreatedUser { get; set; }
		public string ModifiedUser { get; set; }
    }
}
