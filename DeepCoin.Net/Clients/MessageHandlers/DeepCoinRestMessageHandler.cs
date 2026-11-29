using CryptoExchange.Net.Converters.SystemTextJson;
using CryptoExchange.Net.Converters.SystemTextJson.MessageHandlers;
using CryptoExchange.Net.Objects;
using CryptoExchange.Net.Objects.Errors;
using DeepCoin.Net.Objects.Internal;
using System.Globalization;
using System.IO;
using System.Net.Http.Headers;
using System.Text.Json;
using System.Threading.Tasks;

namespace DeepCoin.Net.Clients.MessageHandlers
{
    internal class DeepCoinRestMessageHandler : JsonRestMessageHandler
    {
        private readonly ErrorMapping _errorMapping;

        public override JsonSerializerOptions Options { get; } = SerializerOptions.WithConverters(DeepCoinExchange._serializerContext);

        public DeepCoinRestMessageHandler(ErrorMapping errorMapping)
        {
            _errorMapping = errorMapping;
        }

        public override Error? CheckDeserializedResponse<T>(HttpResponseHeaders responseHeaders, T result)
        {
            if (result is not DeepCoinResponse deepCoinResponse)
                return null;

            if (deepCoinResponse.Code == 0)
                return null;

            return new ServerError(deepCoinResponse.Code, _errorMapping.GetErrorInfo(deepCoinResponse.Code.ToString(), deepCoinResponse.Message!));
        }

        public override async ValueTask<Error> ParseErrorResponse(
            int httpStatusCode,
            HttpResponseHeaders responseHeaders,
            Stream responseStream)
        {
            var (jsonError, jsonDocument) = await GetJsonDocument(responseStream).ConfigureAwait(false);
            if (jsonError != null)
                return httpStatusCode is 401 or 403 ? new ServerError(new ErrorInfo(ErrorType.Unauthorized, "Unauthorized")) : jsonError;

            using var document = jsonDocument!;
            var root = document.RootElement;
            int? code = null;
            if (root.TryGetProperty("code", out var codeValue))
            {
                if (codeValue.ValueKind == JsonValueKind.Number && codeValue.TryGetInt32(out var number))
                    code = number;
                else if (codeValue.ValueKind == JsonValueKind.String && int.TryParse(codeValue.GetString(), NumberStyles.Integer, CultureInfo.InvariantCulture, out number))
                    code = number;
            }
            var message = root.TryGetProperty("msg", out var msg) ? msg.GetString()
                : root.TryGetProperty("message", out msg) ? msg.GetString() : null;
            if (code.HasValue)
                return new ServerError(code.Value, _errorMapping.GetErrorInfo(code.Value.ToString(CultureInfo.InvariantCulture), message ?? "Unknown V2 error"));
            if (httpStatusCode is 401 or 403)
                return new ServerError(new ErrorInfo(ErrorType.Unauthorized, message ?? "Unauthorized"));
            return new ServerError(ErrorInfo.Unknown with { Message = message ?? "Unknown V2 error" });
        }
    }
}
