using CryptoExchange.Net.Attributes;
using CryptoExchange.Net.Converters.SystemTextJson;
using System.Text.Json.Serialization;

namespace DeepCoin.Net.Enums;

/// <summary>
/// Account balance type
/// </summary>
[JsonConverter(typeof(EnumConverter<AccountBalanceType>))]
public enum AccountBalanceType
{
    /// <summary>
    /// ["<c>funding</c>"] Funding
    /// </summary>
    [Map("funding")]
    Funding,
    /// <summary>
    /// ["<c>spot</c>"] Spot
    /// </summary>
    [Map("spot")]
    Spot,
    /// <summary>
    /// ["<c>swap</c>"] Futures
    /// </summary>
    [Map("swap")]
    Futures,
}
