using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;

namespace Coinbase.Messages
{
  public class GetBestBidAskResponse
  {
    [JsonPropertyName("pricebooks")]
    public List<PriceBookEntry> Pricebooks { get; set; }
  }

  public class PriceBookEntry
  {
    [JsonPropertyName("product_id")]
    public string ProductId { get; set; }
    [JsonPropertyName("bids")]
    public List<OrderLevel> Bids { get; set; }
    [JsonPropertyName("asks")]
    public List<OrderLevel> Asks { get; set; }
    [JsonPropertyName("time")]
    public DateTime Time { get; set; }
  }

  public class OrderLevel
  {
    [JsonPropertyName("price")]
    public string Price { get; set; }
    [JsonPropertyName("size")]
    public string Size { get; set; }
  }

  public class GetProductBookResponse : GetBestBidAskResponse { }

  public class ListProductsResponse
  {
    [JsonPropertyName("products")]
    public List<Product> Products { get; set; }
  }

  public class GetProductResponse : Product { }

  public class Product
  {
    [JsonPropertyName("product_id")]
    public string ProductId { get; set; }
    [JsonPropertyName("price")]
    public string Price { get; set; }
    [JsonPropertyName("price_percentage_change_24h")]
    public string PricePercentageChange24h { get; set; }
    [JsonPropertyName("volume_24h")]
    public string Volume24h { get; set; }
    [JsonPropertyName("volume_percentage_change_24h")]
    public string VolumePercentageChange24h { get; set; }
    [JsonPropertyName("base_increment")]
    public string BaseIncrement { get; set; }
    [JsonPropertyName("quote_increment")]
    public string QuoteIncrement { get; set; }
    [JsonPropertyName("quote_min_size")]
    public string QuoteMinSize { get; set; }
    [JsonPropertyName("quote_max_size")]
    public string QuoteMaxSize { get; set; }
    [JsonPropertyName("base_min_size")]
    public string BaseMinSize { get; set; }
    [JsonPropertyName("base_max_size")]
    public string BaseMaxSize { get; set; }
    [JsonPropertyName("base_name")]
    public string BaseName { get; set; }
    [JsonPropertyName("quote_name")]
    public string QuoteName { get; set; }
    [JsonPropertyName("status")]
    public string Status { get; set; }
    [JsonPropertyName("cancel_only")]
    public bool CancelOnly { get; set; }
    [JsonPropertyName("limit_only")]
    public bool LimitOnly { get; set; }
    [JsonPropertyName("post_only")]
    public bool PostOnly { get; set; }
    [JsonPropertyName("trading_disabled")]
    public bool TradingDisabled { get; set; }
  }

  public class GetProductCandlesResponse
  {
    [JsonPropertyName("candles")]
    public List<Candle> Candles { get; set; }
  }

  public class Candle
  {
    [JsonPropertyName("start")]
    public string Start { get; set; } // Unix timestamp
    [JsonPropertyName("low")]
    public string Low { get; set; }
    [JsonPropertyName("high")]
    public string High { get; set; }
    [JsonPropertyName("open")]
    public string Open { get; set; }
    [JsonPropertyName("close")]
    public string Close { get; set; }
    [JsonPropertyName("volume")]
    public string Volume { get; set; }
  }

  public class GetMarketTradesResponse
  {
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
    [JsonPropertyName("time")]
    public DateTime Time { get; set; }
    [JsonPropertyName("side")]
    public string Side { get; set; }
  }
}
