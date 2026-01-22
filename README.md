# Coinbase API wrapper

Minimalistic async wrapper around Coinbase Advanced Trade API. 
A part of a trading framework [Terminal](https://github.com/Indemos/Terminal).

# Status 

![GitHub Workflow Status (with event)](https://img.shields.io/github/actions/workflow/status/Indemos/Terminal/dotnet.yml?event=push)
![GitHub](https://img.shields.io/github/license/Indemos/Terminal)
![GitHub](https://img.shields.io/badge/system-Windows%20%7C%20Linux%20%7C%20Mac-blue)

# Nuget 

`dotnet add package CoinbaseBroker`

# Usage 

```C#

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
var orders = await client.ListOrdersAsync(orderStatus: "OPEN");
var portfolios = await client.ListPortfoliosAsync();
var futuresBalance = await client.GetFuturesBalanceSummaryAsync();

```