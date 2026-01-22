using System.Collections.Generic;
using System.Text.Json.Serialization;

namespace Coinbase.Messages
{
  public class ListPortfoliosResponse
  {
    [JsonPropertyName("portfolios")]
    public List<Portfolio> Portfolios { get; set; }
  }

  public class Portfolio
  {
    [JsonPropertyName("name")]
    public string Name { get; set; }
    [JsonPropertyName("uuid")]
    public string Uuid { get; set; }
    [JsonPropertyName("type")]
    public string Type { get; set; }
  }

  public class CreatePortfolioRequest { [JsonPropertyName("name")] public string Name { get; set; } }
  public class EditPortfolioRequest { [JsonPropertyName("name")] public string Name { get; set; } }

  public class MovePortfolioFundsRequest
  {
    [JsonPropertyName("funds")] public Balance Funds { get; set; }
    [JsonPropertyName("source_portfolio_uuid")] public string SourcePortfolioUuid { get; set; }
    [JsonPropertyName("target_portfolio_uuid")] public string TargetPortfolioUuid { get; set; }
  }

  public class GetPortfolioBreakdownResponse
  {
    [JsonPropertyName("breakdown")] public PortfolioBreakdown Breakdown { get; set; }
  }

  public class PortfolioBreakdown
  {
    [JsonPropertyName("portfolio")] public Portfolio Portfolio { get; set; }
    [JsonPropertyName("portfolio_balances")] public List<Balance> PortfolioBalances { get; set; }
  }
}
