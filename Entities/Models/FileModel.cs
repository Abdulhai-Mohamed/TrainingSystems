namespace Entities.Models
{
    public class FileModel<T>
    {
        public string Message { get; set; }
        public T Data { get; set; }
    }
}