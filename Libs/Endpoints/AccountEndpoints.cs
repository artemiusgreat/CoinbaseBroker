using Coinbase.Messages;
using System.Net.Http;
using System.Threading.Tasks;

namespace Coinbase
{
  public partial class CoinbaseBroker
  {
    public virtual Task<ListAccountsResponse> ListAccountsAsync(int limit = 25, string cursor = null)
    {
      var query = Build(new()
      {
        { "limit", limit.ToString() },
        { "cursor", cursor }
      });

      return SendAsync<ListAccountsResponse>(HttpMethod.Get, $"/accounts{query}");
    }

    public virtual Task<AccountResponse> GetAccountAsync(string accountId)
    {
      return SendAsync<AccountResponse>(HttpMethod.Get, $"/accounts/{accountId}");
    }
  }
}
