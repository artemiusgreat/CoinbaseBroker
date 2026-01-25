using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.Json.Serialization;

namespace Coinbase.Messages.Subscriptions
{
  public class SubscribeRequest(string channel, params string[] productIds)
  {
    public string Channel { get; set; } = channel;
    public List<string> ProductIds { get; set; } = productIds?.ToList() ?? [];
  }

  public class UnsubscribeRequest(string channel, params string[] productIds)
  {
    public string Channel { get; set; } = channel;
    public List<string> ProductIds { get; set; } = productIds?.ToList() ?? [];
  }

  internal class SubscribeMessage
  {
    [JsonPropertyName("type")]
    public string Type { get; set; }

    [JsonPropertyName("product_ids")]
    public List<string> ProductIds { get; set; }

    [JsonPropertyName("channel")]
    public string Channel { get; set; }

    [JsonPropertyName("jwt")]
    public string Jwt { get; set; }
  }

  internal class UnsubscribeMessage
  {
    [JsonPropertyName("type")]
    public string Type { get; set; }

    [JsonPropertyName("product_ids")]
    public List<string> ProductIds { get; set; }

    [JsonPropertyName("channel")]
    public string Channel { get; set; }

    [JsonPropertyName("jwt")]
    public string Jwt { get; set; }
  }

  internal class JwtHeader
  {
    [JsonPropertyName("alg")]
    public string Alg { get; set; }

    [JsonPropertyName("kid")]
    public string Kid { get; set; }

    [JsonPropertyName("nonce")]
    public string Nonce { get; set; }
  }

  internal class JwtPayload
  {
    [JsonPropertyName("sub")]
    public string Sub { get; set; }

    [JsonPropertyName("iss")]
    public string Iss { get; set; }

    [JsonPropertyName("nbf")]
    public long Nbf { get; set; }

    [JsonPropertyName("exp")]
    public long Exp { get; set; }
  }

  public class HeartbeatResponse
  {
    [JsonPropertyName("channel")]
    public string Channel { get; set; }

    [JsonPropertyName("client_id")]
    public string ClientId { get; set; }

    [JsonPropertyName("timestamp")]
    public DateTime Timestamp { get; set; }

    [JsonPropertyName("sequence_num")]
    public long SequenceNum { get; set; }

    [JsonPropertyName("events")]
    public List<HeartbeatEvent> Events { get; set; }
  }

  public class HeartbeatEvent
  {
    [JsonPropertyName("current_time")]
    public DateTime CurrentTime { get; set; }

    [JsonPropertyName("heartbeat_counter")]
    public long HeartbeatCounter { get; set; }
  }

  public class CandlesResponse
  {
    [JsonPropertyName("channel")]
    public string Channel { get; set; }

    [JsonPropertyName("client_id")]
    public string ClientId { get; set; }

    [JsonPropertyName("timestamp")]
    public DateTime Timestamp { get; set; }

    [JsonPropertyName("sequence_num")]
    public long SequenceNum { get; set; }

    [JsonPropertyName("events")]
    public List<CandleEvent> Events { get; set; }
  }

  public class CandleEvent
  {
    [JsonPropertyName("type")]
    public string Type { get; set; }

    [JsonPropertyName("candles")]
    public List<Candle> Candles { get; set; }
  }

  public class Candle
  {
    [JsonPropertyName("start")]
    public string Start { get; set; }

    [JsonPropertyName("high")]
    public string High { get; set; }

    [JsonPropertyName("low")]
    public string Low { get; set; }

    [JsonPropertyName("open")]
    public string Open { get; set; }

    [JsonPropertyName("close")]
    public string Close { get; set; }

    [JsonPropertyName("volume")]
    public string Volume { get; set; }

    [JsonPropertyName("product_id")]
    public string ProductId { get; set; }
  }

  public class MarketTradesResponse
  {
    [JsonPropertyName("channel")]
    public string Channel { get; set; }

    [JsonPropertyName("client_id")]
    public string ClientId { get; set; }

    [JsonPropertyName("timestamp")]
    public DateTime Timestamp { get; set; }

    [JsonPropertyName("sequence_num")]
    public long SequenceNum { get; set; }

    [JsonPropertyName("events")]
    public List<MarketTradeEvent> Events { get; set; }
  }

  public class MarketTradeEvent
  {
    [JsonPropertyName("type")]
    public string Type { get; set; }

    [JsonPropertyName("trades")]
    public List<MarketTrade> Trades { get; set; }
  }

  public class MarketTrade
  {
    [JsonPropertyName("trade_id")]
    public string TradeId { get; set; }

    [JsonPropertyName("product_id")]
    public string ProductId { get; set; }

    [JsonPropertyName("price")]
    public string Price { get; set; }

    [JsonPropertyName("size")]
    public string Size { get; set; }

    [JsonPropertyName("side")]
    public string Side { get; set; }

    [JsonPropertyName("time")]
    public DateTime Time { get; set; }
  }

  public class StatusResponse
  {
    [JsonPropertyName("channel")]
    public string Channel { get; set; }

    [JsonPropertyName("client_id")]
    public string ClientId { get; set; }

    [JsonPropertyName("timestamp")]
    public DateTime Timestamp { get; set; }

    [JsonPropertyName("sequence_num")]
    public long SequenceNum { get; set; }

    [JsonPropertyName("events")]
    public List<StatusEvent> Events { get; set; }
  }

  public class StatusEvent
  {
    [JsonPropertyName("type")]
    public string Type { get; set; }

    [JsonPropertyName("products")]
    public List<ProductStatus> Products { get; set; }
  }

  public class ProductStatus
  {
    [JsonPropertyName("product_type")]
    public string ProductType { get; set; }

    [JsonPropertyName("id")]
    public string Id { get; set; }

    [JsonPropertyName("base_currency")]
    public string BaseCurrency { get; set; }

    [JsonPropertyName("quote_currency")]
    public string QuoteCurrency { get; set; }

    [JsonPropertyName("base_increment")]
    public string BaseIncrement { get; set; }

    [JsonPropertyName("quote_increment")]
    public string QuoteIncrement { get; set; }

    [JsonPropertyName("display_name")]
    public string DisplayName { get; set; }

    [JsonPropertyName("status")]
    public string Status { get; set; }

    [JsonPropertyName("status_message")]
    public string StatusMessage { get; set; }

    [JsonPropertyName("min_market_funds")]
    public string MinMarketFunds { get; set; }
  }

  public class TickerResponse
  {
    [JsonPropertyName("channel")]
    public string Channel { get; set; }

    [JsonPropertyName("client_id")]
    public string ClientId { get; set; }

    [JsonPropertyName("timestamp")]
    public DateTime Timestamp { get; set; }

    [JsonPropertyName("sequence_num")]
    public long SequenceNum { get; set; }

    [JsonPropertyName("events")]
    public List<TickerEvent> Events { get; set; }
  }

  public class TickerEvent
  {
    [JsonPropertyName("type")]
    public string Type { get; set; }

    [JsonPropertyName("tickers")]
    public List<Ticker> Tickers { get; set; }
  }

  public class Ticker
  {
    [JsonPropertyName("type")]
    public string Type { get; set; }

    [JsonPropertyName("product_id")]
    public string ProductId { get; set; }

    [JsonPropertyName("price")]
    public string Price { get; set; }

    [JsonPropertyName("volume_24_h")]
    public string Volume24H { get; set; }

    [JsonPropertyName("low_24_h")]
    public string Low24H { get; set; }

    [JsonPropertyName("high_24_h")]
    public string High24H { get; set; }

    [JsonPropertyName("low_52_w")]
    public string Low52W { get; set; }

    [JsonPropertyName("high_52_w")]
    public string High52W { get; set; }

    [JsonPropertyName("price_percent_chg_24_h")]
    public string PricePercentChg24H { get; set; }

    [JsonPropertyName("best_bid")]
    public string BestBid { get; set; }

    [JsonPropertyName("best_bid_quantity")]
    public string BestBidQuantity { get; set; }

    [JsonPropertyName("best_ask")]
    public string BestAsk { get; set; }

    [JsonPropertyName("best_ask_quantity")]
    public string BestAskQuantity { get; set; }
  }

  public class TickerBatchResponse
  {
    [JsonPropertyName("channel")]
    public string Channel { get; set; }

    [JsonPropertyName("client_id")]
    public string ClientId { get; set; }

    [JsonPropertyName("timestamp")]
    public DateTime Timestamp { get; set; }

    [JsonPropertyName("sequence_num")]
    public long SequenceNum { get; set; }

    [JsonPropertyName("events")]
    public List<TickerEvent> Events { get; set; }
  }

  public class Level2Response
  {
    [JsonPropertyName("channel")]
    public string Channel { get; set; }

    [JsonPropertyName("client_id")]
    public string ClientId { get; set; }

    [JsonPropertyName("timestamp")]
    public DateTime Timestamp { get; set; }

    [JsonPropertyName("sequence_num")]
    public long SequenceNum { get; set; }

    [JsonPropertyName("events")]
    public List<Level2Event> Events { get; set; }
  }

  public class Level2Event
  {
    [JsonPropertyName("type")]
    public string Type { get; set; }

    [JsonPropertyName("product_id")]
    public string ProductId { get; set; }

    [JsonPropertyName("updates")]
    public List<Level2Update> Updates { get; set; }
  }

  public class Level2Update
  {
    [JsonPropertyName("side")]
    public string Side { get; set; }

    [JsonPropertyName("event_time")]
    public DateTime EventTime { get; set; }

    [JsonPropertyName("price_level")]
    public string PriceLevel { get; set; }

    [JsonPropertyName("new_quantity")]
    public string NewQuantity { get; set; }
  }

  public class UserResponse
  {
    [JsonPropertyName("channel")]
    public string Channel { get; set; }

    [JsonPropertyName("client_id")]
    public string ClientId { get; set; }

    [JsonPropertyName("timestamp")]
    public DateTime Timestamp { get; set; }

    [JsonPropertyName("sequence_num")]
    public long SequenceNum { get; set; }

    [JsonPropertyName("events")]
    public List<UserEvent> Events { get; set; }
  }

  public class UserEvent
  {
    [JsonPropertyName("type")]
    public string Type { get; set; }

    [JsonPropertyName("orders")]
    public List<UserOrder> Orders { get; set; }
  }

  public class UserOrder
  {
    [JsonPropertyName("order_id")]
    public string OrderId { get; set; }

    [JsonPropertyName("client_order_id")]
    public string ClientOrderId { get; set; }

    [JsonPropertyName("cumulative_quantity")]
    public string CumulativeQuantity { get; set; }

    [JsonPropertyName("leaves_quantity")]
    public string LeavesQuantity { get; set; }

    [JsonPropertyName("avg_price")]
    public string AvgPrice { get; set; }

    [JsonPropertyName("total_fees")]
    public string TotalFees { get; set; }

    [JsonPropertyName("status")]
    public string Status { get; set; }

    [JsonPropertyName("product_id")]
    public string ProductId { get; set; }

    [JsonPropertyName("creation_time")]
    public DateTime CreationTime { get; set; }

    [JsonPropertyName("order_side")]
    public string OrderSide { get; set; }

    [JsonPropertyName("order_type")]
    public string OrderType { get; set; }
  }

  public class SubscriptionsResponse
  {
    [JsonPropertyName("channel")]
    public string Channel { get; set; }

    [JsonPropertyName("client_id")]
    public string ClientId { get; set; }

    [JsonPropertyName("timestamp")]
    public DateTime Timestamp { get; set; }

    [JsonPropertyName("sequence_num")]
    public long SequenceNum { get; set; }

    [JsonPropertyName("events")]
    public List<SubscriptionEvent> Events { get; set; }
  }

  public class SubscriptionEvent
  {
    [JsonPropertyName("subscriptions")]
    public Dictionary<string, List<string>> Subscriptions { get; set; }
  }

  public static class Channels
  {
    public const string Heartbeats = "heartbeats";
    public const string Candles = "candles";
    public const string MarketTrades = "market_trades";
    public const string Status = "status";
    public const string Ticker = "ticker";
    public const string TickerBatch = "ticker_batch";
    public const string Level2 = "level2";
    public const string User = "user";
  }
}
