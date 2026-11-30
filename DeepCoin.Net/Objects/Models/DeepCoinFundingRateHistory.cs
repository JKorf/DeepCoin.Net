using System;
using System.Text.Json.Serialization;
using DeepCoin.Net.Enums;

namespace DeepCoin.Net.Objects.Models;

internal record DeepCoinFundingRateHistoryWrapper
{
    /// <summary>
    /// ["<c>list</c>"] List
    /// </summary>
    [JsonPropertyName("rows")]
    public DeepCoinFundingRateHistory[] List { get; set; } = [];
}

/// <summary>
/// Funding rate history
/// </summary>
public record DeepCoinFundingRateHistory
{
    /// <summary>
    /// ["<c>instrumentID</c>"] Symbol
    /// </summary>
    [JsonPropertyName("instrumentID")]
    public string Symbol { get; set; } = string.Empty;
    /// <summary>
    /// ["<c>rate</c>"] Funding rate
    /// </summary>
    [JsonPropertyName("rate")]
    public decimal FundingRate { get; set; }
    /// <summary>
    /// ["<c>CreateTime</c>"] Create time
    /// </summary>
    [JsonPropertyName("CreateTime")]
    public DateTime CreateTime { get; set; }
    /// <summary>
    /// ["<c>ratePeriodSec</c>"] Funding rate update time in seconds
    /// </summary>
    [JsonPropertyName("ratePeriodSec")]
    public int FundingRatePeriod { get; set; }
}

