using Coinbase;
using Coinbase.Enums;
using Coinbase.Messages;
using Coinbase.Messages.Subscriptions;
using System;
using System.Text.Json;
using System.Threading.Tasks;

namespace Demo
{
  class Program
  {
    static async Task Main(string[] args)
    {
      var apiKey = "";
      var apiSecret = "";
      var sender = new CoinbaseBroker(apiKey, apiSecret);
      var time = await sender.GetServerTimeAsync();
      var accounts = await sender.ListAccountsAsync(limit: 10);
      var accountId = accounts.Accounts[0].Uuid;
      var accountDetails = await sender.GetAccountAsync(accountId);
      var product = await sender.GetProductAsync("BTC-USD");
      var bidAsk = await sender.GetBestBidAskAsync(["BTC-USD", "ETH-USD"]);
      var end = DateTimeOffset.UtcNow.ToUnixTimeSeconds().ToString();
      var start = DateTimeOffset.UtcNow.AddHours(-24).ToUnixTimeSeconds().ToString();
      var bars = await sender.GetProductCandlesAsync("BTC-USD", start, end, "ONE_HOUR");
      //var orderRequest = new CreateOrderRequest
      //{
      //  ClientOrderId = Guid.NewGuid().ToString(),
      //  ProductId = "BTC-USD",
      //  Side = OrderSide.BUY,
      //  OrderConfiguration = new OrderConfiguration
      //  {
      //    LimitGtc = new LimitGtc
      //    {
      //      BaseSize = "0.001", // Amount of BTC
      //      LimitPrice = "20000.00", // Price in USD
      //      PostOnly = true
      //    }
      //  }
      //};

      //var createOrderResponse = await sender.CreateOrderAsync(orderRequest);
      var orders = await sender.ListOrdersAsync(orderStatus: "OPEN");
      var portfolios = await sender.ListPortfoliosAsync();
      var futuresBalance = await sender.GetFuturesBalanceSummaryAsync();

      // Subscriptions

      var streamer = new CoinbaseStreamer(apiKey, CoinbaseCredentials.Parse(apiSecret));

      await streamer.ConnectAsync();
      await streamer.SubscribeAsync<TickerResponse>(new SubscribeRequest(Channels.Ticker, "BTC-USD", "ETH-USD"), (msg) => Console.WriteLine(JsonSerializer.Serialize(msg)));

      Console.ReadKey();
    }
  }
}
