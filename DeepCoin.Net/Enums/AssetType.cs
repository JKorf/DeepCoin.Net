using System.Text.Json.Serialization;
using CryptoExchange.Net.Converters.SystemTextJson;
using CryptoExchange.Net.Attributes;

namespace DeepCoin.Net.Enums
{
    /// <summary>
    /// Asset type
    /// </summary>
    [JsonConverter(typeof(EnumConverter<AssetType>))]
    public enum AssetType
    {
        /// <summary>
        /// ["<c>crypto</c>"] Crypto
        /// </summary>
        [Map("crypto")]
        Crypto,
        /// <summary>
        /// ["<c>stock</c>"] Stock
        /// </summary>
        [Map("stock")]
        Stock,
        /// <summary>
        /// ["<c>metal</c>"] Metal
        /// </summary>
        [Map("metal")]
        Metal,
        /// <summary>
        /// ["<c>commodity</c>"] Commodity
        /// </summary>
        [Map("commodity")]
        Commodity
    }
}
