using System.Collections.Generic;
using System.Text.Json.Serialization;

namespace Coinbase.Messages
{
  public class GetTransactionsSummaryResponse
  {
    [JsonPropertyName("total_volume")]
    public double TotalVolume { get; set; }
    [JsonPropertyName("total_fees")]
    public double TotalFees { get; set; }
    [JsonPropertyName("fee_tier")]
    public FeeTier FeeTier { get; set; }
  }

  public class FeeTier
  {
    [JsonPropertyName("pricing_tier")]
    public string PricingTier { get; set; }
    [JsonPropertyName("usd_from")]
    public string UsdFrom { get; set; }
    [JsonPropertyName("usd_to")]
    public string UsdTo { get; set; }
    [JsonPropertyName("taker_fee_rate")]
    public string TakerFeeRate { get; set; }
    [JsonPropertyName("maker_fee_rate")]
    public string MakerFeeRate { get; set; }
  }

  public class CreateConvertQuoteRequest
  {
    [JsonPropertyName("from_account")]
    public string FromAccount { get; set; }
    [JsonPropertyName("to_account")]
    public string ToAccount { get; set; }
    [JsonPropertyName("amount")]
    public string Amount { get; set; }
    [JsonPropertyName("trade_incentive_metadata")]
    public object TradeIncentiveMetadata { get; set; }
  }

  public class ConvertTradeResponse
  {
    [JsonPropertyName("trade")]
    public ConvertTrade Trade { get; set; }
  }

  public class ConvertTrade
  {
    [JsonPropertyName("id")]
    public string Id { get; set; }
    [JsonPropertyName("status")]
    public string Status { get; set; }
    [JsonPropertyName("user_entered_amount")]
    public Balance UserEnteredAmount { get; set; }
    [JsonPropertyName("amount")]
    public Balance Amount { get; set; }
    [JsonPropertyName("subtotal")]
    public Balance Subtotal { get; set; }
    [JsonPropertyName("total")]
    public Balance Total { get; set; }
    [JsonPropertyName("fees")]
    public List<object> Fees { get; set; }
  }

  public class CommitConvertTradeRequest
  {
    [JsonPropertyName("from_account")]
    public string FromAccount { get; set; }
    [JsonPropertyName("to_account")]
    public string ToAccount { get; set; }
  }
}
