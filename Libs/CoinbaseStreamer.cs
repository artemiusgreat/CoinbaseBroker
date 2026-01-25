using Coinbase.Messages.Subscriptions;
using Coinbase.Services;
using System;
using System.Collections.Generic;
using System.Net.WebSockets;
using System.Text;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;

namespace Coinbase
{
  public class CoinbaseStreamer : IDisposable
  {
    protected string apiKey;
    protected string apiSecret;
    protected string WebSocketUrl = "wss://advanced-trade-ws.coinbase.com";
    protected MapService mapper = new();
    protected ClientWebSocket streamer;
    protected CancellationTokenSource cts;
    protected Dictionary<string, Action<string>> messengers = new();

    public virtual Action<Exception> OnError { get; set; }
    public virtual Action OnDisconnect { get; set; }

    public CoinbaseStreamer(string apiKey, string apiSecret)
    {
      this.apiKey = apiKey;
      this.apiSecret = apiSecret;
    }

    public virtual async Task ConnectAsync()
    {
      streamer = new ClientWebSocket();
      cts = new CancellationTokenSource();

      await streamer.ConnectAsync(new Uri(WebSocketUrl), cts.Token);

      _ = Task.Run(Receive);
    }

    public virtual async Task<bool> SubscribeAsync<T>(SubscribeRequest request, Action<T> action)
    {
      var creds = CoinbaseCredentials.Generate(apiKey, apiSecret);
      var message = new SubscribeMessage
      {
        Type = "subscribe",
        ProductIds = request.ProductIds,
        Channel = request.Channel,
        Jwt = creds
      };

      messengers[request.Channel] = o => action(JsonSerializer.Deserialize<T>(o));

      return await SendMessageAsync(message);
    }

    public virtual async Task<bool> UnsubscribeAsync(UnsubscribeRequest request)
    {
      var creds = CoinbaseCredentials.Generate(apiKey, apiSecret);
      var message = new UnsubscribeMessage
      {
        Type = "unsubscribe",
        ProductIds = request.ProductIds,
        Channel = request.Channel,
        Jwt = creds
      };

      return await SendMessageAsync(message);
    }

    protected virtual async Task<bool> SendMessageAsync<T>(T message) where T : class
    {
      try
      {
        var content = JsonSerializer.Serialize(message, mapper.Options);
        var o = Encoding.UTF8.GetBytes(content);

        await streamer.SendAsync(new ArraySegment<byte>(o), WebSocketMessageType.Text, true, cts.Token);

        return true;
      }
      catch (Exception e)
      {
        OnError?.Invoke(e);
      }

      return false;
    }

    protected virtual async Task Receive()
    {
      var content = new byte[1024 * 16];
      var message = new StringBuilder();

      try
      {
        while (streamer.State is WebSocketState.Open && !cts.Token.IsCancellationRequested)
        {
          WebSocketReceiveResult result;

          do
          {
            result = await streamer.ReceiveAsync(new ArraySegment<byte>(content), cts.Token);

            if (result.MessageType is WebSocketMessageType.Close)
            {
              await streamer.CloseAsync(WebSocketCloseStatus.NormalClosure, string.Empty, CancellationToken.None);
              OnDisconnect?.Invoke();
              return;
            }

            message.Append(Encoding.UTF8.GetString(content, 0, result.Count));

          } while (!result.EndOfMessage);

          ProcessMessage($"{message}");

          message.Clear();
        }
      }
      catch (Exception e)
      {
        OnError?.Invoke(e);
      }
    }

    protected virtual void ProcessMessage(string message)
    {
      try
      {
        using (var doc = JsonDocument.Parse(message))
        {
          if (doc.RootElement.TryGetProperty("channel", out var channel) && messengers.TryGetValue($"{channel}", out var action))
          {
            action(message);
          }
        }
      }
      catch (Exception e)
      {
        OnError?.Invoke(e);
      }
    }

    public virtual async Task DisconnectAsync()
    {
      if (streamer?.State is WebSocketState.Open)
      {
        await streamer.CloseAsync(WebSocketCloseStatus.NormalClosure, "Closing", CancellationToken.None);
      }

      cts?.Cancel();
    }

    public virtual void Dispose()
    {
      streamer?.Dispose();
      cts?.Dispose();
    }
  }
}
