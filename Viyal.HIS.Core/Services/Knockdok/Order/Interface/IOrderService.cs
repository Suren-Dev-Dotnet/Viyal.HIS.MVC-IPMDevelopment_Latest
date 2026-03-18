namespace Viyal.HIS.Core.Services.Knockdok.Order;

public interface IOrderService
{   
    string GetOrderReprint(long orderId, long hospitalId, long ClinicID);

}
