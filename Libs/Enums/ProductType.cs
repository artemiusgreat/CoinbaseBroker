using System.Text.Json.Serialization;

namespace Coinbase.Enums
{
  [JsonConverter(typeof(JsonStringEnumConverter))]
  public enum ProductType { SPOT, FUTURE }
}
