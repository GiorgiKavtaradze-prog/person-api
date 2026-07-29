using System.Text.Json.Serialization;
using WebApi.Models;

namespace WebApi.Services
{
    [JsonSourceGenerationOptions(
     WriteIndented = true,
     DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonSerializable(typeof(List<Person>))]
    internal sealed partial class PersonStoreJsonContext : JsonSerializerContext;
}
