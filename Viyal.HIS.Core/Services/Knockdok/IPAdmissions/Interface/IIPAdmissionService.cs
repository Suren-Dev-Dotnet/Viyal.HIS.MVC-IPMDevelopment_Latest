using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Viyal.HIS.Core.Services.Knockdok.IPAdmissions.Interface
{
    public interface IIPAdmissionService
    {
        string GetPrintAdmissionDetailsByAdmissionId(long AdmissionId, long hospitalId, long ClinicID);
        
    }


}
