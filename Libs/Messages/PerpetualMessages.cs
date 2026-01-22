using System.Collections.Generic;
using System.Text.Json.Serialization;

namespace Coinbase.Messages
{
  public class GetPerpetualsPortfolioSummaryResponse
  {
    [JsonPropertyName("portfolios")] public List<PerpetualsPortfolio> Portfolios { get; set; }
  }

  public class PerpetualsPortfolio
  {
    [JsonPropertyName("portfolio_uuid")] public string PortfolioUuid { get; set; }
    [JsonPropertyName("collateral")] public string Collateral { get; set; }
    [JsonPropertyName("position_notional")] public string PositionNotional { get; set; }
    [JsonPropertyName("open_position_notional")] public string OpenPositionNotional { get; set; }
    [JsonPropertyName("pending_fees")] public string PendingFees { get; set; }
  }

  public class ListPerpetualsPositionsResponse { [JsonPropertyName("positions")] public List<PerpetualPosition> Positions { get; set; } }

  public class PerpetualPosition
  {
    [JsonPropertyName("product_id")] public string ProductId { get; set; }
    [JsonPropertyName("symbol")] public string Symbol { get; set; }
    [JsonPropertyName("side")] public string Side { get; set; }
    [JsonPropertyName("net_size")] public string NetSize { get; set; }
    [JsonPropertyName("entry_price")] public string EntryPrice { get; set; }
    [JsonPropertyName("leverage")] public string Leverage { get; set; }
    [JsonPropertyName("unrealized_pnl")] public string UnrealizedPnl { get; set; }
  }

  public class AllocatePortfolioRequest
  {
    [JsonPropertyName("amount")] public string Amount { get; set; }
    [JsonPropertyName("currency")] public string Currency { get; set; }
    [JsonPropertyName("portfolio_uuid")] public string PortfolioUuid { get; set; }
  }
}
