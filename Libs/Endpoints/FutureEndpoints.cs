using Coinbase.Messages;
using System.Net.Http;
using System.Threading.Tasks;

namespace Coinbase
{
  public partial class CoinbaseBroker
  {
    public virtual Task<GetFuturesBalanceSummaryResponse> GetFuturesBalanceSummaryAsync()
    {
      return SendAsync<GetFuturesBalanceSummaryResponse>(HttpMethod.Get, "/cfm/balance_summary");
    }

    public virtual Task<ListFuturesPositionsResponse> ListFuturesPositionsAsync()
    {
      return SendAsync<ListFuturesPositionsResponse>(HttpMethod.Get, "/cfm/positions");
    }

    public virtual Task<GetFuturesPositionResponse> GetFuturesPositionAsync(string productId)
    {
      return SendAsync<GetFuturesPositionResponse>(HttpMethod.Get, $"/cfm/positions/{productId}");
    }

    public virtual Task<object> ScheduleFuturesSweepAsync(ScheduleFuturesSweepRequest request)
    {
      return SendAsync<object>(HttpMethod.Post, "/cfm/sweeps/schedule", request);
    }

    public virtual Task<ListFuturesSweepsResponse> ListFuturesSweepsAsync()
    {
      return SendAsync<ListFuturesSweepsResponse>(HttpMethod.Get, "/cfm/sweeps");
    }

    public virtual Task<object> CancelFuturesSweepAsync()
    {
      return SendAsync<object>(HttpMethod.Delete, "/cfm/sweeps");
    }

    public virtual Task<GetIntradayMarginSettingResponse> GetIntradayMarginSettingAsync()
    {
      return SendAsync<GetIntradayMarginSettingResponse>(HttpMethod.Get, "/cfm/intraday/margin_setting");
    }

    public virtual Task<object> SetIntradayMarginSettingAsync(SetIntradayMarginSettingRequest request)
    {
      return SendAsync<object>(HttpMethod.Post, "/cfm/intraday/margin_setting", request);
    }

    public virtual Task<object> GetCurrentMarginWindowAsync()
    {
      return SendAsync<object>(HttpMethod.Get, "/cfm/intraday/current_margin_window");
    }
  }
}
