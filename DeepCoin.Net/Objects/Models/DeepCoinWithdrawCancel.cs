using System;
using System.Text.Json.Serialization;
using DeepCoin.Net.Enums;

namespace DeepCoin.Net.Objects.Models;

/// <summary>
/// Withdraw cancel result
/// </summary>
public record DeepCoinWithdrawCancel
{
    /// <summary>
    /// ["<c>wdId</c>"] Withdrawal id
    /// </summary>
    [JsonPropertyName("wdId")]
    public string WithdrawalId { get; set; } = string.Empty;
    /// <summary>
    /// ["<c>clientId</c>"] Client id
    /// </summary>
    [JsonPropertyName("clientId")]
    public string ClientId { get; set; } = string.Empty;
    /// <summary>
    /// ["<c>state</c>"] Status
    /// </summary>
    [JsonPropertyName("state")]
    public V2WithdrawStatus Status { get; set; }
    /// <summary>
    /// ["<c>uTime</c>"] Update time
    /// </summary>
    [JsonPropertyName("uTime")]
    public DateTime UpdateTime { get; set; }
    /// <summary>
    /// ["<c>canCancel</c>"] Can cancel
    /// </summary>
    [JsonPropertyName("canCancel")]
    public bool CanCancel { get; set; }
}

