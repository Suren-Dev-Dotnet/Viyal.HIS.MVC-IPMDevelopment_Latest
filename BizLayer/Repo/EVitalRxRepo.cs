using BizLayer.Interface;
using Dapper;
using Microsoft.Extensions.Configuration;
using System.Data.SqlClient;
using System.Data;
using BizLayer.Domain.EVitalRx.Response;
using BizLayer.Domain.EVitalRx.Request;
using System.Text;
using System.Text.Json;
using System.Net.Http.Json;
using System;
using System.Linq;
using System.Collections.Generic;
using BizLayer.Domain;
using System.Reflection;

namespace BizLayer.Repo
{
    public class EVitalRxRepo : IEVitalRxRepo
    {
        private readonly IErrorlog _errorlog;
        private readonly IConfiguration _configuration;
        private readonly HttpClient _httpClient;

        public EVitalRxRepo(IErrorlog errorlog, IConfiguration configuration)
        {
            _errorlog = errorlog;
            _configuration = configuration;
            _httpClient = new HttpClient()
            {
                BaseAddress = new Uri(HostName)
            };
        }

        private const string HostName = "https://api.evitalrx.in/v1/";
        public bool ValidateEvitalRxIntegrationEnabled(long ClinicID, string PatientID)
        {
            try
            {
                if (PatientID != null && PatientID != "")
                {
                    PatientResponse patientDetail = new PatientResponse();
                    patientDetail = GetEVitalRxPatientDetails(PatientID);
                    ClinicID = patientDetail.ClinicID;
                }
                string spName = "GetEVitalRxAPIKey";
                var param = new DynamicParameters();
                param.Add("@ClinicID", ClinicID);
                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Emr")))
                {
                    object retValue = db.ExecuteScalar<object>(spName, param, commandType: CommandType.StoredProcedure);
                    if (retValue != null && retValue.ToString() != "")
                        return true;
                }
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return false;
        }
        public PatientResponse GetEVitalRxPatientDetails(string PatientID)
        {
            PatientResponse patientDetail = new PatientResponse();
            try
            {
                string spName = "GetEVitalRxPatientDetails";
                var param = new DynamicParameters();
                param.Add("@PatientID", PatientID);
                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Emr")))
                {
                    patientDetail = db.QueryFirstOrDefault<PatientResponse>(spName, param, commandType: CommandType.StoredProcedure);
                    return patientDetail;
                }
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return patientDetail;
        }
        public PatientResponse GetPHARMTestNameByHospitalId(long HospitalID)
        {
            PatientResponse patientDetail = new PatientResponse();
            try
            {
                string spName = "GetPHARMTestNameByHospitalId";
                var param = new DynamicParameters();
                param.Add("@HospitalID", HospitalID);
                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Emr")))
                {
                    patientDetail = db.QueryFirstOrDefault<PatientResponse>(spName, param, commandType: CommandType.StoredProcedure);
                    return patientDetail;
                }
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return patientDetail;
        }
        private string GetAPIKey(long ClinicID)
        {
            string eVitalRxAPIKey = "";
            try
            {
                string spName = "GetEVitalRxAPIKey";
                var param = new DynamicParameters();
                param.Add("@ClinicID", ClinicID);
                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Emr")))
                {
                    object retValue = db.ExecuteScalar<object>(spName, param, commandType: CommandType.StoredProcedure);
                    if (retValue != null && retValue.ToString() != "")
                        eVitalRxAPIKey = retValue.ToString();
                }
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return eVitalRxAPIKey;
        }
        public async Task<EVitalRxResponse<List<PatientResponse>>?> GetPatient(PatientRequest patientRequest)
        {
            EVitalRxResponse<List<PatientResponse>>? lstResult = new EVitalRxResponse<List<PatientResponse>>();
            try
            {
                patientRequest.Apikey = GetAPIKey(patientRequest.Clinic_id);

                using StringContent jsonContent = new(
                      JsonSerializer.Serialize(new
                      {
                          apikey = patientRequest.Apikey,
                          //patient_id = patientRequest.Patient_id,
                          mobile = patientRequest.Mobile
                      }),
                      Encoding.UTF8,
                      "application/json");
                var response = await _httpClient.PostAsync("doctor/patients/view", jsonContent);
                lstResult = await response.Content.ReadFromJsonAsync<EVitalRxResponse<List<PatientResponse>>>();
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog($"EVitalRx {ex.ToString()}");
            }
            return lstResult;
        }
        public async Task<EVitalRxResponse<PatientResponse>?> AddPatient(PatientRequest patientRequest)
        {
            EVitalRxResponse<PatientResponse>? lstResult = new EVitalRxResponse<PatientResponse>();
            try
            {
                patientRequest.Apikey = GetAPIKey(patientRequest.Clinic_id);
                var birthDate = string.Empty;
                if (patientRequest.Birthdate != null)
                    birthDate = patientRequest.Birthdate?.ToString("yyyy-MM-dd");

                using StringContent jsonContent = new(
                      JsonSerializer.Serialize(new
                      {
                          apikey = patientRequest.Apikey,
                          first_name = patientRequest.First_name,
                          last_name = patientRequest.Last_name ?? string.Empty,
                          mobile = patientRequest.Mobile,
                          dob =birthDate ?? string.Empty,
                          gender = patientRequest.Gender.ToLower()
                      }),
                      Encoding.UTF8,
                      "application/json");

                var response = await _httpClient.PostAsync("doctor/patients/add", jsonContent);
                lstResult = await response.Content.ReadFromJsonAsync<EVitalRxResponse<PatientResponse>>();
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog($"EVitalRx {ex.ToString()}");
            }
            return lstResult;

        }
        public async Task<EVitalRxResponse<PatientResponse>?> AddPatientFamilyMember(PatientRequest patientRequest, string mobNum)
        {
            EVitalRxResponse<PatientResponse>? lstResult = new EVitalRxResponse<PatientResponse>();
            try
            {                
                patientRequest.Apikey = GetAPIKey(patientRequest.Clinic_id);
                var birthDate = string.Empty;
                if (patientRequest.Birthdate != null)
                    birthDate = patientRequest.Birthdate?.ToString("yyyy-MM-dd");

                using StringContent jsonContent = new(
                      JsonSerializer.Serialize(new
                      {
                          apikey = patientRequest.Apikey,
                          first_name = patientRequest.First_name,
                          last_name = patientRequest.Last_name ?? string.Empty,
                          parent_patient_mobile = patientRequest.Mobile,
                          dob = birthDate ?? string.Empty,
                          relation = patientRequest.Relation,
                          gender = patientRequest.Gender.ToLower()
                      }),
                      Encoding.UTF8,
                      "application/json");

                var response = await _httpClient.PostAsync("doctor/patients/add_family_member", jsonContent);
                lstResult = await response.Content.ReadFromJsonAsync<EVitalRxResponse<PatientResponse>>();
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog($"EVitalRx {ex.ToString()}");
            }
            return lstResult;

        }
        public async Task<EVitalRxResponse<PatientResponse>?> UpdatePatient(PatientRequest patientRequest)
        {
            EVitalRxResponse<PatientResponse>? lstResult = new EVitalRxResponse<PatientResponse>();
            try
            {
                patientRequest.Apikey = GetAPIKey(patientRequest.Clinic_id);

                var birthDate = "";
                if (patientRequest.Dob != null)
                    birthDate = DateTime.Parse(patientRequest.Dob).ToString("yyyy-MM-dd");

                using StringContent jsonContent = new(
                      JsonSerializer.Serialize(new
                      {
                          apikey = patientRequest.Apikey,
                          first_name = patientRequest.First_name,
                          last_name = patientRequest.Last_name,
                          mobile = patientRequest.Mobile,
                          gender = patientRequest.Gender.ToLower(),
                          patient_id = patientRequest.Patient_id
                      }),
                      Encoding.UTF8,
                      "application/json");

                var response = await _httpClient.PostAsync("doctor/patients/update", jsonContent);
                lstResult = await response.Content.ReadFromJsonAsync<EVitalRxResponse<PatientResponse>>();
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog($"EVitalRx {ex.ToString()}");
            }
            return lstResult;
        }
        public async Task<EVitalRxResponse<OrderResponse>?> PushPrescription(OrderRequest orderRequest)
        {
            EVitalRxResponse<OrderResponse>? lstResult = new EVitalRxResponse<OrderResponse>();
            try
            {
                orderRequest.Apikey = GetAPIKey(orderRequest.Clinic_id);

                using StringContent jsonContent = new(
                      JsonSerializer.Serialize(new
                      {
                          apikey = orderRequest.Apikey,
                          patient_id = orderRequest.Patient_id,
                          items = orderRequest.Items,
                          patient_name = orderRequest.Patient_name,
                          batch_with = orderRequest.Batch_with,
                          delivery_type = orderRequest.Delivery_type,
                          remark = orderRequest.Remark,
                          shipping = orderRequest.Shipping
                      }),
                      Encoding.UTF8,
                      "application/json");

                var response = await _httpClient.PostAsync("doctor/orders/push_prescription", jsonContent);
                lstResult = await response.Content.ReadFromJsonAsync<EVitalRxResponse<OrderResponse>>();
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog($"EVitalRx {ex.ToString()}");
            }
            return lstResult;
        }
        //public async Task<EVitalRxResponse<OrderResponse>?> GetOrderDetails(OrderRequest orderRequest)
        //{
        //    EVitalRxResponse<OrderResponse>? lstResult = new EVitalRxResponse<OrderResponse>();
        //    try
        //    {
        //        orderRequest.Apikey = GetAPIKey(orderRequest.Clinic_id);

        //        using StringContent jsonContent = new(
        //             JsonSerializer.Serialize(new
        //             {
        //                 apikey = orderRequest.Apikey,
        //                 order_id = orderRequest.Order_id
        //             }),
        //             Encoding.UTF8,
        //             "application/json");

        //        var response = await _httpClient.PostAsync("doctor/orders/view", jsonContent);
        //        lstResult = await response.Content.ReadFromJsonAsync<EVitalRxResponse<OrderResponse>>();
        //    }
        //    catch (Exception ex)
        //    {
        //        _errorlog.WriteErrorLog($"EVitalRx {ex.ToString()}");
        //    }
        //    return lstResult;
        //}
        //EVITAL  617
        public async Task<EVitalRxResponse<OrderResponseMed>?> GetOrderDetails(OrderRequest orderRequest)
        {
            EVitalRxResponse<OrderResponseMed>? lstResult = new EVitalRxResponse<OrderResponseMed>();
            try
            {
                orderRequest.Apikey = GetAPIKey(orderRequest.Clinic_id);

                using StringContent jsonContent = new(
                     JsonSerializer.Serialize(new
                     {
                         apikey = orderRequest.Apikey,
                         order_id = orderRequest.Order_id
                     }),
                     Encoding.UTF8,
                     "application/json");

                var response = await _httpClient.PostAsync("doctor/orders/view", jsonContent);
                lstResult = await response.Content.ReadFromJsonAsync<EVitalRxResponse<OrderResponseMed>>();
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog($"EVitalRx {ex.ToString()}");
            }
            return lstResult;
        }      
        public async Task<EVitalRxResponse<OrderResponse>?> UpdateOrder(OrderRequest orderRequest)
        {
            EVitalRxResponse<OrderResponse>? lstResult = new EVitalRxResponse<OrderResponse>();
            try
            {
                orderRequest.Apikey = GetAPIKey(orderRequest.Clinic_id);

                using StringContent jsonContent = new(
                      JsonSerializer.Serialize(new
                      {
                          apikey = orderRequest.Apikey,
                          order_id = orderRequest.Order_id,
                          items = orderRequest.Items
                      }),
                      Encoding.UTF8,
                      "application/json");

                var response = await _httpClient.PostAsync("doctor/orders/update_order", jsonContent);
                lstResult = await response.Content.ReadFromJsonAsync<EVitalRxResponse<OrderResponse>>();
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog($"EVitalRx {ex.ToString()}");
            }
            return lstResult;
        }
        public async Task<EVitalRxResponse<OrderResponse>?> SaveOrder(OrderRequest orderRequest)
        {
            EVitalRxResponse<OrderResponse>? lstResult = new EVitalRxResponse<OrderResponse>();
            try
            {
                orderRequest.Apikey = GetAPIKey(orderRequest.Clinic_id);

                using StringContent jsonContent = new(
                      JsonSerializer.Serialize(new
                      {
                          apikey = orderRequest.Apikey,
                          order_id = orderRequest.Order_id,
                          order_date = orderRequest.Order_date,
                          patient_id = orderRequest.Patient_id,
                          items = orderRequest.Items,
                          patient_name = orderRequest.Patient_name,
                          doctor_id = orderRequest.Doctor_id,
                          payment_status = orderRequest.Payment_status,
                          delivery_type = orderRequest.Delivery_type,
                          remark = orderRequest.Remark,
                          shipping = orderRequest.Shipping
                      }),
                      Encoding.UTF8,
                      "application/json");

                var response = await _httpClient.PostAsync("doctor/orders/save", jsonContent);
                lstResult = await response.Content.ReadFromJsonAsync<EVitalRxResponse<OrderResponse>>();
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog($"EVitalRx {ex.ToString()}");
            }
            return lstResult;
        }
        public async Task<EVitalRxResponse<OrderResponse>?> CreateOrder(OrderRequest orderRequest, string PatientID)
        {
            EVitalRxResponse<OrderResponse>? lstResult = new EVitalRxResponse<OrderResponse>();
            try
            {
                PatientResponse patientDetail = new PatientResponse();
                OrderRequest pushPrescriptionRequest = new OrderRequest();

                patientDetail = GetEVitalRxPatientDetails(PatientID);

                pushPrescriptionRequest.Clinic_id = patientDetail.ClinicID;
                pushPrescriptionRequest.Patient_id = patientDetail.EVitalRxPatientID;
                pushPrescriptionRequest.Items = orderRequest.Items;
                pushPrescriptionRequest.Patient_name = patientDetail.PatientName;
                pushPrescriptionRequest.Batch_with = orderRequest.Batch_with;
                pushPrescriptionRequest.Delivery_type = orderRequest.Delivery_type;
                pushPrescriptionRequest.Remark = patientDetail.PatientType;
                pushPrescriptionRequest.Shipping = orderRequest.Shipping;

                lstResult = await PushPrescription(pushPrescriptionRequest);
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog($"EVitalRx {ex.ToString()}");
            }
            return lstResult;
        }
        public async Task<PatientOrderResponse?> GetAllOrdersByPatient(string PatientID)
        {
            PatientOrderResponse lstResult = new PatientOrderResponse{Results=new () };
            try
            {
                PatientResponse patientDetail = new PatientResponse();
                OrderRequest orderRequest = new OrderRequest();

                patientDetail = GetEVitalRxPatientDetails(PatientID);

                orderRequest.Apikey = GetAPIKey(patientDetail.ClinicID);

                using StringContent jsonContent = new(
                      JsonSerializer.Serialize(new
                      {
                          apikey = orderRequest.Apikey,
                          start_date = patientDetail.PatientAdminDate,
                          end_date = DateTime.Now.ToString("yyyy-MM-dd"),
                          patient_id = patientDetail.EVitalRxPatientID
                      }),
                      Encoding.UTF8,
                      "application/json");

                var response = await _httpClient.PostAsync("doctor/orders/list", jsonContent);
                var lstResults = await response.Content.ReadFromJsonAsync<EVitalRxResponse<PatientOrderResponse>>();
                if (lstResults?.Data?.Results != null)
                {
                    for (int i = 0; i < lstResults.Data.Results.Count; i++)
                    {
                        PatientOrderItem orderResult = new PatientOrderItem();
                        if (lstResults.Data.Results[i].Order_status == "completed" && lstResults.Data.Results[i].Remark == "IP" && lstResults.Data.Results[i].Payment_method_name == "Credit")
                        {
                            
                            orderResult.Id = lstResults.Data.Results[i].Id;
                            orderResult.Bill_no = lstResults.Data.Results[i].Bill_no;
                            orderResult.Order_number = lstResults.Data.Results[i].Order_number;
                            orderResult.Created_date = DateTime.Parse(lstResults.Data.Results[i].Created_date).ToString("dd/MM/yyyy");
                            orderResult.Order_status = lstResults.Data.Results[i].Order_status;
                            orderResult.Remark = lstResults.Data.Results[i].Remark;
                            orderResult.Amount = lstResults.Data.Results[i].Amount;
                            lstResult.Results.Add(orderResult);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog($"EVitalRx {ex.ToString()}");
            }
            return lstResult;
        }
        public async Task<EVitalRxResponse<ProductResponse>?> SearchProducts(ProductRequest productRequest)
        {
            EVitalRxResponse<ProductResponse>? lstResult = new EVitalRxResponse<ProductResponse>();
            try
            {
                PatientResponse patientDetail = new PatientResponse();

                patientDetail = GetEVitalRxPatientDetails(productRequest.Patient_id);

                productRequest.Apikey = GetAPIKey(patientDetail.ClinicID);

                using StringContent jsonContent = new(
                     JsonSerializer.Serialize(new
                     {
                         apikey = productRequest.Apikey,
                         searchstring = productRequest.Searchstring
                     }),
                     Encoding.UTF8,
                     "application/json");

                var response = await _httpClient.PostAsync("doctor/medicines/search", jsonContent);
                lstResult = await response.Content.ReadFromJsonAsync<EVitalRxResponse<ProductResponse>>();
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog($"EVitalRx {ex.ToString()}");
            }
            return lstResult;
        }
    }
}
