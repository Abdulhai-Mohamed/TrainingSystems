using Newtonsoft.Json;

namespace Entities.ErroModel
{
    public class ErrorDetails
    {
        public int StatusCode { get; set; }
        public string Message { get; set; }
        public override string ToString()
        {
            //Serialize return value of ToString from string to json
            return JsonConvert.SerializeObject(this);
        }
    }
}
