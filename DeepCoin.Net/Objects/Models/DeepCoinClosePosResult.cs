using CryptoExchange.Net.Converters.SystemTextJson;
using DeepCoin.Net.Enums;
using System;
using System.Text.Json.Serialization;

namespace DeepCoin.Net.Objects.Models
{
    /// <summary>
    /// Position close result
    /// </summary>
    [SerializationModel]
    public record DeepCoinClosePosResult
    {
        /// <summary>
        /// ["<c>errorList</c>"] Orders failed to cancel
        /// </summary>
        [JsonPropertyName("errorList")]
        public DeepCoinClosePosResultEntry[] ErrorList { get; set; } = Array.Empty<DeepCoinClosePosResultEntry>();
    }

    /// <summary>
    /// Position close result
    /// </summary>
    [SerializationModel]
    public record DeepCoinClosePosResultEntry
    {
        /// <summary>
        /// ["<c>memberId</c>"] User id
        /// </summary>
        [JsonPropertyName("memberId")]
        public string UserId { get; set; } = string.Empty;
        /// <summary>
        /// ["<c>accountId</c>"] Account id
        /// </summary>
        [JsonPropertyName("accountId")]
        public string AccountId { get; set; } = string.Empty;
        /// <summary>
        /// ["<c>tradeUnitId</c>"] Trade unit id
        /// </summary>
        [JsonPropertyName("tradeUnitId")]
        public string TradeUnitId { get; set; } = string.Empty;
        /// <summary>
        /// ["<c>instId</c>"] Symbol
        /// </summary>
        [JsonPropertyName("instId")]
        public string Symbol { get; set; } = string.Empty;
        /// <summary>
        /// ["<c>posiDirection</c>"] Position direction
        /// </summary>
        [JsonPropertyName("posiDirection")]
        public PositionSide PositionSide { get; set; }
        /// <summary>
        /// ["<c>errorCode</c>"] Error code
        /// </summary>
        [JsonPropertyName("errorCode")]
        public int ErrorCode { get; set; }
        /// <summary>
        /// ["<c>errorMsg</c>"] Error message
        /// </summary>
        [JsonPropertyName("errorMsg")]
        public string ErrorMessage { get; set; } = string.Empty;

    }
}
