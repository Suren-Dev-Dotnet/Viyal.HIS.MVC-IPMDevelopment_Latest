using System;
using System.Collections.Generic;
using System.Text;
using System.Data.Common;
namespace BizLayer.Utilities
{
    public interface IMDBConnection
    {
        DbConnection Connection();
    }
}
