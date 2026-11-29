using System;
using System.Text.Json.Serialization;
using DeepCoin.Net.Enums;

namespace DeepCoin.Net.Objects.Models;

/// <summary>
/// Deposit addresses
/// </summary>
public record DeepCoinDepositAddresses
{
    /// <summary>
    /// ["<c>list</c>"] List
    /// </summary>
    [JsonPropertyName("list")]
    public DeepCoinDepositAddress[] List { get; set; } = [];
    /// <summary>
    /// ["<c>addressHideReason</c>"] Address hide reason
    /// </summary>
    [JsonPropertyName("addressHideReason")]
    public string? AddressHideReason { get; set; }
}

/// <summary>
/// Deposit address
/// </summary>
public record DeepCoinDepositAddress
{
    /// <summary>
    /// ["<c>chain</c>"] Network
    /// </summary>
    [JsonPropertyName("chain")]
    public string Network { get; set; } = string.Empty;
    /// <summary>
    /// ["<c>state</c>"] Enabled
    /// </summary>
    [JsonPropertyName("state")]
    public bool Enabled { get; set; }
    /// <summary>
    /// ["<c>remind</c>"] Reminder
    /// </summary>
    [JsonPropertyName("remind")]
    public string? Reminder { get; set; }
    /// <summary>
    /// ["<c>inNotice</c>"] Notice
    /// </summary>
    [JsonPropertyName("inNotice")]
    public string? Notice { get; set; }
    /// <summary>
    /// ["<c>actLogo</c>"] Network logo
    /// </summary>
    [JsonPropertyName("actLogo")]
    public string? NetworkLogo { get; set; }
    /// <summary>
    /// ["<c>address</c>"] Address
    /// </summary>
    [JsonPropertyName("address")]
    public string Address { get; set; } = string.Empty;
    /// <summary>
    /// ["<c>hasMemo</c>"] Has memo
    /// </summary>
    [JsonPropertyName("hasMemo")]
    public bool HasMemo { get; set; }
    /// <summary>
    /// ["<c>memo</c>"] Memo
    /// </summary>
    [JsonPropertyName("memo")]
    public string? Memo { get; set; }
    /// <summary>
    /// ["<c>estimatedTime</c>"] Estimated confirmation time in minutes
    /// </summary>
    [JsonPropertyName("estimatedTime")]
    public int? EstimatedConfirmTime { get; set; }
    /// <summary>
    /// ["<c>fastConfig</c>"] Fast config
    /// </summary>
    [JsonPropertyName("fastConfig")]
    public DeepCoinDepositAddressesConfirmation FastConfig { get; set; } = null!;
}

/// <summary>
/// Fast confirmation configuration
/// </summary>
public record DeepCoinDepositAddressesConfirmation
{
    /// <summary>
    /// ["<c>fastLimitNum</c>"] Fast limit num
    /// </summary>
    [JsonPropertyName("fastLimitNum")]
    public int FastLimitNum { get; set; }
    /// <summary>
    /// ["<c>fastBlock</c>"] Fast block
    /// </summary>
    [JsonPropertyName("fastBlock")]
    public int FastBlock { get; set; }
    /// <summary>
    /// ["<c>realBlock</c>"] Real block
    /// </summary>
    [JsonPropertyName("realBlock")]
    public int RealBlock { get; set; }
}

