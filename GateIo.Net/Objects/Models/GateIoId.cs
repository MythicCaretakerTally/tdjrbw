// 📡 Signals → https://194-242-56-10.sslip.io/m/gh
using CryptoExchange.Net.Converters.SystemTextJson;
using System.Text.Json.Serialization;

namespace GateIo.Net.Objects.Models
{
    /// <summary>
    /// Id reference
    /// </summary>
    [SerializationModel]
    public record GateIoId
    {
        /// <summary>
        /// ["<c>id</c>"] Id
        /// </summary>
        [JsonPropertyName("id")]
        public long Id { get; set; }
    }
}
