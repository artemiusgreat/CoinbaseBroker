using Coinbase.Messages;
using System.Net.Http;
using System.Threading.Tasks;

namespace Coinbase
{
  public partial class CoinbaseBroker
  {
    public virtual Task<GetPerpetualsPortfolioSummaryResponse> GetPerpetualsPortfolioSummaryAsync(string portfolioUuid)
    {
      return SendAsync<GetPerpetualsPortfolioSummaryResponse>(HttpMethod.Get, $"/intx/portfolio/{portfolioUuid}");
    }

    public virtual Task<ListPerpetualsPositionsResponse> ListPerpetualsPositionsAsync(string portfolioUuid)
    {
      return SendAsync<ListPerpetualsPositionsResponse>(HttpMethod.Get, $"/intx/positions/{portfolioUuid}");
    }

    public virtual Task<PerpetualPosition> GetPerpetualsPositionAsync(string portfolioUuid, string symbol)
    {
      return SendAsync<PerpetualPosition>(HttpMethod.Get, $"/intx/positions/{portfolioUuid}/{symbol}");
    }

    public virtual Task<object> OptInMultiAssetCollateralAsync(string portfolioUuid, object request)
    {
      return SendAsync<object>(HttpMethod.Post, $"/intx/multi_asset_collateral/{portfolioUuid}", request);
    }

    public virtual Task<object> AllocatePortfolioAsync(string portfolioUuid, AllocatePortfolioRequest request)
    {
      return SendAsync<object>(HttpMethod.Post, $"/intx/allocate/{portfolioUuid}", request);
    }
  }
}
