namespace Entities.Models
{
    public class NlogDBLog
    {
        public int Id { get; set; }
        public string Application { get; set; }
        public DateTime Logged { get; set; }
        public string Logger { get; set; }
        public string Level { get; set; }
        public string Message { get; set; }
        public string CallSite { get; set; }
        public string Exception { get; set; }
        public string StackTrace { get; set; }
        public string RequestUrl { get; set; }
        public string RequestType { get; set; }
    }
}