using System;
using System.Collections.Generic;
using System.Text;

namespace BizLayer.Domain
{
    public class UserRole
    {
        public RoleMasterDetail roleMaster { get; set; }
        public MainMenuDetail mainMenu { get; set; }
        public SubMenuDetail subMenu { get; set; }
        public MenuGroupDetail menuGroup { get; set; }
    }
}
