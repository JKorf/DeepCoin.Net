using DeepCoin.Net.Enums;
using System;
using System.Text.Json.Serialization;

namespace DeepCoin.Net.Objects.Models;

/// <summary>
/// Trigger order
/// </summary>
public record DeepCoinTriggerOrder
{
    /// <summary>
    /// ["<c>instType</c>"] Symbol type
    /// </summary>
    [JsonPropertyName("instType")]
    public SymbolType SymbolType { get; set; }
    /// <summary>
    /// ["<c>instId</c>"] Symbol
    /// </summary>
    [JsonPropertyName("instId")]
    public string Symbol { get; set; } = string.Empty;
    /// <summary>
    /// ["<c>ordId</c>"] Order id
    /// </summary>
    [JsonPropertyName("ordId")]
    public string OrderId { get; set; } = string.Empty;
    /// <summary>
    /// ["<c>triggerPx</c>"] Trigger price
    /// </summary>
    [JsonPropertyName("triggerPx")]
    public decimal TriggerPrice { get; set; }
    /// <summary>
    /// ["<c>ordPx</c>"] Order price
    /// </summary>
    [JsonPropertyName("ordPx")]
    public decimal? OrderPrice { get; set; }
    /// <summary>
    /// ["<c>sz</c>"] Quantity
    /// </summary>
    [JsonPropertyName("sz")]
    public decimal Quantity { get; set; }
    /// <summary>
    /// ["<c>ordType</c>"] Order type
    /// </summary>
    [JsonPropertyName("ordType")]
    public OrderType? OrderType { get; set; }
    /// <summary>
    /// ["<c>side</c>"] Side
    /// </summary>
    [JsonPropertyName("side")]
    public OrderSide Side { get; set; }
    /// <summary>
    /// ["<c>posSide</c>"] Position side
    /// </summary>
    [JsonPropertyName("posSide")]
    public PositionSide? PositionSide { get; set; }
    /// <summary>
    /// ["<c>tdMode</c>"] Margin mode
    /// </summary>
    [JsonPropertyName("tdMode")]
    public TradeMode TradeMode { get; set; }
    /// <summary>
    /// ["<c>triggerOrderType</c>"] Trigger order type
    /// </summary>
    [JsonPropertyName("triggerOrderType")]
    public TriggerOrderType TriggerOrderType { get; set; }
    /// <summary>
    /// ["<c>triggerPxType</c>"] Trigger price type
    /// </summary>
    [JsonPropertyName("triggerPxType")]
    public PriceType TriggerPriceType { get; set; }
    /// <summary>
    /// ["<c>lever</c>"] Leverage
    /// </summary>
    [JsonPropertyName("lever")]
    public decimal Leverage { get; set; }
    /// <summary>
    /// ["<c>slPrice</c>"] Sto loss price
    /// </summary>
    [JsonPropertyName("slPrice")]
    public decimal? SlPrice { get; set; }
    /// <summary>
    /// ["<c>slTriggerPrice</c>"] Stop loss trigger price
    /// </summary>
    [JsonPropertyName("slTriggerPrice")]
    public decimal? SlTriggerPrice { get; set; }
    /// <summary>
    /// ["<c>tpPrice</c>"] Take profit price
    /// </summary>
    [JsonPropertyName("tpPrice")]
    public decimal? TpPrice { get; set; }
    /// <summary>
    /// ["<c>tpTriggerPrice</c>"] Take profit trigger price
    /// </summary>
    [JsonPropertyName("tpTriggerPrice")]
    public decimal? TpTriggerPrice { get; set; }
    /// <summary>
    /// ["<c>closeSLTriggerPrice</c>"] Open position stop-loss price
    /// </summary>
    [JsonPropertyName("closeSLTriggerPrice")]
    public decimal? CloseSlTriggerPrice { get; set; }
    /// <summary>
    /// ["<c>closeTPTriggerPrice</c>"] 	Open position take-profit price
    /// </summary>
    [JsonPropertyName("closeTPTriggerPrice")]
    public decimal? CloseTpTriggerPrice { get; set; }
    /// <summary>
    /// ["<c>cTime</c>"] Create time
    /// </summary>
    [JsonPropertyName("cTime")]
    public DateTime CreateTime { get; set; }
    /// <summary>
    /// ["<c>uTime</c>"] Update time
    /// </summary>
    [JsonPropertyName("uTime")]
    public DateTime? UpdateTime { get; set; }
}

/// <summary>
/// Closed trigger order
/// </summary>
public record DeepCoinClosedTriggerOrder : DeepCoinTriggerOrder
{
    /// <summary>
    /// ["<c>errorCode</c>"] Error code
    /// </summary>
    [JsonPropertyName("errorCode")]
    public int ErrorCode { get; set; }
    /// <summary>
    /// ["<c>errorMsg</c>"] Error message
    /// </summary>
    [JsonPropertyName("errorMsg")]
    public string? ErrorMessage { get; set; }
}
