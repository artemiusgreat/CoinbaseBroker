using Coinbase.Messages;
using System.Net.Http;
using System.Threading.Tasks;

namespace Coinbase
{
  public partial class CoinbaseBroker
  {
    public virtual Task<ListPaymentMethodsResponse> ListPaymentMethodsAsync()
    {
      return SendAsync<ListPaymentMethodsResponse>(HttpMethod.Get, "/payment_methods");
    }

    public virtual Task<GetPaymentMethodResponse> GetPaymentMethodAsync(string paymentMethodId)
    {
      return SendAsync<GetPaymentMethodResponse>(HttpMethod.Get, $"/payment_methods/{paymentMethodId}");
    }

    public virtual Task<GetApiKeyPermissionsResponse> GetApiKeyPermissionsAsync()
    {
      return SendAsync<GetApiKeyPermissionsResponse>(HttpMethod.Get, "/key_permissions");
    }
  }
}
