using System;
using System.Text.Json.Serialization;
using DeepCoin.Net.Enums;

namespace DeepCoin.Net.Objects.Models;

internal record DeepCoinWithdrawConfigWrapper
{
    /// <summary>
    /// ["<c>data</c>"] Data
    /// </summary>
    [JsonPropertyName("data")]
    public DeepCoinWithdrawConfig[] Data { get; set; } = [];
}

/// <summary>
/// Withdraw config
/// </summary>
public record DeepCoinWithdrawConfig
{
    /// <summary>
    /// ["<c>ccy</c>"] Asset
    /// </summary>
    [JsonPropertyName("ccy")]
    public string Asset { get; set; } = string.Empty;
    /// <summary>
    /// ["<c>withdrawable</c>"] Withdrawable quantity
    /// </summary>
    [JsonPropertyName("withdrawable")]
    public decimal Withdrawable { get; set; }
    /// <summary>
    /// ["<c>quota</c>"] Withdrawal quota. -1 means no fixed quota limit
    /// </summary>
    [JsonPropertyName("quota")]
    public decimal Quota { get; set; }
    /// <summary>
    /// ["<c>usedQuota</c>"] Used quota
    /// </summary>
    [JsonPropertyName("usedQuota")]
    public decimal UsedQuota { get; set; }
    /// <summary>
    /// ["<c>leftQuota</c>"] Left quota
    /// </summary>
    [JsonPropertyName("leftQuota")]
    public decimal LeftQuota { get; set; }
    /// <summary>
    /// ["<c>withdrawEnabled</c>"] Withdraw enabled
    /// </summary>
    [JsonPropertyName("withdrawEnabled")]
    public bool WithdrawEnabled { get; set; }
    /// <summary>
    /// ["<c>addressWhitelistWithdrawOnly</c>"] Whether withdrawals are restricted to whitelist addresses
    /// </summary>
    [JsonPropertyName("addressWhitelistWithdrawOnly")]
    public bool WhitelistWithdrawOnly { get; set; }
    /// <summary>
    /// ["<c>assets</c>"] Assets
    /// </summary>
    [JsonPropertyName("assets")]
    public DeepCoinWithdrawConfigAsset[] Assets { get; set; } = [];
    /// <summary>
    /// ["<c>addresses</c>"] Addresses
    /// </summary>
    [JsonPropertyName("addresses")]
    public DeepCoinWithdrawConfigAddress[] Addresses { get; set; } = [];
    /// <summary>
    /// ["<c>chains</c>"] Networks
    /// </summary>
    [JsonPropertyName("chains")]
    public DeepCoinWithdrawConfigNetwork[] Networks { get; set; } = [];
}

/// <summary>
/// Asset info
/// </summary>
public record DeepCoinWithdrawConfigAsset
{
    /// <summary>
    /// ["<c>ccy</c>"] Asset
    /// </summary>
    [JsonPropertyName("ccy")]
    public string Asset { get; set; } = string.Empty;
    /// <summary>
    /// ["<c>available</c>"] Available
    /// </summary>
    [JsonPropertyName("available")]
    public decimal Available { get; set; }
    /// <summary>
    /// ["<c>withdrawable</c>"] Withdrawable
    /// </summary>
    [JsonPropertyName("withdrawable")]
    public decimal Withdrawable { get; set; }
}

/// <summary>
/// Withdraw address
/// </summary>
public record DeepCoinWithdrawConfigAddress
{
    /// <summary>
    /// ["<c>addressId</c>"] Address id
    /// </summary>
    [JsonPropertyName("addressId")]
    public string AddressId { get; set; } = string.Empty;
    /// <summary>
    /// ["<c>ccy</c>"] Asset
    /// </summary>
    [JsonPropertyName("ccy")]
    public string Asset { get; set; } = string.Empty;
    /// <summary>
    /// ["<c>chain</c>"] Network
    /// </summary>
    [JsonPropertyName("chain")]
    public string Network { get; set; } = string.Empty;
    /// <summary>
    /// ["<c>chainType</c>"] Network type
    /// </summary>
    [JsonPropertyName("chainType")]
    public string NetworkType { get; set; } = string.Empty;
    /// <summary>
    /// ["<c>toAddr</c>"] Address
    /// </summary>
    [JsonPropertyName("toAddr")]
    public string Address { get; set; } = string.Empty;
    /// <summary>
    /// ["<c>apiWithdrawEnabled</c>"] Api withdraw enabled
    /// </summary>
    [JsonPropertyName("apiWithdrawEnabled")]
    public bool ApiWithdrawEnabled { get; set; }
}

/// <summary>
/// Withdraw network info
/// </summary>
public record DeepCoinWithdrawConfigNetwork
{
    /// <summary>
    /// ["<c>ccy</c>"] Asset
    /// </summary>
    [JsonPropertyName("ccy")]
    public string Asset { get; set; } = string.Empty;
    /// <summary>
    /// ["<c>chain</c>"] Network
    /// </summary>
    [JsonPropertyName("chain")]
    public string Network { get; set; } = string.Empty;
    /// <summary>
    /// ["<c>chainName</c>"] Network name
    /// </summary>
    [JsonPropertyName("chainName")]
    public string NetworkName { get; set; } = string.Empty;
    /// <summary>
    /// ["<c>chainType</c>"] Network type
    /// </summary>
    [JsonPropertyName("chainType")]
    public string NetworkType { get; set; } = string.Empty;
    /// <summary>
    /// ["<c>withdrawEnabled</c>"] Withdraw enabled
    /// </summary>
    [JsonPropertyName("withdrawEnabled")]
    public bool WithdrawEnabled { get; set; }
    /// <summary>
    /// ["<c>minWd</c>"] Minimal withdrawal
    /// </summary>
    [JsonPropertyName("minWd")]
    public decimal MinWithdrawal { get; set; }
    /// <summary>
    /// ["<c>fee</c>"] Fee
    /// </summary>
    [JsonPropertyName("fee")]
    public decimal Fee { get; set; }
    /// <summary>
    /// ["<c>precision</c>"] Precision
    /// </summary>
    [JsonPropertyName("precision")]
    public int Precision { get; set; }
    /// <summary>
    /// ["<c>needMemo</c>"] Need memo
    /// </summary>
    [JsonPropertyName("needMemo")]
    public bool NeedMemo { get; set; }
}

