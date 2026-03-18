using BizLayer.Domain.EVitalRx.Request;
using BizLayer.Domain.EVitalRx.Response;

namespace BizLayer.Interface
{
    public interface IEVitalRxRepo
    {
        bool ValidateEvitalRxIntegrationEnabled(long ClinicID,string PatientID="");
        PatientResponse GetEVitalRxPatientDetails (string PatientID);
        PatientResponse GetPHARMTestNameByHospitalId(long HospitalID);
        Task<EVitalRxResponse<List<PatientResponse>>?> GetPatient(PatientRequest patientRequest);
        Task<EVitalRxResponse<PatientResponse>?> AddPatient(PatientRequest patientRequest);
        Task<EVitalRxResponse<PatientResponse>?> AddPatientFamilyMember(PatientRequest patientRequest, string mobNum);
        Task<EVitalRxResponse<PatientResponse>?> UpdatePatient(PatientRequest PatientRequest);
        Task<EVitalRxResponse<OrderResponse>?> PushPrescription(OrderRequest orderRequest);
        Task<EVitalRxResponse<OrderResponseMed>?> GetOrderDetails(OrderRequest orderRequest);//EVITAL MS
        Task<EVitalRxResponse<OrderResponse>?> UpdateOrder(OrderRequest orderRequest);
        Task<EVitalRxResponse<OrderResponse>?> SaveOrder(OrderRequest orderRequest);
        Task<EVitalRxResponse<OrderResponse>?> CreateOrder(OrderRequest orderRequest,string PatientID);
        Task<PatientOrderResponse?> GetAllOrdersByPatient(string PatientID);
        Task<EVitalRxResponse<ProductResponse>?> SearchProducts(ProductRequest productRequest);
    }
}
