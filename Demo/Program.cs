using Coinbase;
using System;
using System.Threading.Tasks;

namespace Demo
{
  class Program
  {
    static async Task Main(string[] args)
    {
      var apiKey = "";
      var apiSecret = "";
      var client = new CoinbaseBroker(apiKey, apiSecret);
      var time = await client.GetServerTimeAsync();
      var accounts = await client.ListAccountsAsync(limit: 10);
      var accountId = accounts.Accounts[0].Uuid;
      var accountDetails = await client.GetAccountAsync(accountId);
      var product = await client.GetProductAsync("BTC-USD");
      var bidAsk = await client.GetBestBidAskAsync(["BTC-USD", "ETH-USD"]);
      var end = DateTimeOffset.UtcNow.ToUnixTimeSeconds().ToString();
      var start = DateTimeOffset.UtcNow.AddHours(-24).ToUnixTimeSeconds().ToString();
      var bars = await client.GetProductCandlesAsync("BTC-USD", start, end, "ONE_HOUR");

      /*
      var orderRequest = new CreateOrderRequest
      {
          ClientOrderId = Guid.NewGuid().ToString(),
          ProductId = "BTC-USD",
          Side = OrderSide.BUY,
          OrderConfiguration = new OrderConfiguration
          {
              LimitGtc = new LimitGtc
              {
                  BaseSize = "0.001", // Amount of BTC
                  LimitPrice = "20000.00", // Price in USD
                  PostOnly = true
              }
          }
      };

      var createOrderResponse = await client.CreateOrderAsync(orderRequest);
      if (createOrderResponse.Success)
      {
          Console.WriteLine($"Order Created! ID: {createOrderResponse.OrderId}");
      }
      else
      {
          Console.WriteLine($"Order Failed: {createOrderResponse.ErrorResponse}");
      }
      */

      var orders = await client.ListOrdersAsync(orderStatus: "OPEN");
      var portfolios = await client.ListPortfoliosAsync();
      var futuresBalance = await client.GetFuturesBalanceSummaryAsync();
    }
  }
}
