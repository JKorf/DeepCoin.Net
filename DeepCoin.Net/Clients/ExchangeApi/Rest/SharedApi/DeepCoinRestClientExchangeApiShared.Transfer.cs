using CryptoExchange.Net.Objects;
using CryptoExchange.Net.SharedApis;
using DeepCoin.Net.Enums;
using System;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace DeepCoin.Net.Clients.ExchangeApi
{
    internal partial class DeepCoinRestClientExchangeSharedApi
    {
        #region Transfer

        async Task<IExchangeCallResult<SharedId>> ITransfer.TransferAsync(TransferRequest request, CancellationToken ct)
            => await TransferAsync(request, ct).ConfigureAwait(false);

        public TransferOptions TransferOptions { get; } = new TransferOptions(_exchangeName, [
            SharedAccountType.Funding,
            SharedAccountType.Spot,
            SharedAccountType.PerpetualLinearFutures,
            SharedAccountType.PerpetualInverseFutures
            ])
        {
            ParameterRuleOverrides = [
                RequestParameterRuleOverride<TransferRequest>.NotSupported(x => x.FromSymbol),
                RequestParameterRuleOverride<TransferRequest>.NotSupported(x => x.ToSymbol),
                ],
            ExchangeParameterRules = [
                ExchangeParameterRule.Required<long>("UserId", "The current user id. Can be retrieved using Account.GetUserIdAsync", 123123L)
                ]
        };
        public async Task<HttpResult<SharedId>> TransferAsync(TransferRequest request, CancellationToken ct)
        {
            var validationError = TransferOptions.ValidateRequest(request, this);
            if (validationError != null)
                return HttpResult.Fail<SharedId>(Exchange, validationError);

            var fromType = GetTransferType(request.FromAccountType);
            var toType = GetTransferType(request.ToAccountType);

            // Get data
            var transfer = await _api.Account.TransferAsync(
                request.Asset,
                request.Quantity,
                request.GetParamValue<long>("UserId"),
                fromType,
                toType,
                ct: ct).ConfigureAwait(false);
            if (!transfer.Success)
                return HttpResult.Fail<SharedId>(transfer);

            return HttpResult.Ok(transfer, new SharedId(transfer.Data.TransferId));
        }

        private TransferAccountType GetTransferType(SharedAccountType fromAccountType)
        {
            if (fromAccountType == SharedAccountType.Funding)
                return TransferAccountType.Funding;
            if (fromAccountType == SharedAccountType.Spot)
                return TransferAccountType.Spot;
            if (fromAccountType == SharedAccountType.PerpetualLinearFutures)
                return TransferAccountType.LinearSwap;
            if (fromAccountType == SharedAccountType.PerpetualInverseFutures)
                return TransferAccountType.InverseSwap;

            return default;
        }

        #endregion
    }
}
