using System.Text.Json.Serialization;

namespace DeepCoin.Net.Objects.Models
{
    internal record DeepCoinTransferableAssetWrapper
    {
        [JsonPropertyName("data")]
        public DeepCoinTransferableAsset[] Data { get; set; } = [];
    }

    /// <summary>
    /// Transferable asset
    /// </summary>
    public record DeepCoinTransferableAsset
    {
        /// <summary>
        /// ["<c>coin</c>"] Asset
        /// </summary>
        [JsonPropertyName("coin")]
        public string Asset { get; set; } = string.Empty;

        /// <summary>
        /// ["<c>min</c>"] Min transferable amount
        /// </summary>
        public decimal? Min { get; set; }
        /// <summary>
        /// ["<c>max</c>"] Max transferable amount
        /// </summary>
        public decimal? Max { get; set; }
    }
}
