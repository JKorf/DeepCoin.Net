using CryptoExchange.Net.Objects;
using CryptoExchange.Net.Objects.Errors;
using CryptoExchange.Net.RateLimiting.Guards;
using DeepCoin.Net.Enums;
using DeepCoin.Net.Interfaces.Clients.ExchangeApi;
using DeepCoin.Net.Objects.Models;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using static CryptoExchange.Net.SharedApis.SharedCapabilities;

namespace DeepCoin.Net.Clients.ExchangeApi
{
    /// <inheritdoc />
    internal class DeepCoinRestClientExchangeApiTrading : IDeepCoinRestClientExchangeApiTrading
    {
        private static readonly RequestDefinitionCache _definitions = new RequestDefinitionCache();
        private readonly DeepCoinRestClientExchangeApi _baseClient;
        private readonly ILogger _logger;

        internal DeepCoinRestClientExchangeApiTrading(ILogger logger, DeepCoinRestClientExchangeApi baseClient)
        {
            _baseClient = baseClient;
            _logger = logger;
        }

        #region Get Positions

        /// <inheritdoc />
        public async Task<HttpResult<DeepCoinPosition[]>> GetPositionsAsync(SymbolType symbolType, string? symbol = null, CancellationToken ct = default)
        {
            var parameters = new Parameters(DeepCoinExchange._parameterSerializationSettings);
            parameters.Add("instType", symbolType);
            parameters.Add("instId", symbol);
            var request = _definitions.GetOrCreate(HttpMethod.Get, _baseClient.BaseAddress, "/deepcoin/account/positions", DeepCoinExchange.RateLimiter.DeepCoin, 1, true, limitGuard: new SingleLimitGuard(1, TimeSpan.FromSeconds(1), RateLimitWindowType.Sliding));
            var result = await _baseClient.SendAsync<DeepCoinPosition[]>(request, parameters, ct).ConfigureAwait(false);
            return result;
        }

        #endregion

        #region Get Position History

        /// <inheritdoc />
        public async Task<HttpResult<DeepCoinPositionHistory[]>> GetPositionHistoryAsync(
            string? symbol = null, 
            TradeMode? tradeMode = null, 
            PositionType? positionType = null,
            string? positionId = null,
            DateTime? startTime = null,
            DateTime? endTime = null,
            int? limit = null,
            CancellationToken ct = default)
        {
            var parameters = new Parameters(DeepCoinExchange._parameterSerializationSettings);
            parameters.Add("instType", "SWAP");
            parameters.Add("instId", symbol);
            parameters.Add("mgnMode", tradeMode);
            parameters.Add("mrgPosition", positionType);
            parameters.Add("posId", positionId);
            parameters.Add("startTime", startTime);
            parameters.Add("endTime", endTime);
            parameters.Add("limit", limit);
            var request = _definitions.GetOrCreate(HttpMethod.Get, _baseClient.BaseAddress, "/deepcoin/account/positions-history", DeepCoinExchange.RateLimiter.DeepCoin, 1, true, limitGuard: new SingleLimitGuard(1, TimeSpan.FromSeconds(1), RateLimitWindowType.Sliding));
            var result = await _baseClient.SendAsync<DeepCoinPositionHistory[]>(request, parameters, ct).ConfigureAwait(false);
            return result;
        }

        #endregion

        #region Place Order

        /// <inheritdoc />
        public async Task<HttpResult<DeepCoinOrderResult>> PlaceOrderAsync(
            string symbol,
            OrderSide side, 
            OrderType orderType,
            decimal quantity, 
            decimal? price = null, 
            TradeMode? tradeMode = null, 
            string? asset = null, 
            string? clientOrderId = null, 
            QuantityType? quantityType = null, 
            PositionSide? positionSide = null,
            PositionType? positionType = null, 
            string? closePosId = null,
            bool? reduceOnly = null,
            decimal? tpTriggerPrice = null,
            decimal? slTriggerPrice = null,
            CancellationToken ct = default)
        {
            var parameters = new Parameters(DeepCoinExchange._parameterSerializationSettings);
            parameters.Add("instId", symbol);
            parameters.Add("side", side);
            parameters.Add("ordType", orderType);
            parameters.Add("sz", quantity);
            parameters.Add("tdMode", tradeMode ?? TradeMode.Cross);
            parameters.Add("px", price);
            parameters.Add("ccy", asset);
            parameters.Add("clOrdId", clientOrderId);
            parameters.Add("tgtCcy", quantityType);
            parameters.Add("posSide", positionSide);
            parameters.Add("mrgPosition", positionType);
            parameters.Add("closePosId", closePosId);
            parameters.Add("reduceOnly", reduceOnly);
            parameters.Add("tpTriggerPx", tpTriggerPrice);
            parameters.Add("slTriggerPx", slTriggerPrice);
            var request = _definitions.GetOrCreate(HttpMethod.Post, _baseClient.BaseAddress, "/deepcoin/trade/order", DeepCoinExchange.RateLimiter.RestOrder, 1, true, limitGuard: new SingleLimitGuard(1, TimeSpan.FromSeconds(1), RateLimitWindowType.Sliding));
            var result = await _baseClient.SendAsync<DeepCoinOrderResult>(request, parameters, ct).ConfigureAwait(false);
            if (!result.Success)
                return result;

            if (result.Data.ResultCode != 0)
                return HttpResult.Fail<DeepCoinOrderResult>(result, new ServerError(result.Data.ResultCode, _baseClient.GetErrorInfo(result.Data.ResultCode, result.Data.ResultMessage!)));
            
            return result;
        }

        #endregion

        #region Edit Order

        /// <inheritdoc />
        public async Task<HttpResult<DeepCoinOrderResult>> EditOrderAsync(string? orderId = null, string? clientOrderId = null, decimal? price = null, decimal? quantity = null, CancellationToken ct = default)
        {
            var parameters = new Parameters(DeepCoinExchange._parameterSerializationSettings);
            parameters.Add("OrderSysID", orderId);
            parameters.Add("clOrdId", clientOrderId);
            parameters.Add("price", price);
            parameters.Add("volume", quantity);
            var request = _definitions.GetOrCreate(HttpMethod.Post, _baseClient.BaseAddress, "/deepcoin/trade/replace-order", DeepCoinExchange.RateLimiter.DeepCoin, 1, true, limitGuard: new SingleLimitGuard(1, TimeSpan.FromSeconds(1), RateLimitWindowType.Sliding));
            var result = await _baseClient.SendAsync<DeepCoinOrderResult>(request, parameters, ct).ConfigureAwait(false);
            if (!result.Success)
                return result;

            if (result.Data.ResultCode != 0)
                return HttpResult.Fail<DeepCoinOrderResult>(result, new ServerError(result.Data.ResultCode, _baseClient.GetErrorInfo(result.Data.ResultCode, result.Data.ResultMessage!)));

            return result;
        }

        #endregion

        #region Cancel Order

        /// <inheritdoc />
        public async Task<HttpResult<DeepCoinOrderResult>> CancelOrderAsync(string symbol, string? orderId = null, string? clientOrderId = null, CancellationToken ct = default)
        {
            var parameters = new Parameters(DeepCoinExchange._parameterSerializationSettings);
            parameters.Add("instId", symbol);
            parameters.Add("ordId", orderId);
            parameters.Add("clOrdId", clientOrderId);
            var request = _definitions.GetOrCreate(HttpMethod.Post, _baseClient.BaseAddress, "/deepcoin/trade/cancel-order", DeepCoinExchange.RateLimiter.DeepCoin, 1, true, limitGuard: new SingleLimitGuard(1, TimeSpan.FromSeconds(1), RateLimitWindowType.Sliding));
            var result = await _baseClient.SendAsync<DeepCoinOrderResult>(request, parameters, ct).ConfigureAwait(false);
            if (!result.Success)
                return result;

            if (result.Data.ResultCode != 0)
                return HttpResult.Fail<DeepCoinOrderResult>(result, new ServerError(result.Data.ResultCode, _baseClient.GetErrorInfo(result.Data.ResultCode, result.Data.ResultMessage!)));

            return result;
        }

        #endregion

        #region Cancel Orders

        /// <inheritdoc />
        public async Task<HttpResult<DeepCoinCancellationResult>> CancelOrdersAsync(IEnumerable<string> orderIds, CancellationToken ct = default)
        {
            var parameters = new Parameters(DeepCoinExchange._parameterSerializationSettings);
            parameters.Add("OrderSysIDs", orderIds.ToArray());
            var request = _definitions.GetOrCreate(HttpMethod.Post, _baseClient.BaseAddress, "/deepcoin/trade/batch-cancel-order", DeepCoinExchange.RateLimiter.DeepCoin, 1, true, limitGuard: new SingleLimitGuard(1, TimeSpan.FromSeconds(1), RateLimitWindowType.Sliding));
            var result = await _baseClient.SendAsync<DeepCoinCancellationResult>(request, parameters, ct).ConfigureAwait(false);
            return result;
        }

        #endregion

        #region Cancel All Orders

        /// <inheritdoc />
        public async Task<HttpResult<DeepCoinCancellationResult>> CancelAllOrdersAsync(string symbol, ProductGroup productGroup, TradeMode tradeMode, PositionType positionType, CancellationToken ct = default)
        {
            var parameters = new Parameters(DeepCoinExchange._parameterSerializationSettings);
            parameters.Add("instrumentID", symbol);
            parameters.Add("ProductGroup", productGroup);
            parameters.Add("IsCrossMargin", tradeMode == TradeMode.Cross ? "1" : "0");
            parameters.Add("IsMergeMode", positionType == PositionType.Merge ? "1" : "0");
            var request = _definitions.GetOrCreate(HttpMethod.Post, _baseClient.BaseAddress, "/deepcoin/trade/swap/cancel-all", DeepCoinExchange.RateLimiter.DeepCoin, 1, true, limitGuard: new SingleLimitGuard(1, TimeSpan.FromSeconds(1), RateLimitWindowType.Sliding));
            var result = await _baseClient.SendAsync<DeepCoinCancellationResult>(request, parameters, ct).ConfigureAwait(false);
            return result;
        }

        #endregion

        #region Get User Trades

        /// <inheritdoc />
        public async Task<HttpResult<DeepCoinUserTrade[]>> GetUserTradesAsync(SymbolType symbolType, string? symbol = null, string? orderId = null, string? afterId = null, string? beforeId = null, DateTime? startTime = null, DateTime? endTime = null, int? limit = null, CancellationToken ct = default)
        {
            var parameters = new Parameters(DeepCoinExchange._parameterSerializationSettings);
            parameters.Add("instType", symbolType);
            parameters.Add("instId", symbol);
            parameters.Add("ordId", orderId);
            parameters.Add("after", afterId);
            parameters.Add("before", beforeId);
            parameters.Add("begin", startTime);
            parameters.Add("end", endTime);
            parameters.Add("limit", limit);
            var request = _definitions.GetOrCreate(HttpMethod.Get, _baseClient.BaseAddress, "/deepcoin/trade/fills", DeepCoinExchange.RateLimiter.DeepCoin, 1, true, limitGuard: new SingleLimitGuard(1, TimeSpan.FromSeconds(1), RateLimitWindowType.Sliding));
            var result = await _baseClient.SendAsync<DeepCoinUserTrade[]>(request, parameters, ct).ConfigureAwait(false);
            return result;
        }

        #endregion

        #region Get Order

        /// <inheritdoc />
        public async Task<HttpResult<DeepCoinOrder>> GetOrderAsync(string symbol, string? orderId = null, string? clientOrderId = null, CancellationToken ct = default)
        {
            if (string.IsNullOrWhiteSpace(orderId) && string.IsNullOrWhiteSpace(clientOrderId))
                throw new ArgumentException("An order id or client order id is required", nameof(orderId));

            var parameters = new Parameters(DeepCoinExchange._parameterSerializationSettings);
            parameters.Add("instId", symbol);
            parameters.Add("ordId", orderId);
            parameters.Add("clOrdId", clientOrderId);
            var request = _definitions.GetOrCreate(HttpMethod.Get, _baseClient.BaseAddress, "/deepcoin/trade/order", DeepCoinExchange.RateLimiter.RestOrder, 1, true);
            var result = await _baseClient.SendAsync<DeepCoinOrder[]>(request, parameters, ct).ConfigureAwait(false);
            if (!result.Success)
                return HttpResult.Fail<DeepCoinOrder>(result);

            if (result.Data?.Length == 0)
                return HttpResult.Fail<DeepCoinOrder>(result, new ServerError(new ErrorInfo(ErrorType.UnknownOrder, "Order not found")));

            if (result.Data == null || result.Data.Length != 1 || result.Data[0] == null)
                return HttpResult.Fail<DeepCoinOrder>(result, new ServerError(new ErrorInfo(ErrorType.Unknown, "Expected one order in the order info response")));

            return HttpResult.Ok(result, result.Data[0]);
        }

        #endregion

        #region Get Open Order

        /// <inheritdoc />
        public async Task<HttpResult<DeepCoinOrder>> GetOpenOrderAsync(string symbol, string orderId, CancellationToken ct = default)
        {
            var parameters = new Parameters(DeepCoinExchange._parameterSerializationSettings);
            parameters.Add("instId", symbol);
            parameters.Add("ordId", orderId);
            var request = _definitions.GetOrCreate(HttpMethod.Get, _baseClient.BaseAddress, "/deepcoin/trade/orderByID", DeepCoinExchange.RateLimiter.DeepCoin, 1, true, limitGuard: new SingleLimitGuard(1, TimeSpan.FromSeconds(1), RateLimitWindowType.Sliding));
            var result = await _baseClient.SendAsync<DeepCoinOrder[]>(request, parameters, ct).ConfigureAwait(false);
            if (!result.Success)
                return HttpResult.Fail<DeepCoinOrder>(result);

            var order = result.Data.SingleOrDefault();
            if (order == null)
                return HttpResult.Fail<DeepCoinOrder>(result, new ServerError(new ErrorInfo(ErrorType.UnknownOrder, "Order not found")));

            return HttpResult.Ok(result, order);
        }

        #endregion

        #region Get Closed Order

        /// <inheritdoc />
        public async Task<HttpResult<DeepCoinOrder>> GetClosedOrderAsync(string symbol, string orderId, CancellationToken ct = default)
        {
            var parameters = new Parameters(DeepCoinExchange._parameterSerializationSettings);
            parameters.Add("instId", symbol);
            parameters.Add("ordId", orderId);
            var request = _definitions.GetOrCreate(HttpMethod.Get, _baseClient.BaseAddress, "/deepcoin/trade/finishOrderByID", DeepCoinExchange.RateLimiter.DeepCoin, 1, true, limitGuard: new SingleLimitGuard(1, TimeSpan.FromSeconds(1), RateLimitWindowType.Sliding));
            var result = await _baseClient.SendAsync<DeepCoinOrder[]>(request, parameters, ct).ConfigureAwait(false);
            if (!result.Success)
                return HttpResult.Fail<DeepCoinOrder>(result);

            var order = result.Data.SingleOrDefault();
            if (order == null)
                return HttpResult.Fail<DeepCoinOrder>(result, new ServerError(new ErrorInfo(ErrorType.UnknownOrder, "Order not found")));

            return HttpResult.Ok(result, order);
        }

        #endregion

        #region Get Closed Orders

        /// <inheritdoc />
        public async Task<HttpResult<DeepCoinOrder[]>> GetClosedOrdersAsync(SymbolType symbolType, string? symbol = null, string? orderId = null, OrderType? orderType = null, OrderStatus? status = null, string? afterId = null, string? beforeId = null, int? limit = null, CancellationToken ct = default)
        {
            var parameters = new Parameters(DeepCoinExchange._parameterSerializationSettings);
            parameters.Add("instType", symbolType);
            parameters.Add("instId", symbol);
            parameters.Add("ordId", orderId);
            parameters.Add("ordType", orderType);
            parameters.Add("state", status);
            parameters.Add("after", afterId);
            parameters.Add("before", beforeId);
            parameters.Add("limit", limit);
            var request = _definitions.GetOrCreate(HttpMethod.Get, _baseClient.BaseAddress, "/deepcoin/trade/orders-history", DeepCoinExchange.RateLimiter.DeepCoin, 1, true, limitGuard: new SingleLimitGuard(1, TimeSpan.FromSeconds(1), RateLimitWindowType.Sliding));
            var result = await _baseClient.SendAsync<DeepCoinOrder[]>(request, parameters, ct).ConfigureAwait(false);
            return result;
        }

        #endregion

        #region Get Open Orders

        /// <inheritdoc />
        public async Task<HttpResult<DeepCoinOrder[]>> GetOpenOrdersAsync(string? symbol = null, int? page = null, int? pageSize = null, string? orderId = null, CancellationToken ct = default)
        {
            var parameters = new Parameters(DeepCoinExchange._parameterSerializationSettings);
            parameters.Add("instId", symbol);
            parameters.Add("index", page ?? 1);
            parameters.Add("limit", pageSize);
            parameters.Add("ordId", orderId);
            var request = _definitions.GetOrCreate(HttpMethod.Get, _baseClient.BaseAddress, "/deepcoin/trade/v2/orders-pending", DeepCoinExchange.RateLimiter.DeepCoin, 1, true, limitGuard: new SingleLimitGuard(1, TimeSpan.FromSeconds(1), RateLimitWindowType.Sliding));
            var result = await _baseClient.SendAsync<DeepCoinOrder[]>(request, parameters, ct).ConfigureAwait(false);
            return result;
        }

        #endregion

        #region Set Tp Sl

        /// <inheritdoc />
        public async Task<HttpResult> SetTpSlAsync(string orderId, decimal? takeProfitTriggerPrice = null, decimal? stopLossTriggerPrice = null, CancellationToken ct = default)
        {
            var parameters = new Parameters(DeepCoinExchange._parameterSerializationSettings);
            parameters.Add("orderSysID", orderId);
            parameters.Add("tpTriggerPx", takeProfitTriggerPrice);
            parameters.Add("slTriggerPx", stopLossTriggerPrice);
            var request = _definitions.GetOrCreate(HttpMethod.Post, _baseClient.BaseAddress, "/deepcoin/trade/replace-order-sltp", DeepCoinExchange.RateLimiter.DeepCoin, 1, true, limitGuard: new SingleLimitGuard(1, TimeSpan.FromSeconds(1), RateLimitWindowType.Sliding));
            var result = await _baseClient.SendAsync(request, parameters, ct).ConfigureAwait(false);
            return result;
        }

        #endregion

        #region Set Position Tp Sl

        /// <inheritdoc />
        public async Task<HttpResult<DeepCoinOrderResult>> SetPositionTpSlAsync(
            SymbolType symbolType,
            string symbol,
            PositionSide? positionSide = null,
            PositionType? positionType = null,
            TradeMode? tradeMode = null,
            string? positionId = null,
            decimal? quantity = null,
            decimal? tpTriggerPrice = null, 
            PriceType? tpTriggerPriceType = null,
            decimal? tpOrderPrice = null, 
            decimal? slTriggerPrice = null,
            PriceType? slTriggerPriceType = null,
            decimal? slOrderPrice = null,
            CancellationToken ct = default)
        {
            var parameters = new Parameters(DeepCoinExchange._parameterSerializationSettings);
            parameters.Add("instType", symbolType);
            parameters.Add("instId", symbol);
            parameters.Add("posSide", positionSide);
            parameters.Add("mrgPosition", positionType);
            parameters.Add("tdMode", tradeMode);
            parameters.Add("posId", positionId);
            parameters.Add("tpTriggerPx", tpTriggerPrice);
            parameters.Add("tpTriggerPxType", tpTriggerPriceType);
            parameters.Add("tpOrdPx", tpOrderPrice);
            parameters.Add("slTriggerPx", slTriggerPrice);
            parameters.Add("slTriggerPxType", slTriggerPriceType);
            parameters.Add("slOrdPx", slOrderPrice);
            parameters.Add("sz", quantity);
            var request = _definitions.GetOrCreate(HttpMethod.Post, _baseClient.BaseAddress, "/deepcoin/trade/set-position-sltp", DeepCoinExchange.RateLimiter.DeepCoin, 1, true, limitGuard: new SingleLimitGuard(1, TimeSpan.FromSeconds(1), RateLimitWindowType.Sliding));
            var result = await _baseClient.SendAsync<DeepCoinOrderResult>(request, parameters, ct).ConfigureAwait(false);
            return result;
        }

        #endregion

        #region Cancel Position Tp Sl

        /// <inheritdoc />
        public async Task<HttpResult<DeepCoinOrderResult>> CancelPositionTpSlAsync(
            SymbolType symbolType,
            string symbol,
            string orderId,
            CancellationToken ct = default)
        {
            var parameters = new Parameters(DeepCoinExchange._parameterSerializationSettings);
            parameters.Add("instType", symbolType);
            parameters.Add("instId", symbol);
            parameters.Add("ordId", orderId);
            var request = _definitions.GetOrCreate(HttpMethod.Post, _baseClient.BaseAddress, "/deepcoin/trade/cancel-position-sltp", DeepCoinExchange.RateLimiter.DeepCoin, 1, true, limitGuard: new SingleLimitGuard(1, TimeSpan.FromSeconds(1), RateLimitWindowType.Sliding));
            var result = await _baseClient.SendAsync<DeepCoinOrderResult>(request, parameters, ct).ConfigureAwait(false);
            return result;
        }

        #endregion

        #region Edit Position Tp Sl

        /// <inheritdoc />
        public async Task<HttpResult<DeepCoinOrderResult>> EditPositionTpSlAsync(
            SymbolType symbolType,
            string symbol,
            string orderId,
            PositionSide? positionSide = null,
            PositionType? positionType = null,
            TradeMode? tradeMode = null,
            string? positionId = null,
            decimal? quantity = null,
            decimal? tpTriggerPrice = null,
            PriceType? tpTriggerPriceType = null,
            decimal? tpOrderPrice = null,
            decimal? slTriggerPrice = null,
            PriceType? slTriggerPriceType = null,
            decimal? slOrderPrice = null,
            CancellationToken ct = default)
        {
            var parameters = new Parameters(DeepCoinExchange._parameterSerializationSettings);
            parameters.Add("instType", symbolType);
            parameters.Add("instId", symbol);
            parameters.Add("ordId", orderId);
            parameters.Add("posSide", positionSide);
            parameters.Add("mrgPosition", positionType);
            parameters.Add("tdMode", tradeMode);
            parameters.Add("posId", positionId);
            parameters.Add("tpTriggerPx", tpTriggerPrice);
            parameters.Add("tpTriggerPxType", tpTriggerPriceType);
            parameters.Add("tpOrdPx", tpOrderPrice);
            parameters.Add("slTriggerPx", slTriggerPrice);
            parameters.Add("slTriggerPxType", slTriggerPriceType);
            parameters.Add("slOrdPx", slOrderPrice);
            parameters.Add("sz", quantity);
            var request = _definitions.GetOrCreate(HttpMethod.Post, _baseClient.BaseAddress, "/deepcoin/trade/modify-position-sltp", DeepCoinExchange.RateLimiter.DeepCoin, 1, true, limitGuard: new SingleLimitGuard(1, TimeSpan.FromSeconds(1), RateLimitWindowType.Sliding));
            var result = await _baseClient.SendAsync<DeepCoinOrderResult>(request, parameters, ct).ConfigureAwait(false);
            return result;
        }

        #endregion

        #region Close Positions

        /// <inheritdoc />
        public async Task<HttpResult<DeepCoinClosePosResult>> ClosePositionsAsync(
            ProductGroup productGroup,
            string symbol,
            IEnumerable<string> positionIds,
            CancellationToken ct = default)
        {
            var parameters = new Parameters(DeepCoinExchange._parameterSerializationSettings);
            parameters.Add("productGroup", productGroup);
            parameters.Add("instId", symbol);
            parameters.Add("positionIds", positionIds.ToArray());
            var request = _definitions.GetOrCreate(HttpMethod.Post, _baseClient.BaseAddress, "/deepcoin/trade/close-position-by-ids", DeepCoinExchange.RateLimiter.DeepCoin, 1, true, limitGuard: new SingleLimitGuard(1, TimeSpan.FromSeconds(1), RateLimitWindowType.Sliding));
            var result = await _baseClient.SendAsync<DeepCoinClosePosResult>(request, parameters, ct).ConfigureAwait(false);
            return result;
        }

        #endregion

        #region Place Trigger Order

        /// <inheritdoc />
        public async Task<HttpResult<DeepCoinOrderResult>> PlaceTriggerOrderAsync(
            ProductGroup productGroup,
            string symbol,
            OrderSide side,
            OrderType orderType,
            decimal quantity,
            TradeMode tradeMode,
            decimal? price = null,
            PositionSide? positionSide = null,
            PositionType? positionType = null,
            string? closePosId = null,
            decimal? triggerPrice = null,
            PriceType? triggerPriceType = null,
            decimal? tpTriggerPrice = null,
            PriceType? tpTriggerPriceType = null,
            decimal? tpOrderPrice = null,
            decimal? slTriggerPrice = null,
            PriceType? slTriggerPriceType = null,
            decimal? slOrderPrice = null,
            CancellationToken ct = default)
        {
            var parameters = new Parameters(DeepCoinExchange._parameterSerializationSettings);
            parameters.Add("instId", symbol);
            parameters.Add("productGroup", productGroup);
            parameters.Add("side", side);
            parameters.Add("ordType", orderType);
            parameters.Add("size", quantity);
            parameters.Add("px", price);
            parameters.Add("posSide", positionSide);
            parameters.Add("isCrossMargin", tradeMode == TradeMode.Isolated ? "0" : "1");
            parameters.Add("tdMode", tradeMode);
            parameters.Add("mrgPosition", positionType);
            parameters.Add("closePosId", closePosId);
            parameters.Add("triggerPrice", triggerPrice);
            parameters.Add("triggerPxType", tpTriggerPriceType);
            parameters.Add("tpTriggerPx", tpTriggerPrice);
            parameters.Add("tpTriggerPxType", tpTriggerPriceType);
            parameters.Add("tpOrdPx", tpOrderPrice);
            parameters.Add("slTriggerPx", slTriggerPrice);
            parameters.Add("slTriggerPxType", slTriggerPriceType);
            parameters.Add("slOrdPx", slOrderPrice);
            var request = _definitions.GetOrCreate(HttpMethod.Post, _baseClient.BaseAddress, "/deepcoin/trade/order", DeepCoinExchange.RateLimiter.RestOrder, 1, true, limitGuard: new SingleLimitGuard(1, TimeSpan.FromSeconds(1), RateLimitWindowType.Sliding));
            var result = await _baseClient.SendAsync<DeepCoinOrderResult>(request, parameters, ct).ConfigureAwait(false);
            if (!result.Success)
                return result;

            if (result.Data.ResultCode != 0)
                return HttpResult.Fail<DeepCoinOrderResult>(result, new ServerError(result.Data.ResultCode, _baseClient.GetErrorInfo(result.Data.ResultCode, result.Data.ResultMessage!)));

            return result;
        }

        #endregion

        #region Get Open Trigger Orders

        /// <inheritdoc />
        public async Task<HttpResult<DeepCoinTriggerOrder[]>> GetOpenTriggerOrdersAsync(
            SymbolType type,
            string symbol,
            OrderType? orderType = null,
            int? limit = null, 
            CancellationToken ct = default)
        {
            var parameters = new Parameters(DeepCoinExchange._parameterSerializationSettings);
            parameters.Add("instType", type);
            parameters.Add("instId", symbol);
            parameters.Add("orderType", orderType);
            parameters.Add("limit", limit);
            var request = _definitions.GetOrCreate(HttpMethod.Get, _baseClient.BaseAddress, "/deepcoin/trade/trigger-orders-pending", DeepCoinExchange.RateLimiter.DeepCoin, 1, true, limitGuard: new SingleLimitGuard(1, TimeSpan.FromSeconds(1), RateLimitWindowType.Sliding));
            return await _baseClient.SendAsync<DeepCoinTriggerOrder[]>(request, parameters, ct).ConfigureAwait(false);            
        }

        #endregion

        #region Get Closed Trigger Orders

        /// <inheritdoc />
        public async Task<HttpResult<DeepCoinClosedTriggerOrder[]>> GetClosedTriggerOrdersAsync(
            SymbolType type, 
            string symbol,
            OrderType? orderType = null,
            string? orderId = null,
            int? limit = null, 
            CancellationToken ct = default)
        {
            var parameters = new Parameters(DeepCoinExchange._parameterSerializationSettings);
            parameters.Add("instType", type);
            parameters.Add("instId", symbol);
            parameters.Add("ordId", orderId);
            parameters.Add("orderType", orderType);
            parameters.Add("limit", limit);
            var request = _definitions.GetOrCreate(HttpMethod.Get, _baseClient.BaseAddress, "/deepcoin/trade/trigger-orders-history", DeepCoinExchange.RateLimiter.DeepCoin, 1, true, limitGuard: new SingleLimitGuard(1, TimeSpan.FromSeconds(1), RateLimitWindowType.Sliding));
            return await _baseClient.SendAsync<DeepCoinClosedTriggerOrder[]>(request, parameters, ct).ConfigureAwait(false);
        }

        #endregion

        #region Cancel Trigger Order

        /// <inheritdoc />
        public async Task<HttpResult<DeepCoinOrderResult>> CancelTriggerOrderAsync(string symbol, string orderId, CancellationToken ct = default)
        {
            var parameters = new Parameters(DeepCoinExchange._parameterSerializationSettings);
            parameters.Add("instId", symbol);
            parameters.Add("ordId", orderId);
            var request = _definitions.GetOrCreate(HttpMethod.Post, _baseClient.BaseAddress, "/deepcoin/trade/cancel-trigger-order", DeepCoinExchange.RateLimiter.DeepCoin, 1, true, limitGuard: new SingleLimitGuard(1, TimeSpan.FromSeconds(1), RateLimitWindowType.Sliding));
            var result = await _baseClient.SendAsync<DeepCoinOrderResult>(request, parameters, ct).ConfigureAwait(false);
            return result;
        }

        #endregion

        #region Cancel All Trigger Orders

        /// <inheritdoc />
        public async Task<HttpResult<DeepCoinCancellationResult>> CancelAllTriggerOrdersAsync(ProductGroup productGroup, string? symbol = null, TradeMode? tradeMode = null, PositionType? positionType = null, CancellationToken ct = default)
        {
            var parameters = new Parameters(DeepCoinExchange._parameterSerializationSettings);
            parameters.Add("instrumentID", symbol);
            parameters.Add("ProductGroup", productGroup);
            parameters.Add("IsCrossMargin", tradeMode == null ? null : tradeMode == TradeMode.Cross ? "1" : "0");
            parameters.Add("IsMergeMode", positionType == null ? null : positionType == PositionType.Merge ? "1" : "0");
            var request = _definitions.GetOrCreate(HttpMethod.Post, _baseClient.BaseAddress, "/deepcoin/trade/swap/cancel-trigger-all", DeepCoinExchange.RateLimiter.DeepCoin, 1, true, limitGuard: new SingleLimitGuard(1, TimeSpan.FromSeconds(1), RateLimitWindowType.Sliding));
            var result = await _baseClient.SendAsync<DeepCoinCancellationResult>(request, parameters, ct).ConfigureAwait(false);
            return result;
        }

        #endregion

    }
}
