using System.Collections.Generic;
using System.Threading.Tasks;
using System.Threading;
using CryptoExchange.Net.Objects;
using DeepCoin.Net.Enums;
using DeepCoin.Net.Objects.Models;
using System;

namespace DeepCoin.Net.Interfaces.Clients.ExchangeApi
{
    /// <summary>
    /// DeepCoin Exchange trading endpoints, placing and managing orders.
    /// </summary>
    public interface IDeepCoinRestClientExchangeApiTrading
    {
        /// <summary>
        /// Get positions list
        /// <para>
        /// Docs:<br />
        /// <a href="https://www.deepcoin.com/docs/DeepCoinAccount/accountPositions" /><br />
        /// Endpoint:<br />
        /// GET /deepcoin/account/positions
        /// </para>
        /// </summary>
        /// <param name="symbolType">["<c>instType</c>"] Symbol type</param>
        /// <param name="symbol">["<c>instId</c>"] The symbol, for example `ETH-USDT-SWAP`</param>
        /// <param name="ct">Cancellation token</param>
        Task<HttpResult<DeepCoinPosition[]>> GetPositionsAsync(SymbolType symbolType, string? symbol = null, CancellationToken ct = default);

        /// <summary>
        /// Get position history
        /// <para>
        /// Docs:<br />
        /// <a href="https://www.deepcoin.com/docs/DeepCoinAccount/accountPositionsHistory" /><br />
        /// Endpoint:<br />
        /// GET /deepcoin/account/positions-history
        /// </para>
        /// </summary>
        /// <param name="symbol">["<c>instId</c>"] The symbol, for example `ETH-USDT-SWAP`</param>
        /// <param name="tradeMode">["<c>mgnMode</c>"] Filter by trade mode</param>
        /// <param name="positionType">["<c>mrgPosition</c>"] Filter by position type</param>
        /// <param name="positionId">["<c>posId</c>"] Filter by position id</param>
        /// <param name="startTime">["<c>startTime</c>"] Filter by start time</param>
        /// <param name="endTime">["<c>endTime</c>"] Filter by end time</param>
        /// <param name="limit">["<c>limit</c>"] Limit the number of results, max 100</param>
        /// <param name="ct">Cancellation token</param>
        Task<HttpResult<DeepCoinPositionHistory[]>> GetPositionHistoryAsync(
            string? symbol = null,
            TradeMode? tradeMode = null,
            PositionType? positionType = null,
            string? positionId = null,
            DateTime? startTime = null,
            DateTime? endTime = null,
            int? limit = null,
            CancellationToken ct = default);

        /// <summary>
        /// Place a new order
        /// <para>
        /// Docs:<br />
        /// <a href="https://www.deepcoin.com/docs/DeepCoinTrade/order#place-order" /><br />
        /// Endpoint:<br />
        /// POST /deepcoin/trade/order
        /// </para>
        /// </summary>
        /// <param name="symbol">["<c>instId</c>"] Symbol name, for example `ETH-USDT`</param>
        /// <param name="side">["<c>side</c>"] Order side</param>
        /// <param name="orderType">["<c>ordType</c>"] Order type</param>
        /// <param name="quantity">["<c>sz</c>"] Quantity</param>
        /// <param name="price">["<c>px</c>"] Limit price</param>
        /// <param name="tradeMode">["<c>tdMode</c>"] Margin mode</param>
        /// <param name="asset">["<c>ccy</c>"] Margin asset, for example `ETH`</param>
        /// <param name="clientOrderId">["<c>clOrdId</c>"] Client order id</param>
        /// <param name="quantityType">["<c>tgtCcy</c>"] Quantity type</param>
        /// <param name="positionSide">["<c>posSide</c>"] Position side</param>
        /// <param name="positionType">["<c>mrgPosition</c>"] Position type</param>
        /// <param name="closePosId">["<c>closePosId</c>"] Id of position to close</param>
        /// <param name="reduceOnly">["<c>reduceOnly</c>"] Reduce only</param>
        /// <param name="tpTriggerPrice">["<c>tpTriggerPx</c>"] Take profit trigger price</param>
        /// <param name="slTriggerPrice">["<c>slTriggerPx</c>"] Stop loss trigger price</param>
        /// <param name="ct">Cancellation token</param>
        Task<HttpResult<DeepCoinOrderResult>> PlaceOrderAsync(string symbol, OrderSide side, OrderType orderType, decimal quantity, decimal? price = null, TradeMode? tradeMode = null, string? asset = null, string? clientOrderId = null, QuantityType? quantityType = null, PositionSide? positionSide = null, PositionType? positionType = null, string? closePosId = null, bool? reduceOnly = null, decimal? tpTriggerPrice = null, decimal? slTriggerPrice = null, CancellationToken ct = default);

        /// <summary>
        /// Edit an existing order. Spot not supported.
        /// <para>
        /// Docs:<br />
        /// <a href="https://www.deepcoin.com/docs/DeepCoinTrade/replaceOrder" /><br />
        /// Endpoint:<br />
        /// POST /deepcoin/trade/replace-order
        /// </para>
        /// </summary>
        /// <param name="orderId">["<c>OrderSysID</c>"] Order id, either this or clientOrderId should be provided</param>
        /// <param name="clientOrderId">["<c>clOrdId</c>"] Client order id, either this or orderId should be provided</param>
        /// <param name="price">["<c>price</c>"] New price</param>
        /// <param name="quantity">["<c>volume</c>"] New quantity</param>
        /// <param name="ct">Cancellation token</param>
        Task<HttpResult<DeepCoinOrderResult>> EditOrderAsync(string? orderId = null, string? clientOrderId = null, decimal? price = null, decimal? quantity = null, CancellationToken ct = default);

        /// <summary>
        /// Cancel an open order
        /// <para>
        /// Docs:<br />
        /// <a href="https://www.deepcoin.com/docs/DeepCoinTrade/cancelOrder" /><br />
        /// Endpoint:<br />
        /// POST /deepcoin/trade/cancel-order
        /// </para>
        /// </summary>
        /// <param name="symbol">["<c>instId</c>"] The symbol, for example `ETH-USDT`</param>
        /// <param name="orderId">["<c>ordId</c>"] Order id, either this or clientOrderId should be provided</param>
        /// <param name="clientOrderId">["<c>clOrdId</c>"] Client order id, either this or orderId should be provided</param>
        /// <param name="ct">Cancellation token</param>
        Task<HttpResult<DeepCoinOrderResult>> CancelOrderAsync(string symbol, string? orderId = null, string? clientOrderId = null, CancellationToken ct = default);

        /// <summary>
        /// Cancel multiple orders. Make sure to check the result data of the call to see if orders actually successfully canceled
        /// <para>
        /// Docs:<br />
        /// <a href="https://www.deepcoin.com/docs/DeepCoinTrade/batchCancelOrder" /><br />
        /// Endpoint:<br />
        /// POST /deepcoin/trade/batch-cancel-order
        /// </para>
        /// </summary>
        /// <param name="orderIds">["<c>OrderSysIDs</c>"] Ids of orders to cancel</param>
        /// <param name="ct">Cancellation token</param>
        Task<HttpResult<DeepCoinCancellationResult>> CancelOrdersAsync(IEnumerable<string> orderIds, CancellationToken ct = default);

        /// <summary>
        /// Cancel all orders matching the parameters
        /// <para>
        /// Docs:<br />
        /// <a href="https://www.deepcoin.com/docs/DeepCoinTrade/cancelAllOrder" /><br />
        /// Endpoint:<br />
        /// POST /deepcoin/trade/swap/cancel-all
        /// </para>
        /// </summary>
        /// <param name="symbol">["<c>instrumentID</c>"] The symbol, for example `ETH-USDT`</param>
        /// <param name="productGroup">["<c>ProductGroup</c>"] Product group</param>
        /// <param name="marginMode">["<c>IsCrossMargin</c>"] Margin mode</param>
        /// <param name="positionType">["<c>IsMergeMode</c>"] Position type</param>
        /// <param name="ct">Cancellation token</param>
        Task<HttpResult<DeepCoinCancellationResult>> CancelAllOrdersAsync(string symbol, ProductGroup productGroup, TradeMode marginMode, PositionType positionType, CancellationToken ct = default);

        /// <summary>
        /// Cancel all trigger orders matching the parameters
        /// <para>
        /// Docs:<br />
        /// <a href="https://www.deepcoin.com/docs/DeepCoinTrade/cancelTriggerAll" /><br />
        /// Endpoint:<br />
        /// POST /deepcoin/trade/swap/cancel-trigger-all
        /// </para>
        /// </summary>
        /// <param name="symbol">["<c>instrumentID</c>"] The symbol, for example `ETH-USDT`</param>
        /// <param name="productGroup">["<c>ProductGroup</c>"] Product group</param>
        /// <param name="tradeMode">["<c>IsCrossMargin</c>"] Margin mode</param>
        /// <param name="positionType">["<c>IsMergeMode</c>"] Position type</param>
        /// <param name="ct">Cancellation token</param>
        Task<HttpResult<DeepCoinCancellationResult>> CancelAllTriggerOrdersAsync(ProductGroup productGroup, string? symbol = null, TradeMode? tradeMode = null, PositionType? positionType = null, CancellationToken ct = default);

        /// <summary>
        /// Cancel a trigger order
        /// <para>
        /// Docs:<br />
        /// <a href="https://www.deepcoin.com/docs/DeepCoinTrade/cancelTriggerOrder" /><br />
        /// Endpoint:<br />
        /// POST /deepcoin/trade/cancel-trigger-order
        /// </para>
        /// </summary>
        /// <param name="symbol">["<c>instId</c>"] The symbol, for example `ETH-USDT`</param>
        /// <param name="orderId">["<c>ordId</c>"] Order id</param>
        /// <param name="ct">Cancellation token</param>
        Task<HttpResult<DeepCoinOrderResult>> CancelTriggerOrderAsync(string symbol, string orderId, CancellationToken ct = default);

        /// <summary>
        /// Get user trades
        /// <para>
        /// Docs:<br />
        /// <a href="https://www.deepcoin.com/docs/DeepCoinTrade/tradeFills" /><br />
        /// Endpoint:<br />
        /// GET /deepcoin/trade/fills
        /// </para>
        /// </summary>
        /// <param name="symbolType">["<c>instType</c>"] Symbol type</param>
        /// <param name="symbol">["<c>instId</c>"] Filter by symbol, for example `ETH-USDT`</param>
        /// <param name="orderId">["<c>ordId</c>"] Filter by order id</param>
        /// <param name="afterId">["<c>after</c>"] Retrieve older fills using the last bill ID of the previous page</param>
        /// <param name="beforeId">["<c>before</c>"] Return results before this id</param>
        /// <param name="startTime">["<c>begin</c>"] Filter by start time</param>
        /// <param name="endTime">["<c>end</c>"] Filter by end time</param>
        /// <param name="limit">["<c>limit</c>"] Max number of results</param>
        /// <param name="ct">Cancellation token</param>
        Task<HttpResult<DeepCoinUserTrade[]>> GetUserTradesAsync(SymbolType symbolType, string? symbol = null, string? orderId = null, string? afterId = null, string? beforeId = null, DateTime? startTime = null, DateTime? endTime = null, int? limit = null, CancellationToken ct = default);

        /// <summary>
        /// Get an order by exchange order id or client order id. Searches historical orders first, then pending orders.
        /// <para>
        /// Docs:<br />
        /// <a href="https://www.deepcoin.com/docs/DeepCoinTrade/order#get-order-info" /><br />
        /// Endpoint:<br />
        /// GET /deepcoin/trade/order
        /// </para>
        /// </summary>
        /// <remarks>
        /// REST visibility can lag newly accepted or filled orders. A missing result immediately after placement does not prove that the order was rejected.
        /// Use private WebSocket order or trade updates for timely order lifecycle changes.
        /// </remarks>
        /// <param name="symbol">["<c>instId</c>"] The symbol, for example `ETH-USDT` or `ETH-USDT-SWAP`</param>
        /// <param name="orderId">["<c>ordId</c>"] Order id. Either this or clientOrderId is required; takes priority when both are provided.</param>
        /// <param name="clientOrderId">["<c>clOrdId</c>"] Client order id, 1-20 characters. Returns the most recent matching order when the id was reused.</param>
        /// <param name="ct">Cancellation token</param>
        Task<HttpResult<DeepCoinOrder>> GetOrderAsync(string symbol, string? orderId = null, string? clientOrderId = null, CancellationToken ct = default);

        /// <summary>
        /// Get a open order by id
        /// <para>
        /// Docs:<br />
        /// <a href="https://www.deepcoin.com/docs/DeepCoinTrade/orderByID" /><br />
        /// Endpoint:<br />
        /// GET /deepcoin/trade/orderByID
        /// </para>
        /// </summary>
        /// <param name="symbol">["<c>instId</c>"] The symbol, for example `ETH-USDT`</param>
        /// <param name="orderId">["<c>ordId</c>"] Order id</param>
        /// <param name="ct">Cancellation token</param>
        Task<HttpResult<DeepCoinOrder>> GetOpenOrderAsync(string symbol, string orderId, CancellationToken ct = default);

        /// <summary>
        /// Get closed order by id
        /// <para>
        /// Docs:<br />
        /// <a href="https://www.deepcoin.com/docs/DeepCoinTrade/finishOrderByID" /><br />
        /// Endpoint:<br />
        /// GET /deepcoin/trade/finishOrderByID
        /// </para>
        /// </summary>
        /// <param name="symbol">["<c>instId</c>"] The symbol, for example `ETH-USDT`</param>
        /// <param name="orderId">["<c>ordId</c>"] Order id</param>
        /// <param name="ct">Cancellation token</param>
        Task<HttpResult<DeepCoinOrder>> GetClosedOrderAsync(string symbol, string orderId, CancellationToken ct = default);

        /// <summary>
        /// Get closed order history
        /// <para>
        /// Docs:<br />
        /// <a href="https://www.deepcoin.com/docs/DeepCoinTrade/ordersHistory" /><br />
        /// Endpoint:<br />
        /// GET /deepcoin/trade/orders-history
        /// </para>
        /// </summary>
        /// <param name="symbolType">["<c>instType</c>"] Symbol type</param>
        /// <param name="symbol">["<c>instId</c>"] Filter by symbol, for example `ETH-USDT`</param>
        /// <param name="orderId">["<c>ordId</c>"] Filter by order id</param>
        /// <param name="orderType">["<c>ordType</c>"] Filter by order type</param>
        /// <param name="status">["<c>state</c>"] Filter by order status</param>
        /// <param name="afterId">["<c>after</c>"] Return results after this id</param>
        /// <param name="beforeId">["<c>before</c>"] Return results before this id</param>
        /// <param name="limit">["<c>limit</c>"] Max number of results, max 100</param>
        /// <param name="ct">Cancellation token</param>
        Task<HttpResult<DeepCoinOrder[]>> GetClosedOrdersAsync(SymbolType symbolType, string? symbol = null, string? orderId = null, OrderType? orderType = null, OrderStatus? status = null, string? afterId = null, string? beforeId = null, int? limit = null, CancellationToken ct = default);

        /// <summary>
        /// Get open orders
        /// <para>
        /// Docs:<br />
        /// <a href="https://www.deepcoin.com/docs/DeepCoinTrade/ordersPendingV2" /><br />
        /// Endpoint:<br />
        /// GET /deepcoin/trade/v2/orders-pending
        /// </para>
        /// </summary>
        /// <param name="symbol">["<c>instId</c>"] Optional symbol filter, for example `ETH-USDT`</param>
        /// <param name="page">["<c>index</c>"] Page index</param>
        /// <param name="pageSize">["<c>limit</c>"] Page size</param>
        /// <param name="orderId">["<c>ordId</c>"] Filter by order id</param>
        /// <param name="ct">Cancellation token</param>
        Task<HttpResult<DeepCoinOrder[]>> GetOpenOrdersAsync(string? symbol = null, int? page = null, int? pageSize = null, string? orderId = null, CancellationToken ct = default);

        /// <summary>
        /// Set take profit / stop loss trigger price for an order
        /// <para>
        /// Docs:<br />
        /// <a href="https://www.deepcoin.com/docs/DeepCoinTrade/replaceTPSL" /><br />
        /// Endpoint:<br />
        /// POST /deepcoin/trade/replace-order-sltp
        /// </para>
        /// </summary>
        /// <param name="orderId">["<c>orderSysID</c>"] Order id</param>
        /// <param name="takeProfitTriggerPrice">["<c>tpTriggerPx</c>"] Take profit trigger price</param>
        /// <param name="stopLossTriggerPrice">["<c>slTriggerPx</c>"] Stop loss trigger price</param>
        /// <param name="ct">Cancellation token</param>
        Task<HttpResult> SetTpSlAsync(string orderId, decimal? takeProfitTriggerPrice = null, decimal? stopLossTriggerPrice = null, CancellationToken ct = default);

        /// <summary>
        /// Set the take profit / stop loss triggers for a position
        /// <para>
        /// Docs:<br />
        /// <a href="https://www.deepcoin.com/docs/DeepCoinTrade/setPositionSlTp" /><br />
        /// Endpoint:<br />
        /// POST /deepcoin/trade/set-position-sltp
        /// </para>
        /// </summary>
        /// <param name="symbolType">["<c>instType</c>"] The symbol type</param>
        /// <param name="symbol">["<c>instId</c>"] The symbol, for example `ETH-USDT`</param>
        /// <param name="positionSide">["<c>posSide</c>"] The position side</param>
        /// <param name="positionType">["<c>mrgPosition</c>"] The position type</param>
        /// <param name="tradeMode">["<c>tdMode</c>"] The trade mode</param>
        /// <param name="positionId">["<c>posId</c>"] The position id</param>
        /// <param name="quantity">["<c>sz</c>"] The quantity, null for whole position</param>
        /// <param name="tpTriggerPrice">["<c>tpTriggerPx</c>"] The take profit trigger price</param>
        /// <param name="tpTriggerPriceType">["<c>tpTriggerPxType</c>"] The take profit trigger price type</param>
        /// <param name="tpOrderPrice">["<c>tpOrdPx</c>"] The take profit order price</param>
        /// <param name="slTriggerPrice">["<c>slTriggerPx</c>"] The stop loss trigger price</param>
        /// <param name="slTriggerPriceType">["<c>slTriggerPxType</c>"] The stop loss trigger price type</param>
        /// <param name="slOrderPrice">["<c>slOrdPx</c>"] The stop loss order price</param>
        /// <param name="ct">Cancellation token</param>
        Task<HttpResult<DeepCoinOrderResult>> SetPositionTpSlAsync(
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
            CancellationToken ct = default);

        /// <summary>
        /// Cancel the tp/sl settings for a position
        /// <para>
        /// Docs:<br />
        /// <a href="https://www.deepcoin.com/docs/DeepCoinTrade/cancelPositionSlTp" /><br />
        /// Endpoint:<br />
        /// POST /deepcoin/trade/cancel-position-sltp
        /// </para>
        /// </summary>
        /// <param name="symbolType">["<c>instType</c>"] The symbol type</param>
        /// <param name="symbol">["<c>instId</c>"] The symbol, for example `ETH-USDT`</param>
        /// <param name="orderId">["<c>ordId</c>"] The tp/sl order id</param>
        /// <param name="ct">Cancellation token</param>
        Task<HttpResult<DeepCoinOrderResult>> CancelPositionTpSlAsync(
            SymbolType symbolType,
            string symbol,
            string orderId,
            CancellationToken ct = default);

        /// <summary>
        /// Edit the take profit / stop loss triggers for a position
        /// <para>
        /// Docs:<br />
        /// <a href="https://www.deepcoin.com/docs/DeepCoinTrade/modifyPositionSlTp" /><br />
        /// Endpoint:<br />
        /// POST /deepcoin/trade/modify-position-sltp
        /// </para>
        /// </summary>
        /// <param name="symbolType">["<c>instType</c>"] The symbol type</param>
        /// <param name="symbol">["<c>instId</c>"] The symbol, for example `ETH-USDT`</param>
        /// <param name="orderId">["<c>ordId</c>"] The tp/sl order id</param>
        /// <param name="positionSide">["<c>posSide</c>"] The position side</param>
        /// <param name="positionType">["<c>mrgPosition</c>"] The position type</param>
        /// <param name="tradeMode">["<c>tdMode</c>"] The trade mode</param>
        /// <param name="positionId">["<c>posId</c>"] The position id</param>
        /// <param name="quantity">["<c>sz</c>"] The quantity, null for whole position</param>
        /// <param name="tpTriggerPrice">["<c>tpTriggerPx</c>"] The take profit trigger price</param>
        /// <param name="tpTriggerPriceType">["<c>tpTriggerPxType</c>"] The take profit trigger price type</param>
        /// <param name="tpOrderPrice">["<c>tpOrdPx</c>"] The take profit order price</param>
        /// <param name="slTriggerPrice">["<c>slTriggerPx</c>"] The stop loss trigger price</param>
        /// <param name="slTriggerPriceType">["<c>slTriggerPxType</c>"] The stop loss trigger price type</param>
        /// <param name="slOrderPrice">["<c>slOrdPx</c>"] The stop loss order price</param>
        /// <param name="ct">Cancellation token</param>
        Task<HttpResult<DeepCoinOrderResult>> EditPositionTpSlAsync(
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
           CancellationToken ct = default);

        /// <summary>
        /// Close positions by id
        /// <para>
        /// Docs:<br />
        /// <a href="https://www.deepcoin.com/docs/DeepCoinTrade/closePositionByIds" /><br />
        /// Endpoint:<br />
        /// POST /deepcoin/trade/close-position-by-ids
        /// </para>
        /// </summary>
        /// <param name="productGroup">["<c>productGroup</c>"] Product group</param>
        /// <param name="symbol">["<c>instId</c>"] The symbol, for example `ETH-USDT`</param>
        /// <param name="positionIds">["<c>positionIds</c>"] The position ids</param>
        /// <param name="ct">Cancellation token</param>
        Task<HttpResult<DeepCoinClosePosResult>> ClosePositionsAsync(
            ProductGroup productGroup,
            string symbol,
            IEnumerable<string> positionIds,
            CancellationToken ct = default);

        /// <summary>
        /// Place a new trigger order
        /// <para>
        /// Docs:<br />
        /// <a href="https://www.deepcoin.com/docs/DeepCoinTrade/triggerOrder" /><br />
        /// Endpoint:<br />
        /// POST /deepcoin/trade/trigger-order
        /// </para>
        /// </summary>
        /// <param name="productGroup">["<c>productGroup</c>"] Product group</param>
        /// <param name="symbol">["<c>instId</c>"] The symbol, for example `ETH-USDT`</param>
        /// <param name="side">["<c>side</c>"] Order side</param>
        /// <param name="orderType">["<c>ordType</c>"] Order type</param>
        /// <param name="quantity">["<c>size</c>"] Order quantity</param>
        /// <param name="tradeMode">["<c>tdMode</c>"] Trade mode</param>
        /// <param name="price">["<c>px</c>"] Order price</param>
        /// <param name="positionSide">["<c>posSide</c>"] Position side</param>
        /// <param name="positionType">["<c>mrgPosition</c>"] Position type</param>
        /// <param name="closePosId">["<c>closePosId</c>"] Close position id</param>
        /// <param name="triggerPrice">["<c>triggerPrice</c>"] Trigger price</param>
        /// <param name="triggerPriceType">["<c>triggerPxType</c>"] Trigger price type</param>
        /// <param name="tpTriggerPrice">["<c>tpTriggerPx</c>"] Take profit trigger price</param>
        /// <param name="tpTriggerPriceType">["<c>tpTriggerPxType</c>"] Take profit trigger price type</param>
        /// <param name="tpOrderPrice">["<c>tpOrdPx</c>"] Take profit order price</param>
        /// <param name="slTriggerPrice">["<c>slTriggerPx</c>"] Stop loss trigger price</param>
        /// <param name="slTriggerPriceType">["<c>slTriggerPxType</c>"] Stop loss trigger price type</param>
        /// <param name="slOrderPrice">["<c>slOrdPx</c>"] Stop loss order price</param>
        /// <param name="ct">Cancellation token</param>
        /// <returns></returns>
        Task<HttpResult<DeepCoinOrderResult>> PlaceTriggerOrderAsync(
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
            CancellationToken ct = default);

        /// <summary>
        /// Get pending trigger orders
        /// <para>
        /// Docs:<br />
        /// <a href="https://www.deepcoin.com/docs/DeepCoinTrade/triggerOrdersPending" /><br />
        /// Endpoint:<br />
        /// GET /deepcoin/trade/trigger-orders-pending
        /// </para>
        /// </summary>
        /// <param name="type">["<c>instType</c>"] Symbol type</param>
        /// <param name="symbol">["<c>instId</c>"] Filter by symbol, for example `ETH-USDT`</param>
        /// <param name="orderType">["<c>orderType</c>"] Filter by order type</param>
        /// <param name="limit">["<c>limit</c>"] The maximum number of results to return, max 100</param>
        /// <param name="ct">Cancellation token</param>
        Task<HttpResult<DeepCoinTriggerOrder[]>> GetOpenTriggerOrdersAsync(
            SymbolType type,
            string symbol,
            OrderType? orderType = null,
            int? limit = null,
            CancellationToken ct = default);

        /// <summary>
        /// Get closed trigger orders
        /// <para>
        /// Docs:<br />
        /// <a href="https://www.deepcoin.com/docs/DeepCoinTrade/triggerOrdersHistory" /><br />
        /// Endpoint:<br />
        /// GET /deepcoin/trade/trigger-orders-history
        /// </para>
        /// </summary>
        /// <param name="type">["<c>instType</c>"] Symbol type</param>
        /// <param name="symbol">["<c>instId</c>"] Filter by symbol, for example `ETH-USDT`</param>
        /// <param name="orderType">["<c>orderType</c>"] Filter by order type</param>
        /// <param name="orderId">["<c>orderId</c>"] Filter by order id</param>
        /// <param name="limit">["<c>limit</c>"] The maximum number of results to return, max 100</param>
        /// <param name="ct">Cancellation token</param>
        Task<HttpResult<DeepCoinClosedTriggerOrder[]>> GetClosedTriggerOrdersAsync(
            SymbolType type,
            string symbol,
            OrderType? orderType = null,
            string? orderId = null,
            int? limit = null,
            CancellationToken ct = default);
    }
}
