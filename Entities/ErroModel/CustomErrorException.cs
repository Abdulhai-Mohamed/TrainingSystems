namespace Entities.ErroModel
{
    public class CustomArgumentNullException : ArgumentNullException
    {
        public CustomArgumentNullException(IEnumerable<string> paramNames)
            : base(string.Join(", ", paramNames))
        {
        }
    }
}