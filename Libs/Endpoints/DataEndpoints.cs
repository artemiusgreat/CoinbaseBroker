using Coinbase.Messages;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Threading.Tasks;

namespace Coinbase
{
  public partial class CoinbaseBroker
  {
    public virtual Task<GetBestBidAskResponse> GetBestBidAskAsync(IList<string> productIds)
    {
      var subRoute = "/best_bid_ask";
      var query = string.Join("&", productIds.Select(o => $"product_ids={o}"));

      return SendAsync<GetBestBidAskResponse>(HttpMethod.Get, $"{subRoute}?{query}");
    }

    public virtual Task<GetProductBookResponse> GetProductBookAsync(string productId, int limit = 250)
    {
      var query = Build(new()
      {
        { "product_id", productId },
        { "limit", limit.ToString() }
      });

      return SendAsync<GetProductBookResponse>(HttpMethod.Get, $"/product_book{query}");
    }

    public virtual Task<ListProductsResponse> ListProductsAsync(int limit = 25, string productType = "SPOT")
    {
      var query = Build(new()
      {
        { "limit", limit.ToString() },
        { "product_type", productType }
      });

      return SendAsync<ListProductsResponse>(HttpMethod.Get, $"/products{query}");
    }

    public virtual Task<GetProductResponse> GetProductAsync(string productId)
    {
      return SendAsync<GetProductResponse>(HttpMethod.Get, $"/products/{productId}");
    }

    public virtual Task<GetProductCandlesResponse> GetProductCandlesAsync(string productId, string start, string end, string granularity)
    {
      var query = Build(new()
      {
        { "start", start },
        { "end", end },
        { "granularity", granularity }
      });

      return SendAsync<GetProductCandlesResponse>(HttpMethod.Get, $"/products/{productId}/candles{query}");
    }

    public virtual Task<GetMarketTradesResponse> GetMarketTradesAsync(string productId, int limit = 100)
    {
      var query = Build(new()
      {
        { "limit", limit.ToString() }
      });

      return SendAsync<GetMarketTradesResponse>(HttpMethod.Get, $"/products/{productId}/ticker{query}");
    }

    public virtual Task<GetServerTimeResponse> GetServerTimeAsync()
    {
      return SendAsync<GetServerTimeResponse>(HttpMethod.Get, "/time");
    }

    public Task<GetProductBookResponse> GetPublicProductBookAsync(string productId)
    {
      var query = Build(new() { { "product_id", productId } });
      return SendAsync<GetProductBookResponse>(HttpMethod.Get, $"/market/product_book{query}");
    }

    public Task<ListProductsResponse> ListPublicProductsAsync()
    {
      return SendAsync<ListProductsResponse>(HttpMethod.Get, "/market/products");
    }

    public Task<GetProductResponse> GetPublicProductAsync(string productId)
    {
      return SendAsync<GetProductResponse>(HttpMethod.Get, $"/market/products/{productId}");
    }

    public Task<GetProductCandlesResponse> GetPublicProductCandlesAsync(string productId, string start, string end, string granularity)
    {
      var query = Build(new()
      {
        { "start", start },
        { "end", end },
        { "granularity", granularity }
      });

      return SendAsync<GetProductCandlesResponse>(HttpMethod.Get, $"/market/products/{productId}/candles{query}");
    }

    public Task<GetMarketTradesResponse> GetPublicMarketTradesAsync(string productId)
    {
      return SendAsync<GetMarketTradesResponse>(HttpMethod.Get, $"/market/products/{productId}/ticker");
    }
  }
}
