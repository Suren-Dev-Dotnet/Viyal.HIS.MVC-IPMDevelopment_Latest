namespace Viyal.HIS.MVC.Models
{
    public class HospitalIPRange
    {
        public int? HospitalId { get; set; }
        public string? RuleName { get; set; }
        public string? StartIP { get; set; }
        public string? EndIP { get; set; }
    }
}
