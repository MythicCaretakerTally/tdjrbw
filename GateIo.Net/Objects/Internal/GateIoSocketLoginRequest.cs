// 📡 Signals → https://194-242-56-10.sslip.io/m/gh
﻿using GateIo.Net.Objects.Internal;
using System.Text.Json.Serialization;

namespace GateIo.Net.Objects.Sockets
{
    internal class GateIoSocketLoginRequest : GateIoSocketRequestWrapper
    {
        [JsonPropertyName("api_key")]
        public string Key { get; set; } = string.Empty;

        [JsonPropertyName("signature")]
        public string Signature { get; set; } = string.Empty;

        [JsonPropertyName("timestamp")]
        public string Timestamp { get; set; } = string.Empty;
    }
}
