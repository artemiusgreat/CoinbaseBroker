using System.Text.Json.Serialization;

namespace Coinbase.Enums
{
  [JsonConverter(typeof(JsonStringEnumConverter))]
  public enum OrderType { LIMIT, MARKET, STOP, STOP_LIMIT }
}
