using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;

namespace Coinbase.Messages
{
  public class GetFuturesBalanceSummaryResponse
  {
    [JsonPropertyName("balance_summary")] public FuturesBalanceSummary BalanceSummary { get; set; }
  }

  public class FuturesBalanceSummary
  {
    [JsonPropertyName("futures_buying_power")] public Balance FuturesBuyingPower { get; set; }
    [JsonPropertyName("total_usd_balance")] public Balance TotalUsdBalance { get; set; }
    [JsonPropertyName("cbi_usd_balance")] public Balance CbiUsdBalance { get; set; }
    [JsonPropertyName("cfm_usd_balance")] public Balance CfmUsdBalance { get; set; }
  }

  public class ListFuturesPositionsResponse { [JsonPropertyName("positions")] public List<FuturesPosition> Positions { get; set; } }
  public class GetFuturesPositionResponse { [JsonPropertyName("position")] public FuturesPosition Position { get; set; } }

  public class FuturesPosition
  {
    [JsonPropertyName("product_id")] public string ProductId { get; set; }
    [JsonPropertyName("expiration_time")] public DateTime ExpirationTime { get; set; }
    [JsonPropertyName("side")] public string Side { get; set; }
    [JsonPropertyName("number_of_contracts")] public string NumberOfContracts { get; set; }
    [JsonPropertyName("current_price")] public string CurrentPrice { get; set; }
    [JsonPropertyName("avg_entry_price")] public string AvgEntryPrice { get; set; }
    [JsonPropertyName("unrealized_pnl")] public string UnrealizedPnl { get; set; }
  }

  public class ScheduleFuturesSweepRequest { [JsonPropertyName("usd_amount")] public string UsdAmount { get; set; } }
  public class ListFuturesSweepsResponse { [JsonPropertyName("sweeps")] public List<object> Sweeps { get; set; } }

  public class GetIntradayMarginSettingResponse { [JsonPropertyName("intraday_margin_setting")] public string IntradayMarginSetting { get; set; } }
  public class SetIntradayMarginSettingRequest { [JsonPropertyName("setting")] public string Setting { get; set; } } // STANDARD or INTRADAY
}
