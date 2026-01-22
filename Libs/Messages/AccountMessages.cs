using System.Collections.Generic;
using System.Text.Json.Serialization;

namespace Coinbase.Messages
{
  public class ListAccountsResponse
  {
    [JsonPropertyName("accounts")]
    public List<Account> Accounts { get; set; }
    [JsonPropertyName("has_next")]
    public bool HasNext { get; set; }
    [JsonPropertyName("cursor")]
    public string Cursor { get; set; }
    [JsonPropertyName("size")]
    public int Size { get; set; }
  }

  public class AccountResponse
  {
    [JsonPropertyName("account")]
    public Account Account { get; set; }
  }

  public class Account
  {
    [JsonPropertyName("uuid")]
    public string Uuid { get; set; }
    [JsonPropertyName("name")]
    public string Name { get; set; }
    [JsonPropertyName("currency")]
    public string Currency { get; set; }
    [JsonPropertyName("available_balance")]
    public Balance AvailableBalance { get; set; }
    [JsonPropertyName("hold")]
    public Balance Hold { get; set; }
  }

  public class Balance
  {
    [JsonPropertyName("value")]
    public string Value { get; set; }
    [JsonPropertyName("currency")]
    public string Currency { get; set; }
  }
}
