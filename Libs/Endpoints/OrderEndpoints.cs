using Coinbase.Messages;
using System.Net.Http;
using System.Threading.Tasks;

namespace Coinbase
{
  public partial class CoinbaseBroker
  {
    public virtual Task<CreateOrderResponse> CreateOrderAsync(CreateOrderRequest order)
    {
      return SendAsync<CreateOrderResponse>(HttpMethod.Post, "/orders", order);
    }

    public virtual Task<CancelOrdersResponse> CancelOrdersAsync(CancelOrdersRequest request)
    {
      return SendAsync<CancelOrdersResponse>(HttpMethod.Post, "/orders/batch_cancel", request);
    }

    public virtual Task<ListOrdersResponse> ListOrdersAsync(string productId = null, string orderStatus = null, int limit = 25)
    {
      var query = Build(new()
      {
        { "limit", $"{limit}" },
        { "product_id", productId },
        { "order_status", orderStatus }
      });

      return SendAsync<ListOrdersResponse>(HttpMethod.Get, $"/orders/historical/batch{query}");
    }

    public virtual Task<ListFillsResponse> ListFillsAsync(string orderId = null, string productId = null)
    {
      var query = Build(new()
      {
        { "order_id", orderId },
        { "product_id", productId }
      });
      return SendAsync<ListFillsResponse>(HttpMethod.Get, $"/orders/historical/fills{query}");
    }

    public virtual Task<GetOrderResponse> GetOrderAsync(string orderId)
    {
      return SendAsync<GetOrderResponse>(HttpMethod.Get, $"/orders/historical/{orderId}");
    }

    public virtual Task<PreviewOrderResponse> PreviewOrdersAsync(PreviewOrderRequest request)
    {
      return SendAsync<PreviewOrderResponse>(HttpMethod.Post, "/orders/preview", request);
    }
  }
}
