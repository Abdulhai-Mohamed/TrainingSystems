namespace Entities.Models
{
    public class AuthorizationModel<T>
    {
        public string Message { get; set; }
        public T Data { get; set; }
    }
}