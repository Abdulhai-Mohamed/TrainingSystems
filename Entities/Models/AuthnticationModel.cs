namespace Entities.Models
{
    public class AuthnticationModel<T>
    {
        public string Message { get; set; }
        public T Data { get; set; }
    }
}