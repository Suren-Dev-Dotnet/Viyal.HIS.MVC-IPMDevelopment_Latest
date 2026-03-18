using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Viyal.HIS.Core.Services.Knockdok.Order.Interface
{
    public interface IIPOrderService
    {
        string GetIPOrderReprint(long orderId, long hospitalId, long ClinicID);
    }
}
