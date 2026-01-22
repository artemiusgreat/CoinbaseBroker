using Coinbase.Messages;
using System.Net.Http;
using System.Threading.Tasks;

namespace Coinbase
{
  public partial class CoinbaseBroker
  {
    public virtual Task<GetTransactionsSummaryResponse> GetTransactionsSummaryAsync(string startDate, string endDate)
    {
      var query = Build(new()
      {
        { "start_date", startDate },
        { "end_date", endDate }
      });

      return SendAsync<GetTransactionsSummaryResponse>(HttpMethod.Get, $"/transaction_summary{query}");
    }

    public virtual Task<ConvertTradeResponse> CreateConvertQuoteAsync(CreateConvertQuoteRequest request)
    {
      return SendAsync<ConvertTradeResponse>(HttpMethod.Post, "/convert/quote", request);
    }

    public virtual Task<ConvertTradeResponse> CommitConvertTradeAsync(string tradeId, CommitConvertTradeRequest request)
    {
      return SendAsync<ConvertTradeResponse>(HttpMethod.Post, $"/convert/{tradeId}", request);
    }

    public virtual Task<ConvertTradeResponse> GetConvertTradeAsync(string tradeId, string accountId)
    {
      var query = Build(new() { { "from_account", accountId } });
      return SendAsync<ConvertTradeResponse>(HttpMethod.Get, $"/convert/{tradeId}{query}");
    }
  }
}
