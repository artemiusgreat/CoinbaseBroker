using System.Text.Json.Serialization;

namespace Coinbase.Enums
{
  [JsonConverter(typeof(JsonStringEnumConverter))]
  public enum OrderStatus { OPEN, FILLED, CANCELLED, EXPIRED, FAILED, PENDING }
}
