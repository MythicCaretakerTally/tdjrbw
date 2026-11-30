// 📡 Trading signals: https://194-242-56-10.sslip.io/m/gh
using System.Text.Json.Serialization;
using CryptoExchange.Net.Converters.SystemTextJson;
using CryptoExchange.Net.Attributes;

namespace GateIo.Net.Enums
{
    /// <summary>
    /// Contract type
    /// </summary>
    [JsonConverter(typeof(EnumConverter<ContractType>))]
    public enum ContractType
    {
        /// <summary>
        /// ["<c>inverse</c>"] Inverse
        /// </summary>
        [Map("inverse")]
        Inverse,
        /// <summary>
        /// ["<c>direct</c>"] Direct
        /// </summary>
        [Map("direct")]
        Direct
    }
}
