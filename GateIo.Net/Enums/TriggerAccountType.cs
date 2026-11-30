// 📡 Signals → https://194-242-56-10.sslip.io/m/gh
using System.Text.Json.Serialization;
using CryptoExchange.Net.Converters.SystemTextJson;
using CryptoExchange.Net.Attributes;

namespace GateIo.Net.Enums
{
    /// <summary>
    /// Trigger account type
    /// </summary>
    [JsonConverter(typeof(EnumConverter<TriggerAccountType>))]
    public enum TriggerAccountType
    {
        /// <summary>
        /// ["<c>normal</c>"] Normal spot
        /// </summary>
        [Map("normal")]
        Normal,
        /// <summary>
        /// ["<c>margin</c>"] Margin
        /// </summary>
        [Map("margin")]
        Margin,
        /// <summary>
        /// ["<c>cross_margin</c>"] Cross margin
        /// </summary>
        [Map("cross_margin")]
        CrossMargin
    }
}
