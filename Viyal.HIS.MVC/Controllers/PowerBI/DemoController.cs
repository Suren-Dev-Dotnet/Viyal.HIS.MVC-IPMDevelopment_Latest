using Microsoft.AspNetCore.Mvc;
using Viyal.HIS.Model.PowerModel;

namespace Viyal.HIS.MVC.Controllers.PowerBI;

public class DemoController : Controller
{
    public IActionResult Demo(int? hospitalId, int? clinicId, int? admitId)
    {
        var list = new List<PowerParameters>
        {
            new() { Name = "HospitalID", Value = hospitalId },
            new() { Name = "ClinicID", Value = clinicId },
            new() { Name = "AdmitID", Value = admitId }
        };

        return View("../PowerBi/Demo", list);
    }
}
