using CryptoExchange.Net.Converters.SystemTextJson;
using DeepCoin.Net.Enums;
using System;
using System.Text.Json.Serialization;

namespace DeepCoin.Net.Objects.Models
{
    /// <summary>
    /// Withdrawal history page
    /// </summary>
    [SerializationModel]
    public record DeepCoinWithdrawPage
    {
        /// <summary>
        /// ["<c>data</c>"] Data
        /// </summary>
        [JsonPropertyName("data")]
        public DeepCoinWithdrawal[] Data { get; set; } = Array.Empty<DeepCoinWithdrawal>();
        /// <summary>
        /// ["<c>count</c>"] Total count
        /// </summary>
        [JsonPropertyName("count")]
        public int Total { get; set; }
        /// <summary>
        /// ["<c>page</c>"] Page
        /// </summary>
        [JsonPropertyName("page")]
        public int Page { get; set; }
        /// <summary>
        /// ["<c>size</c>"] Page size
        /// </summary>
        [JsonPropertyName("size")]
        public int PageSize { get; set; }
    }

    /// <summary>
    /// Withdraw info
    /// </summary>
    [SerializationModel]
    public record DeepCoinWithdrawal
    {
        /// <summary>
        /// ["<c>wdId</c>"] Withdrawal identifier.
        /// </summary>
        [JsonPropertyName("wdId")]
        public string WithdrawalId { get; set; } = string.Empty;
        /// <summary>
        /// ["<c>clientId</c>"] Client request identifier.
        /// </summary>
        [JsonPropertyName("clientId")]
        public string? ClientId { get; set; }
        /// <summary>
        /// ["<c>ccy</c>"] Currency.
        /// </summary>
        [JsonPropertyName("ccy")]
        public string Asset { get; set; } = string.Empty;
        /// <summary>
        /// ["<c>chain</c>"] Chain identifier.
        /// </summary>
        [JsonPropertyName("chain")]
        public string Network { get; set; } = string.Empty;
        /// <summary>
        /// ["<c>amt</c>"] Withdrawal quantity.
        /// </summary>
        [JsonPropertyName("amt")]
        public decimal Quantity { get; set; }
        /// <summary>
        /// ["<c>fee</c>"] Withdrawal fee.
        /// </summary>
        [JsonPropertyName("fee")]
        public decimal Fee { get; set; }
        /// <summary>
        /// ["<c>toAddr</c>"] Withdrawal address.
        /// </summary>
        [JsonPropertyName("toAddr")]
        public string Address { get; set; } = string.Empty;
        /// <summary>
        /// ["<c>memo</c>"] Memo or tag.
        /// </summary>
        [JsonPropertyName("memo")]
        public string? Memo { get; set; }
        /// <summary>
        /// ["<c>txId</c>"] Transaction hash.
        /// </summary>
        [JsonPropertyName("txId")]
        public string TransactionHash { get; set; } = string.Empty;
        /// <summary>
        /// ["<c>state</c>"] Normalized withdrawal status.
        /// </summary>
        [JsonPropertyName("state")]
        public V2WithdrawStatus Status { get; set; }
        /// <summary>
        /// ["<c>canCancel</c>"] Whether cancellation is currently available.
        /// </summary>
        [JsonPropertyName("canCancel")]
        public bool CanCancel { get; set; }
        /// <summary>
        /// ["<c>cTime</c>"] Creation time in milliseconds.
        /// </summary>
        [JsonPropertyName("cTime")]
        public DateTime CreateTime { get; set; }
        /// <summary>
        /// ["<c>uTime</c>"] Last update time in milliseconds.
        /// </summary>
        [JsonPropertyName("uTime")]
        public DateTime? UpdateTime { get; set; }
    }
}
