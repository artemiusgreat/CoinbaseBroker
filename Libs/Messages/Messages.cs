using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;

namespace Coinbase.Messages
{
  public class ListPaymentMethodsResponse { [JsonPropertyName("payment_methods")] public List<PaymentMethod> PaymentMethods { get; set; } }
  public class GetPaymentMethodResponse { [JsonPropertyName("payment_method")] public PaymentMethod PaymentMethod { get; set; } }

  public class PaymentMethod
  {
    [JsonPropertyName("id")] public string Id { get; set; }
    [JsonPropertyName("type")] public string Type { get; set; }
    [JsonPropertyName("name")] public string Name { get; set; }
    [JsonPropertyName("currency")] public string Currency { get; set; }
    [JsonPropertyName("verified")] public bool Verified { get; set; }
  }

  public class GetApiKeyPermissionsResponse
  {
    [JsonPropertyName("can_view")] public bool CanView { get; set; }
    [JsonPropertyName("can_trade")] public bool CanTrade { get; set; }
    [JsonPropertyName("can_transfer")] public bool CanTransfer { get; set; }
  }

  public class GetServerTimeResponse
  {
    [JsonPropertyName("iso")] public DateTime Iso { get; set; }
    [JsonPropertyName("epoch_seconds")] public long EpochSeconds { get; set; }
    [JsonPropertyName("epoch_millis")] public long EpochMillis { get; set; }
  }
}
