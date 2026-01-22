using Coinbase.Messages;
using System.Net.Http;
using System.Threading.Tasks;

namespace Coinbase
{
  public partial class CoinbaseBroker
  {
    public virtual Task<ListPortfoliosResponse> ListPortfoliosAsync(string portfolioType = "UNDEFINED")
    {
      var query = Build(new()
      {
        { "portfolio_type", portfolioType }
      });

      return SendAsync<ListPortfoliosResponse>(HttpMethod.Get, $"/portfolios{query}");
    }

    public virtual Task<Portfolio> CreatePortfolioAsync(CreatePortfolioRequest request)
    {
      return SendAsync<Portfolio>(HttpMethod.Post, "/portfolios", request);
    }

    public virtual Task<object> MovePortfolioFundsAsync(MovePortfolioFundsRequest request)
    {
      return SendAsync<object>(HttpMethod.Post, "/portfolios/move_funds", request);
    }

    public virtual Task<GetPortfolioBreakdownResponse> GetPortfolioBreakdownAsync(string portfolioUuid)
    {
      return SendAsync<GetPortfolioBreakdownResponse>(HttpMethod.Get, $"/portfolios/{portfolioUuid}");
    }

    public virtual Task<object> DeletePortfolioAsync(string portfolioUuid)
    {
      return SendAsync<object>(HttpMethod.Delete, $"/portfolios/{portfolioUuid}");
    }

    public virtual Task<Portfolio> EditPortfolioAsync(string portfolioUuid, EditPortfolioRequest request)
    {
      return SendAsync<Portfolio>(HttpMethod.Put, $"/portfolios/{portfolioUuid}", request);
    }
  }
}
