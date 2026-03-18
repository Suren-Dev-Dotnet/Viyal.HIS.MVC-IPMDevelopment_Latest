namespace Viyal.HIS.Model.PowerModel
{
    public class PowerParameters
    {
        public string? Name;
        public object? Value;

        public override string ToString()
        {
            return $"rp:{Name}={Value}";
        }
    }
}
