using PharmacyBizLayer.Domain;

namespace Viyal.HIS.Model.Pharmacy;

public class DispenseModel
{
    List<BillHeader> BillHeaders { get; set; }
    List<CashBillDeatilsInfo> CashBillDeatilsInfos { get; set; }
    List<ClientDeatilsInfo> ClientDeatilsInfos { get; set; }
    List<StoreNameInfo> StoreNameInfos { get; set; }
}
