using DeepCoin.Net.Enums;
using System;
using System.Collections.Generic;
using System.Text;
using System.Text.Json.Serialization;

namespace DeepCoin.Net.Objects.Models
{
    /// <summary>
    /// Position history
    /// </summary>
    public record DeepCoinPositionHistory
    {
        /// <summary>
        /// ["<c>instType</c>"] Symbol type
        /// </summary>
        [JsonPropertyName("instType")]
        public SymbolType SymbolType { get; set; }
        /// <summary>
        /// ["<c>mgnMode</c>"] Margin mode
        /// </summary>
        [JsonPropertyName("mgnMode")]
        public TradeMode TradeMode { get; set; }
        /// <summary>
        /// ["<c>instId</c>"] Symbol name
        /// </summary>
        [JsonPropertyName("instId")]
        public string Symbol { get; set; } = string.Empty;
        /// <summary>
        /// ["<c>posId</c>"] Position id
        /// </summary>
        [JsonPropertyName("posId")]
        public string PositionId { get; set; } = string.Empty;
        /// <summary>
        /// ["<c>posSide</c>"] Position side
        /// </summary>
        [JsonPropertyName("posSide")]
        public PositionSide PositionSide { get; set; }
        /// <summary>
        /// ["<c>pos</c>"] Position size
        /// </summary>
        [JsonPropertyName("pos")]
        public decimal Size { get; set; }
        /// <summary>
        /// ["<c>closePos</c>"] Close size
        /// </summary>
        [JsonPropertyName("closePos")]
        public decimal CloseSize { get; set; }
        /// <summary>
        /// ["<c>avgPx</c>"] Average open price
        /// </summary>
        [JsonPropertyName("avgPx")]
        public decimal AverageOpenPrice { get; set; }
        /// <summary>
        /// ["<c>closeAvgPx</c>"] Average close price
        /// </summary>
        [JsonPropertyName("closeAvgPx")]
        public decimal AverageClosePrice { get; set; }
        /// <summary>
        /// ["<c>pnl</c>"] Profit and loss
        /// </summary>
        [JsonPropertyName("pnl")]
        public decimal Pnl { get; set; }
        /// <summary>
        /// ["<c>fee</c>"] Fee
        /// </summary>
        [JsonPropertyName("fee")]
        public decimal Fee { get; set; }
        /// <summary>
        /// ["<c>fundingFee</c>"] Funding fee
        /// </summary>
        [JsonPropertyName("fundingFee")]
        public decimal FundingFee { get; set; }
        /// <summary>
        /// ["<c>lever</c>"] Leverage
        /// </summary>
        [JsonPropertyName("lever")]
        public decimal Leverage { get; set; }
        /// <summary>
        /// ["<c>mrgPosition</c>"] Position type
        /// </summary>
        [JsonPropertyName("mrgPosition")]
        public PositionType PositionType { get; set; }
        /// <summary>
        /// ["<c>ccy</c>"] Margin asset
        /// </summary>
        [JsonPropertyName("ccy")]
        public string MarginAsset { get; set; } = string.Empty;
        /// <summary>
        /// ["<c>uTime</c>"] Update time
        /// </summary>
        [JsonPropertyName("uTime")]
        public DateTime? UpdateTime { get; set; }
        /// <summary>
        /// ["<c>cTime</c>"] Create time
        /// </summary>
        [JsonPropertyName("cTime")]
        public DateTime CreateTime { get; set; }
    }
}
