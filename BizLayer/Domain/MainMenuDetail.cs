using System;
using System.Collections.Generic;
using System.Text;

namespace BizLayer.Domain
{
    public class MainMenuDetail
    {
        public long M_Menu_id { get; set; }
        public string M_Menuname { get; set; }
        public long M_Seq { get; set; }
        public string M_Class { get; set; }
        public string M_Icon { get; set; }
        public string M_Href { get; set; }
        public string M_CreatedDatetime { get; set; }
        public string M_ModifiedDatetime { get; set; }
        public string M_CreatedUser { get; set; }
        public string M_ModifiedUser { get; set; }
        public bool? M_IsActive { get; set; }
    }
}
