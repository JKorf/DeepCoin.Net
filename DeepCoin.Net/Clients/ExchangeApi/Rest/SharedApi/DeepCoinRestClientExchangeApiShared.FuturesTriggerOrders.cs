using CryptoExchange.Net;
using CryptoExchange.Net.Objects;
using CryptoExchange.Net.Objects.Errors;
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
        #region Place Futures Trigger Order

        async Task<IExchangeCallResult<SharedId>> IPlaceFuturesTriggerOrder.PlaceFuturesTriggerOrderAsync(PlaceFuturesTriggerOrderRequest request, CancellationToken ct)
            => await PlaceFuturesTriggerOrderAsync(request, ct).ConfigureAwait(false);

        public PlaceFuturesTriggerOrderOptions PlaceFuturesTriggerOrderOptions { get; } = new PlaceFuturesTriggerOrderOptions(_exchangeName, false)
        {
            ParameterRuleOverrides = [
                RequestParameterRuleOverride<PlaceFuturesTriggerOrderRequest>.NotSupported(x => x.ReduceOnly),
                RequestParameterRuleOverride<PlaceFuturesTriggerOrderRequest>.NotSupported(x => x.Leverage),
                RequestParameterRuleOverride<PlaceFuturesTriggerOrderRequest>.NotSupported(x => x.TimeInForce),
                RequestParameterRuleOverride<PlaceFuturesTriggerOrderRequest>.NotSupported(x => x.ClientOrderId),
            ]
        };
        public async Task<HttpResult<SharedId>> PlaceFuturesTriggerOrderAsync(PlaceFuturesTriggerOrderRequest request, CancellationToken ct)
        {
            var side = GetTriggerOrderParameters(request.PositionSide, request.OrderDirection);
            var validationError = PlaceFuturesTriggerOrderOptions.ValidateRequest(request, this);
            if (validationError != null)
                return HttpResult.Fail<SharedId>(Exchange, validationError);

            var result = await _api.Trading.PlaceTriggerOrderAsync(
                ProductGroup.USDTMargined,
                request.Symbol!.GetSymbol(FormatSymbol),
                side: side,
                orderType: request.OrderPrice == null ? OrderType.Market : OrderType.Limit,
                request.Quantity.QuantityInContracts ?? 0,
                request.MarginMode == SharedMarginMode.Isolated ? TradeMode.Isolated : TradeMode.Cross,
                request.OrderPrice,
                request.PositionSide == SharedPositionSide.Long ? PositionSide.Long : PositionSide.Short,
                request.PositionMode == null ? null: request.PositionMode == SharedPositionMode.OneWay ? PositionType.Merge : PositionType.Split,
                triggerPrice: request.TriggerPrice,
                triggerPriceType: GetWorkingType(request),               
                ct: ct).ConfigureAwait(false);
            if (!result.Success)
                return HttpResult.Fail<SharedId>(result);

            // Return
            return HttpResult.Ok(result, new SharedId(result.Data.ToString()));
        }

        private OrderSide GetTriggerOrderParameters(SharedPositionSide positionSide, SharedTriggerOrderDirection orderDirection)
        {
            if (positionSide == SharedPositionSide.Long && orderDirection == SharedTriggerOrderDirection.Enter
                || positionSide == SharedPositionSide.Short && orderDirection == SharedTriggerOrderDirection.Exit)
            {
                return OrderSide.Buy;
            }

            return OrderSide.Sell;
        }

        #endregion

        private PriceType GetWorkingType(PlaceFuturesTriggerOrderRequest request)
        {
            if (request.TriggerPriceType == null)
                return PriceType.LastPrice;

            if (request.TriggerPriceType == SharedTriggerPriceType.LastPrice)
                return PriceType.LastPrice;

            if (request.TriggerPriceType == SharedTriggerPriceType.MarkPrice)
                return PriceType.MarkPrice;

            return PriceType.IndexPrice;
        }

        #region Cancel Futures Trigger Order

        async Task<IExchangeCallResult<SharedId>> ICancelFuturesTriggerOrder.CancelFuturesTriggerOrderAsync(CancelOrderRequest request, CancellationToken ct)
            => await CancelFuturesTriggerOrderAsync(request, ct).ConfigureAwait(false);

        public CancelFuturesTriggerOrderOptions CancelFuturesTriggerOrderOptions { get; } = new CancelFuturesTriggerOrderOptions(_exchangeName, true);
        public async Task<HttpResult<SharedId>> CancelFuturesTriggerOrderAsync(CancelOrderRequest request, CancellationToken ct)
        {
            var validationError = CancelFuturesTriggerOrderOptions.ValidateRequest(request, this);
            if (validationError != null)
                return HttpResult.Fail<SharedId>(Exchange, validationError);

            var order = await _api.Trading.CancelTriggerOrderAsync(request.Symbol!.GetSymbol(FormatSymbol), request.OrderId!, ct: ct).ConfigureAwait(false);
            if (!order.Success)
                return HttpResult.Fail<SharedId>(order);

            return HttpResult.Ok(order, new SharedId(request.OrderId));
        }

        #endregion
    }
}
