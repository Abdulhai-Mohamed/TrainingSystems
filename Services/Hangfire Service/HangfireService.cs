using Contraacts;

namespace Services.Hangfire_Service
{
    public class HangfireService : IHangfireService
    {
        public void PrintMessage(string message)
        {
            Console.WriteLine(message);
        }
    }
}
