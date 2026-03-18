using System;
using System.Collections.Generic;
using System.Text;
using BizLayer.Domain;

namespace BizLayer.Interface
{
    public interface IRegisterRepo
    {
        bool CreateNewRegister(Registration registration);
        long GetHospitalID(string Hosname);
    }
}
