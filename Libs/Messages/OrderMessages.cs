using Coinbase.Enums;
using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;

namespace Coinbase.Messages
{
  public class CreateOrderRequest
  {
    [JsonPropertyName("client_order_id")]
    public string ClientOrderId { get; set; }
    [JsonPropertyName("product_id")]
    public string ProductId { get; set; }
    [JsonPropertyName("side")]
    public OrderSide Side { get; set; }
    [JsonPropertyName("order_configuration")]
    public OrderConfiguration OrderConfiguration { get; set; }
  }

  public class OrderConfiguration
  {
    [JsonPropertyName("market_market_ioc")]
    public MarketIoc MarketIoc { get; set; }
    [JsonPropertyName("limit_limit_gtc")]
    public LimitGtc LimitGtc { get; set; }
    [JsonPropertyName("limit_limit_gtd")]
    public LimitGtd LimitGtd { get; set; }
    [JsonPropertyName("stop_limit_stop_limit_gtc")]
    public StopLimitGtc StopLimitGtc { get; set; }
  }

  public class MarketIoc
  {
    [JsonPropertyName("quote_size")]
    public string QuoteSize { get; set; }
    [JsonPropertyName("base_size")]
    public string BaseSize { get; set; }
  }

  public class LimitGtc
  {
    [JsonPropertyName("base_size")]
    public string BaseSize { get; set; }
    [JsonPropertyName("limit_price")]
    public string LimitPrice { get; set; }
    [JsonPropertyName("post_only")]
    public bool PostOnly { get; set; }
  }

  public class LimitGtd : LimitGtc
  {
    [JsonPropertyName("end_time")]
    public DateTime EndTime { get; set; }
  }

  public class StopLimitGtc
  {
    [JsonPropertyName("base_size")]
    public string BaseSize { get; set; }
    [JsonPropertyName("limit_price")]
    public string LimitPrice { get; set; }
    [JsonPropertyName("stop_price")]
    public string StopPrice { get; set; }
    [JsonPropertyName("stop_direction")]
    public string StopDirection { get; set; } // STOP_DIRECTION_STOP_UP or STOP_DIRECTION_STOP_DOWN
  }

  public class CreateOrderResponse
  {
    [JsonPropertyName("success")]
    public bool Success { get; set; }
    [JsonPropertyName("order_id")]
    public string OrderId { get; set; }
    [JsonPropertyName("success_response")]
    public object SuccessResponse { get; set; }
    [JsonPropertyName("error_response")]
    public object ErrorResponse { get; set; }
  }

  public class CancelOrdersRequest
  {
    [JsonPropertyName("order_ids")]
    public List<string> OrderIds { get; set; }
  }

  public class CancelOrdersResponse
  {
    [JsonPropertyName("results")]
    public List<CancelOrderResult> Results { get; set; }
  }

  public class CancelOrderResult
  {
    [JsonPropertyName("success")]
    public bool Success { get; set; }
    [JsonPropertyName("failure_reason")]
    public string FailureReason { get; set; }
    [JsonPropertyName("order_id")]
    public string OrderId { get; set; }
  }

  public class ListOrdersResponse
  {
    [JsonPropertyName("orders")]
    public List<Order> Orders { get; set; }
    [JsonPropertyName("has_next")]
    public bool HasNext { get; set; }
    [JsonPropertyName("cursor")]
    public string Cursor { get; set; }
  }

  public class GetOrderResponse
  {
    [JsonPropertyName("order")]
    public Order Order { get; set; }
  }

  public class Order
  {
    [JsonPropertyName("order_id")]
    public string OrderId { get; set; }
    [JsonPropertyName("product_id")]
    public string ProductId { get; set; }
    [JsonPropertyName("user_id")]
    public string UserId { get; set; }
    [JsonPropertyName("order_configuration")]
    public OrderConfiguration OrderConfiguration { get; set; }
    [JsonPropertyName("side")]
    public OrderSide Side { get; set; }
    [JsonPropertyName("status")]
    public OrderStatus Status { get; set; }
    [JsonPropertyName("filled_size")]
    public string FilledSize { get; set; }
    [JsonPropertyName("average_filled_price")]
    public string AverageFilledPrice { get; set; }
    [JsonPropertyName("created_time")]
    public DateTime CreatedTime { get; set; }
  }

  public class ListFillsResponse
  {
    [JsonPropertyName("fills")]
    public List<Fill> Fills { get; set; }
    [JsonPropertyName("cursor")]
    public string Cursor { get; set; }
  }

  public class Fill
  {
    [JsonPropertyName("entry_id")]
    public string EntryId { get; set; }
    [JsonPropertyName("trade_id")]
    public string TradeId { get; set; }
    [JsonPropertyName("order_id")]
    public string OrderId { get; set; }
    [JsonPropertyName("trade_time")]
    public DateTime TradeTime { get; set; }
    [JsonPropertyName("trade_type")]
    public string TradeType { get; set; } // FILL
    [JsonPropertyName("price")]
    public string Price { get; set; }
    [JsonPropertyName("size")]
    public string Size { get; set; }
    [JsonPropertyName("commission")]
    public string Commission { get; set; }
    [JsonPropertyName("product_id")]
    public string ProductId { get; set; }
  }

  public class PreviewOrderRequest : CreateOrderRequest { }
  public class PreviewOrderResponse
  {
    [JsonPropertyName("order_total")]
    public string OrderTotal { get; set; }
    [JsonPropertyName("commission_total")]
    public string CommissionTotal { get; set; }
    [JsonPropertyName("errs")]
    public List<object> Errs { get; set; }
    [JsonPropertyName("warning")]
    public List<object> Warning { get; set; }
    [JsonPropertyName("quote_size")]
    public string QuoteSize { get; set; }
    [JsonPropertyName("base_size")]
    public string BaseSize { get; set; }
    [JsonPropertyName("best_bid")]
    public string BestBid { get; set; }
    [JsonPropertyName("best_ask")]
    public string BestAsk { get; set; }
  }
}
