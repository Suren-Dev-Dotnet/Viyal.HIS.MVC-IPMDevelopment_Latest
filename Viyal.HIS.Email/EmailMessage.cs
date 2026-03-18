namespace Viyal.HIS.Email
{
    public class EmailMessage
    {
        public string[]? Recipients { get; set; }
        public string? FromEmail { get; set; }
        public string? Subject { get; set; }
        public string? Body { get; set; }
    }
}