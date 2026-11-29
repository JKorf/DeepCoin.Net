using CryptoExchange.Net.Attributes;
using CryptoExchange.Net.Converters.SystemTextJson;
using System.Text.Json.Serialization;

namespace DeepCoin.Net.Enums;

/// <summary>
/// Trigger order type
/// </summary>
[JsonConverter(typeof(EnumConverter<TriggerOrderType>))]
public enum TriggerOrderType
{
    /// <summary>
    /// ["<c>TPSL</c>"] Take profit/stop loss
    /// </summary>
    [Map("TPSL")]
    TpSl,
    /// <summary>
    /// ["<c>Conditional</c>"] Conditional order
    /// </summary>
    [Map("Conditional")]
    Conditional,
    /// <summary>
    /// ["<c>Serial</c>"] Serial order
    /// </summary>
    [Map("Serial")]
    Serial,
    /// <summary>
    /// ["<c>Indicator</c>"] Indicator order
    /// </summary>
    [Map("Indicator")]
    Indicator,
    /// <summary>
    /// ["<c>Complex</c>"] Complex indicator
    /// </summary>
    [Map("Complex")]
    Complex,
    /// <summary>
    /// ["<c>Tracking</c>"] Tracking exit
    /// </summary>
    [Map("Tracking")]
    Tracking,
    /// <summary>
    /// ["<c>Line</c>"] Line drawing order
    /// </summary>
    [Map("Line")]
    Line,
}
