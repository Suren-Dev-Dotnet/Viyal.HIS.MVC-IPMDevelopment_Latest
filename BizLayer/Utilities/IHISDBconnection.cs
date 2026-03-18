using System;
using System.Collections.Generic;
using System.Data.Common;
using System.Text;

namespace BizLayer.Utilities
{
    public interface IHISDBconnection
    {
        DbConnection Connection();
    }
}
