using Microsoft.Extensions.Caching.Distributed;
using Microsoft.Extensions.Localization;
using Newtonsoft.Json;
using System.Text;

namespace Services.Localization_Service
{
    public class JsonStringLocalizer : IStringLocalizer
    {
        private readonly IDistributedCache IDistributedCache;
        private readonly JsonSerializer _serializer = new();

        public JsonStringLocalizer(IDistributedCache cache)
        {
            IDistributedCache = cache;
        }

        public LocalizedString this[string key] //indexer
        {
            get
            {
                var value = GetString(key);
                return new LocalizedString(key, value);
            }
        }

        public LocalizedString this[string key, params object[] arguments] //indexer overload
        {
            get
            {
                var actualValue = this[key]; //call first indexer
                return !actualValue.ResourceNotFound
                    ? new LocalizedString(key, string.Format(actualValue.Value, arguments))
                    : actualValue;
            }
        }

        public IEnumerable<LocalizedString> GetAllStrings(bool includeParentCultures)
        {
            var filePath = $"Utility/Resources/{Thread.CurrentThread.CurrentCulture.Name}.json";
            using FileStream stream = new(filePath, FileMode.Open, FileAccess.Read, FileShare.Read);
            using StreamReader streamReader = new(stream);
            using JsonTextReader reader = new(streamReader);

            while (reader.Read())
            {
                if (reader.TokenType != JsonToken.PropertyName)
                    continue;

                var key = reader.Value as string;
                reader.Read();
                var value = _serializer.Deserialize<string>(reader);
                yield return new LocalizedString(key, value);
            }
        }

        //take key and return its value
        private string GetString(string key)
        {
            var filePath = $"Utility/Resources/{Thread.CurrentThread.CurrentCulture.Name}.json";
            var fullFilePath = Path.GetFullPath(filePath);
            //"C:\\Abdul-Hai Mohamed\\cources\\SWE\\14-Projects\\Back\\1-API\\TrainingSystem\\TrainingSystem\\TrainingSystem\\Resources\\en-US.json"
            if (File.Exists(fullFilePath))
            {
                var cacheKey = $"locale_{Thread.CurrentThread.CurrentCulture.Name}_{key}";
                var cacheValue = IDistributedCache.GetString(cacheKey);

                if (!string.IsNullOrEmpty(cacheValue))
                    return cacheValue;

                var result = GetValueFromJSON(key, fullFilePath);

                if (!string.IsNullOrEmpty(result))
                    IDistributedCache.SetString(cacheKey, result);

                return result;
            }

            return string.Empty;
        }

        //take key and return its value
        private string GetValueFromJSON(string key, string filePath)
        {
            if (string.IsNullOrEmpty(key) || string.IsNullOrEmpty(filePath))
                return string.Empty;

            using FileStream stream = new(filePath, FileMode.Open, FileAccess.Read, FileShare.Read);
            using StreamReader streamReader = new(stream);
            using JsonTextReader reader = new(streamReader);

            while (reader.Read())
            {
                if (reader.TokenType == JsonToken.PropertyName && reader.Value as string == key)
                {
                    reader.Read();
                    return _serializer.Deserialize<string>(reader);
                }
            }

            return string.Empty;
        }
    }
}
