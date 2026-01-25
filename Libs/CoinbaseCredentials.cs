using Jose;
using System;
using System.Collections.Generic;
using System.Security.Cryptography;

namespace Coinbase
{
  public class CoinbaseCredentials
  {
    public static string Generate(string apiKey, string apiSecret, string uri = null)
    {
      using (var code = ECDsa.Create())
      {
        var now = DateTimeOffset.UtcNow.ToUnixTimeSeconds();
        var secretBytes = Convert.FromBase64String(apiSecret);
        var content = new Dictionary<string, object>
        {
          { "iss", "coinbase-cloud" },
          { "sub", apiKey },
          { "nbf", now - 5 },
          { "exp", now + 120 }
        };

        var extraHeaders = new Dictionary<string, object>
        {
          { "kid", apiKey },
          { "nonce", $"{Guid.NewGuid():N}" },
          { "typ", "JWT" }
        };

        code.ImportECPrivateKey(secretBytes, out _);

        if (uri is not null)
        {
          content["uri"] = uri;
        }

        return JWT.Encode(content, code, JwsAlgorithm.ES256, extraHeaders);
      }
    }

    public static string Parse(string secret)
    {
      List<string> secretLines = [.. secret.Split('\n', StringSplitOptions.RemoveEmptyEntries)];

      secretLines.RemoveAt(0);
      secretLines.RemoveAt(secretLines.Count - 1);

      return string.Join("", secretLines);
    }
  }
}
