using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization;
using System.Threading.Tasks;

namespace Coinbase
{
  public class CoinbaseResponse<T>
  {
  }

  public partial class CoinbaseBroker
  {
    protected string apiKey;
    protected string apiSecret;
    protected string route = "https://api.coinbase.com/api/v3/brokerage";
    protected JsonSerializerOptions parserOptions = new() { DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull };
    protected HttpClient sender = new();

    public CoinbaseBroker(string apiKey, string apiSecret)
    {
      this.apiKey = apiKey;
      this.apiSecret = apiSecret;
    }

    protected string Build(Dictionary<string, string> parameters)
    {
      var rows = parameters
        .Where(o => string.IsNullOrEmpty(o.Value) is false)
        .Select(o => $"{o.Key}={o.Value}")
        .ToList();

      if (rows.Count is 0)
      {
        return string.Empty;
      }

      return $"?{string.Join("&", rows)}";
    }

    protected async Task<T> SendAsync<T>(HttpMethod method, string endpoint, object body = null)
    {
      var uri = new Uri(route + endpoint);
      var request = new HttpRequestMessage(method, uri);
      var secret = CoinbaseCredentials.Parse(apiSecret);
      var token = CoinbaseCredentials.Generate(apiKey, secret, $"{method.Method} {uri.Host + uri.AbsolutePath}");

      request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", token);

      if (body is not null)
      {
        request.Content = new StringContent(JsonSerializer.Serialize(body, parserOptions), Encoding.UTF8, "application/json");
      }

      var response = await sender.SendAsync(request);
      var content = await response.Content.ReadAsStringAsync();

      if (!response.IsSuccessStatusCode)
      {
        throw new Exception($"Coinbase API Error: {response.StatusCode} - {content}");
      }

      return JsonSerializer.Deserialize<T>(content);
    }
  }
}
