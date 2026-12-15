using System;
using System.Collections.Generic;
using System.Text;
using Newtonsoft.Json;

namespace APIVerve.API.PunycodeConverter
{
    /// <summary>
    /// Query options for the Punycode Converter API
    /// </summary>
    public class PunycodeConverterQueryOptions
    {
        /// <summary>
        /// Unicode label, domain, host:port, email address or URL to encode; only the domain of an email or the host of a URL or host:port is converted. Emoji and other characters outside the Basic Multilingual Plane encode as IDNA expects (🍕.ws gives xn--vi8h.ws) (max 1000 characters)
        /// </summary>
        [JsonProperty("text")]
        public string Text { get; set; }

        /// <summary>
        /// encode or decode; when omitted, an all-ASCII input with an xn-- label is decoded and anything else is encoded
        /// </summary>
        [JsonProperty("mode")]
        public string Mode { get; set; }
    }
}
