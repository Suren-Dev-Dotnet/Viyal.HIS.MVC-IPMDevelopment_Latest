using BizLayer.Domain;
using System;
using System.Collections.Generic;
using System.Data;
using System.Text;

namespace BizLayer.Interface
{
    public interface IServiceRepo
    {
        #region Habib
        List<ServiceMaster> GetServiceByHospitalID(int HospitalId);
        List<ServiceMaster> GetAllService();
        List<ServiceTestMaster> GetTestListByServiceId(int HospitalId, int ServiceId);
        DataSet BindTestByService(int HospitalId, int ServiceId, int PageIndex, int PageSize);
        List<ServiceTestMaster> GetAllTestByHospitalId(int HospitalId);
        void SaveService(ServiceMaster servicemaster);
        int GetMaxServiceId(string HospitalID);
        int GetMaxTestId(string HospitalID);
        int SaveTestByService(ServiceTestMaster testmaster);
        void InsertTestRate(ServiceTestMaster testmaster);
        void UpdateHospitalMaster(int TestId, string HospitalID);
        void UpdateTestByService(ServiceTestMaster testmaster);
        void UpdateTestRate(ServiceTestMaster testmaster);
        bool CheckService_Exist(string ServiceName, string HospitalId);
        #endregion
    }
}
