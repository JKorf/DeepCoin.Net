using System;
using System.Collections.Generic;
using System.Text;
using System.Text.Json.Serialization;

namespace DeepCoin.Net.Objects.Models
{
    /// <summary>
    /// Margin tier
    /// </summary>
    public record DeepCoinMarginTier
    {
        /// <summary>
        /// ["<c>grade</c>"] Level
        /// </summary>
        [JsonPropertyName("grade")]
        public int Level { get; set; }

        /// <summary>
        /// ["<c>leverage</c>"] Leverage
        /// </summary>
        [JsonPropertyName("leverage")]
        public decimal Leverage { get; set; }
        /// <summary>
        /// ["<c>maxContractValue</c>"] Max contract value
        /// </summary>
        [JsonPropertyName("maxContractValue")]
        public decimal? MaxContractValue { get; set; }
        /// <summary>
        /// ["<c>maintenanceMarginRate</c>"] Maintenance margin rate
        /// </summary>
        [JsonPropertyName("maintenanceMarginRate")]
        public decimal MaintenanceMarginRate { get; set; }
    }
}
